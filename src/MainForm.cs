using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Media;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RobloxDPITurbo
{
    public sealed class MainForm : Form
    {
        // Theme Palette — Modern Windows 11 Obsidian & Emerald Fluent
        private static readonly Color ThemeBg = Color.FromArgb(11, 13, 18);              // #0B0D12
        private static readonly Color ThemeSidebar = Color.FromArgb(14, 17, 24);         // #0E1118
        private static readonly Color ThemeSurface = Color.FromArgb(18, 22, 32);         // #121620
        private static readonly Color ThemeInputBg = Color.FromArgb(13, 16, 24);         // #0D1018
        private static readonly Color ThemeBorder = Color.FromArgb(34, 41, 56);          // #222938
        private static readonly Color ThemeHover = Color.FromArgb(26, 32, 46);           // #1A202E
        private static readonly Color ThemeNavActiveBg = Color.FromArgb(19, 41, 36);     // #132924
        private static readonly Color ThemeEmerald = Color.FromArgb(16, 185, 129);       // #10B981
        private static readonly Color ThemeEmeraldBright = Color.FromArgb(52, 211, 153); // #34D399
        private static readonly Color ThemeEmeraldDark = Color.FromArgb(5, 150, 105);    // #059669
        private static readonly Color ThemeEmeraldBg = Color.FromArgb(14, 38, 32);       // #0E2620
        private static readonly Color ThemeRed = Color.FromArgb(239, 68, 68);            // #EF4444
        private static readonly Color ThemeRedDark = Color.FromArgb(220, 38, 38);        // #DC2626
        private static readonly Color ThemeRedBg = Color.FromArgb(46, 18, 22);           // #2E1216
        private static readonly Color ThemeBlue = Color.FromArgb(59, 130, 246);          // #3B82F6
        private static readonly Color ThemeBlueDark = Color.FromArgb(37, 99, 235);       // #2563EB
        private static readonly Color ThemeAmber = Color.FromArgb(245, 158, 11);         // #F59E0B
        private static readonly Color ThemeText = Color.FromArgb(244, 244, 245);         // #F4F4F5
        private static readonly Color ThemeMuted = Color.FromArgb(142, 146, 160);        // #8E92A0

        private const string AppVersion = NetworkTools.CurrentVersion;
        private const string SettingsRegPath = @"Software\RobloxDPITurbo";
        private const string SettingsFileName = "settings.json";
        private const string DohCacheFileName = "doh_cache.txt";
        private const string RelativeBlacklistDisplay = @"lists\roblox_discord_only.txt";
        private const string RelativeWhitelistDisplay = @"lists\exclude_whitelist.txt";
        private const int MaxLogLines = 600;
        private const int LogTrimLines = 150;
        private const int MaxNetworkProfiles = 12;
        private const int MaxServerHistoryEntries = 10;

        // Global Hotkeys: Ctrl + Shift + D (Engine) & Ctrl + Shift + O (Mini Overlay)
        private const int HotkeyId = 0x5244;
        private const int HotkeyOverlayId = 0x5245;
        private const uint ModControl = 0x0002;
        private const uint ModShift = 0x0004;
        private const uint VkD = 0x44;
        private const uint VkO = 0x4F;
        private const int WmHotkey = 0x0312;

        private static readonly string[] DefaultRobloxDomains = new string[]
        {
            "roblox.com",
            "rbxcdn.com",
            "robloxlabs.com",
            "rbx.com",
            "rblx.co",
            "apis.roblox.com",
            "assetdelivery.roblox.com",
            "auth.roblox.com",
            "avatar.roblox.com",
            "catalog.roblox.com",
            "chat.roblox.com",
            "clientsettings.roblox.com",
            "clientsettingscdn.roblox.com",
            "contentstore.roblox.com",
            "develop.roblox.com",
            "economy.roblox.com",
            "ecsv2.roblox.com",
            "ephemeralcounters.api.roblox.com",
            "friends.roblox.com",
            "gameinternationalization.roblox.com",
            "gamejoin.roblox.com",
            "gamepersistence.roblox.com",
            "games.roblox.com",
            "groups.roblox.com",
            "inventory.roblox.com",
            "itemconfiguration.roblox.com",
            "locale.roblox.com",
            "localizationtables.roblox.com",
            "lms.roblox.com",
            "metrics.roblox.com",
            "notifications.roblox.com",
            "presence.roblox.com",
            "privatemessages.roblox.com",
            "publish.roblox.com",
            "realtime.roblox.com",
            "search.roblox.com",
            "setup.roblox.com",
            "thumbnails.roblox.com",
            "trades.roblox.com",
            "translations.roblox.com",
            "users.roblox.com",
            "voice.roblox.com",
            "tr.rbxcdn.com",
            "setup.rbxcdn.com",
            "js.rbxcdn.com",
            "css.rbxcdn.com",
            "images.rbxcdn.com",
            "c0.rbxcdn.com",
            "c1.rbxcdn.com",
            "c2.rbxcdn.com",
            "c3.rbxcdn.com",
            "c4.rbxcdn.com",
            "c5.rbxcdn.com",
            "c6.rbxcdn.com",
            "c7.rbxcdn.com",
            "t0.rbxcdn.com",
            "t1.rbxcdn.com",
            "t2.rbxcdn.com",
            "t3.rbxcdn.com",
            "t4.rbxcdn.com",
            "t5.rbxcdn.com",
            "t6.rbxcdn.com",
            "t7.rbxcdn.com"
        };

        private static readonly string[] DefaultDiscordDomains = new string[]
        {
            "discord.com",
            "discordapp.com",
            "discordapp.net",
            "discord.gg",
            "discord.media",
            "discordcdn.com",
            "discordstatus.com",
            "dis.gd"
        };

        private static readonly string[] DefaultTurkeyExtraDomains = new string[]
        {
            "wattpad.com",
            "wattpad.net",
            "pastebin.com",
            "imgur.com",
            "prnt.sc",
            "prntscr.com",
            "app.prntscr.com"
        };

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ChangeWindowMessageFilterEx(IntPtr hWnd, uint msg, uint action, IntPtr changeFilterStruct);

        private static readonly Regex UsersPathRegex = new Regex(@"[A-Za-z]:\\Users\\[^\\\r\n\s]+", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex OneDrivePathRegex = new Regex(@"\\OneDrive[^\\\r\n\s]*", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex BaseDirRegex = BuildBaseDirRegex();

        private float _dpiScale = 1.0f;

        private readonly bool _isAutoStart;
        private readonly DpiEngine _engine;
        private readonly ConcurrentQueue<string> _logQueue;
        private readonly ToolTip _toolTip;
        private readonly Dictionary<Control, string> _lastToolTips = new Dictionary<Control, string>();
        private readonly string _blacklistPath;
        private readonly string _whitelistPath;
        private readonly string _turkeyBlacklistPath;
        private readonly string _settingsJsonPath;
        private readonly string _dohCachePath;

        private Icon _appIcon;
        private Icon _trayStatusIcon;
        private int _lastTrayIconState = -1;
        private Bitmap _headerLogo;
        private Bitmap _compactLogo;
        private Font _navFontActive;
        private Font _navFontNormal;
        private Font _actionBtnFont;
        private Font _toolbarFlowFont;
        private System.Windows.Forms.Timer _uiTimer;
        private System.Windows.Forms.Timer _pingTimer;
        private System.Windows.Forms.Timer _gameDetectTimer;
        private NotifyIcon _notifyIcon;
        private ContextMenuStrip _trayMenu;
        private ToolStripMenuItem _trayShowItem;
        private ToolStripMenuItem _trayPingInfoItem;
        private ToolStripMenuItem _trayServerInfoItem;
        private ToolStripMenuItem _trayToggleItem;
        private ToolStripMenuItem _trayRestartItem;
        private ToolStripMenuItem _trayWizardItem;
        private ToolStripMenuItem _trayOverlayItem;
        private ToolStripMenuItem _trayProfileMenu;
        private ToolStripMenuItem _trayDnsMenu;
        private ToolStripMenuItem _trayFlushDnsItem;
        private ToolStripMenuItem _trayUpdateItem;
        private ToolStripMenuItem _trayExitItem;
        private MiniOverlayForm _miniOverlay;

        private bool _isInitializing;
        private volatile bool _isShuttingDown;
        private bool _trayTipShown;
        private bool _benchmarkRunning;
        private bool _autoTuneRunning;
        private bool _dnsActionRunning;
        private bool _diagRunning;
        private bool _strategyRunning;
        private volatile bool _strategyCancelRequested;
        private bool _updateCheckRunning;
        private bool _visualRunning;
        private bool _hotkeyRegistered;
        private bool _overlayHotkeyRegistered;
        private bool _networkEventsSubscribed;
        private bool _startedByGameMode;
        private bool _dohUsedInSession;
        private bool _editingWhitelist;
        private bool _isCompactMode;
        private bool _pendingCompactMode;
        private int _gameAbsentTicks;
        private int _lastHotkeyTick;
        private int _lastOverlayHotkeyTick;
        private int _silentUiSkipCounter;
        private int _reconnectProbeToken;
        private DateTime _gameAutoStartCooldownUtc = DateTime.MinValue;
        private DateTime _lastAutoHealUtc = DateTime.MinValue;
        private int _pingInFlight;
        private int _serverProbeInFlight;
        private int _activeTabIndex;
        private Size _fullMinSize;
        private Size _savedFullSize;

        // Throughput, Network Memory & Live Roblox Server State
        private DateTime _prevSnapshotUtc = DateTime.MinValue;
        private long _prevTotalBytes;
        private long _prevTotalPackets;
        private double _lastCdnLossPercent;
        private long _lastTcpRetransmissions;
        private string _lastThroughputText = "0.0 KB/s • 0 pkt/s";
        private string _lastPingDisplayText = "Ölçülüyor...";
        private string _lastWarnedRobloxServerIp;
        private string _customDnsSpec = string.Empty;
        private string _currentNetFingerprint = "DEFAULT";
        private RobloxServerInfo _lastRobloxServerInfo;
        private List<DiagnosticCheckRow> _lastDiagRows;
        private List<RegionPingRow> _lastRegionRows;
        private List<StrategyTestRow> _lastStrategyRows;
        private readonly Dictionary<string, NetworkProfileEntry> _networkProfiles = new Dictionary<string, NetworkProfileEntry>(StringComparer.OrdinalIgnoreCase);
        private readonly List<RobloxServerHistoryEntry> _serverHistory = new List<RobloxServerHistoryEntry>();

        // Layout Containers & Compact View Controls
        private Panel _rootContainer;
        private Panel _sidebarPanel;
        private Panel _contentHost;
        private StatusRingControl _statusRing;
        private Label _lblVersionPill;
        private Label _lblCardPingTitle;
        private Label _lblCardServerTitle;
        private Label _lblCardProtectTitle;
        private List<Button> _ispQuickButtons;
        private Panel _compactPanel;
        private Label _lblCompactTitle;
        private Panel _compactBadgePanel;
        private Label _lblCompactStatus;
        private Button _btnCompactAdvanced;
        private Button _btnCompactExit;
        private Button _btnCompactStartStop;
        private Button _btnCompactWizard;
        private Label _lblCompactProfileDns;
        private Label _lblCompactMetrics;
        private Label _lblCompactRegion;
        private Label _lblCompactHint;

        // Header Controls
        private Label _lblHeaderTitle;
        private Label _lblHeaderProfile;
        private Label _lblHeaderScope;
        private Label _lblHeaderDns;
        private Label _lblStatusBadge;
        private Panel _statusBadgePanel;
        private Button _btnLangToggle;
        private Button _btnCompactToggle;
        private Button _btnQuickWizard;
        private Button _btnStartStop;
        private Button _btnExitApp;
        private ComboBox _cboProfile;
        private ComboBox _cboScope;
        private ComboBox _cboDns;
        private Button _btnCustomDns;
        private Label _lblUptime;

        // Telemetry Cards & Controls
        private CardPanel _cardPing;
        private CardPanel _cardTls;
        private CardPanel _cardSni;
        private Label _lblPingValue;
        private Label _lblPingSub;
        private Label _lblTlsValue;
        private Label _lblTlsSub;
        private Label _lblSniValue;
        private Label _lblSniSub;
        private MiniSparklineControl _sparkPing;

        // Tab Header & Content Panels
        private Button _btnTabLog;
        private Button _btnTabBenchmark;
        private Button _btnTabSettings;
        private Button _btnTabDiagnostics;
        private Panel _panelTabLog;
        private Panel _panelTabBenchmark;
        private Panel _panelTabSettings;
        private Panel _panelTabDiagnostics;

        // Tab 1: Log
        private RichTextBox _rtbLog;
        private Button _btnClearLog;
        private Button _btnFlushPrewarm;

        // Tab 2: Benchmark & Auto-Tune
        private Panel _panelBenchToolbar;
        private DarkDataGridView _dgvBenchmark;
        private Button _btnRunBenchmark;
        private Button _btnAutoTune;
        private Label _lblBenchmarkSummary;

        // Tab 3: Domain List & Settings
        private Panel _panelSettingsScroll;
        private Panel _panelEditorToolbar;
        private Panel _panelQuickAddBar;
        private FlowLayoutPanel _panelSettingsToolsFlow;
        private Label _lblSettingsHeader;
        private Label _lblAutoNote;
        private Label _lblSearchDomain;
        private CheckBox _chkAutoStart;
        private CheckBox _chkBlockQuic;
        private CheckBox _chkAutoHeal;
        private CheckBox _chkGameMode;
        private CheckBox _chkGameModeAutoStop;
        private CheckBox _chkEnableWhitelist;
        private CheckBox _chkMiniOverlay;
        private CheckBox _chkSoundFeedback;
        private CheckBox _chkBlockNonEuRoblox;
        private Panel _panelSettingsSubTabs;
        private Button _btnSubTabGeneral;
        private Button _btnSubTabCustom;
        private Panel _panelSettingsGeneralHost;
        private Panel _panelSettingsCustomHost;
        private int _settingsSubTabIndex = 0;

        // Custom Bypass Profile Builder Controls
        private CustomBypassOptions _customBypassOptions = new CustomBypassOptions();
        private Label _lblCustomHeader;
        private Label _lblCustomSub;
        private Label _lblCustomCopy;
        private Button _btnCopyPure;
        private Button _btnCopyBalanced;
        private Button _btnCopyClassic;
        private Button _btnCopyBadSeq;
        private Button _btnActivateCustom;
        private Label _lblCustGrpTls;
        private Label _lblCustGrpFake;
        private Label _lblCustGrpHttp;
        private Label _lblCustGrpProto;
        private CheckBox _chkCustTlsFrag;
        private CheckBox _chkCustTls3Way;
        private CheckBox _chkCustReverseOrder;
        private CheckBox _chkCustMidSni;
        private CheckBox _chkCustRandomSni;
        private CheckBox _chkCustFakeAutoTtl;
        private CheckBox _chkCustFakeFixedTtl5;
        private CheckBox _chkCustFakeBadSeq;
        private CheckBox _chkCustFakeWrongChksum;
        private CheckBox _chkCustFakeDynamicTls;
        private CheckBox _chkCustFakeBurst2x;
        private CheckBox _chkCustHttpHostTamper;
        private CheckBox _chkCustHttpFrag;
        private CheckBox _chkCustBlockPassiveDpi;
        private CheckBox _chkCustBlockQuic;
        private CheckBox _chkCustDiscordRtc;
        private CheckBox _chkCustDiscordMulti;
        private CheckBox _chkCustBlockIpv6;

        private Panel _panelCountryPackBar;
        private Label _lblCountryPack;
        private ComboBox _cboCountryPack;
        private Button _btnLoadCountryPack;
        private Button _btnOpenCountriesFolder;
        private Label _lblIspPreset;
        private ComboBox _cboIspPreset;
        private Button _btnApplyIspPreset;
        private Button _btnLatencyTweaks;
        private Button _btnDefenderGuide;
        private Button _btnExportProfile;
        private Button _btnImportProfile;
        private Button _btnEditBlacklist;
        private Button _btnEditWhitelist;
        private Label _lblPresets;
        private Label _lblPresetHint;
        private Label _lblWhitelistInfo;
        private TextBox _txtQuickAddDomain;
        private Button _btnQuickAddDomain;
        private TextBox _txtSearchDomain;
        private Label _lblSearchMatch;
        private TextBox _txtDomainList;
        private Label _lblDomainCount;
        private Button _btnSaveList;
        private Button _btnReloadList;
        private Button _btnPresetRobloxDiscord;
        private Button _btnPresetRobloxOnly;
        private Button _btnPresetDiscordOnly;
        private Button _btnPresetTurkiyeGenel;

        // Tab 4: Diagnostics, Strategy Finder & Region Ping
        private DarkDataGridView _dgvDiagnostics;
        private Button _btnRunDiagnostics;
        private Button _btnRunRegionPing;
        private Button _btnStrategyFinder;
        private Button _btnServerHistory;
        private Button _btnExportReport;
        private Button _btnCheckUpdate;
        private CheckBox _chkStopOnFirstPass;
        private Label _lblDiagnosticsSummary;
        private int _activeDiagGridMode;

        public MainForm()
            : this(false)
        {
        }

        public MainForm(bool isAutoStart)
        {
            _isAutoStart = isAutoStart;
            _isInitializing = true;
            _engine = new DpiEngine();
            _logQueue = new ConcurrentQueue<string>();
            _toolTip = new ToolTip();
            _blacklistPath = ResolveListPath("roblox_discord_only.txt");
            _whitelistPath = ResolveListPath("exclude_whitelist.txt");
            _turkeyBlacklistPath = ResolveListPath("turkiye_genel_blacklist.txt");
            _settingsJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);
            _dohCachePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DohCacheFileName);
            _currentNetFingerprint = SafeGetNetworkFingerprint();

            InitializeWindow();
            BuildLayout();
            BuildTrayIcon();
            BindEvents();
            LoadPreferences();
            if (_chkBlockNonEuRoblox != null)
            {
                _engine.BlockNonEuRobloxServers = _chkBlockNonEuRoblox.Checked;
            }
            SyncCustomCheckboxesFromOptions();
            ApplyLocalization();
            RebuildTrayDnsSubmenu();
            SyncTraySelectionMenus();
            RefreshLatencyTweaksButton();
            UpdateEditorModeButtons();
            LoadDomainList(false);

            UpdateSniSubtitleLabel();
            UpdateProfileTooltip();
            _lblPingSub.Text = L.F(
                "telemetry.ping_sub_fmt",
                GetSelectedDnsDisplayShort(),
                _lastCdnLossPercent,
                _lastTcpRetransmissions);
            SyncCompactViewLabels();

            _isInitializing = false;

            if (_pendingCompactMode)
            {
                ApplyCompactMode(true);
            }

            if (_isAutoStart)
            {
                this.WindowState = FormWindowState.Minimized;
                this.ShowInTaskbar = false;
                this.Opacity = 0.0;
            }
        }

        private int Dpi(int px)
        {
            return (int)Math.Round(px * _dpiScale);
        }

        private int MeasureButtonWidth(string text, Font font, int minLogicalPx, int extraLogicalPx)
        {
            Size sz = TextRenderer.MeasureText(text, font);
            int measured = sz.Width + Dpi(extraLogicalPx);
            int minScaled = Dpi(minLogicalPx);
            return measured > minScaled ? measured : minScaled;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyDarkTitleBar(this.Handle);
            RegisterGlobalHotkey();
            if (Program.ShowExistingInstanceMsg != 0)
            {
                try
                {
                    ChangeWindowMessageFilterEx(this.Handle, Program.ShowExistingInstanceMsg, 1, IntPtr.Zero);
                }
                catch
                {
                }
            }
        }

        private static void ApplyDarkTitleBar(IntPtr handle)
        {
            try
            {
                int useImmersiveDarkMode = 1;
                // 20 = Windows 10 20H1+ & Windows 11; 19 = Windows 10 1809-1909
                if (DwmSetWindowAttribute(handle, 20, ref useImmersiveDarkMode, sizeof(int)) != 0)
                {
                    DwmSetWindowAttribute(handle, 19, ref useImmersiveDarkMode, sizeof(int));
                }
            }
            catch
            {
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnregisterGlobalHotkey();
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (Program.ShowExistingInstanceMsg != 0 && (uint)m.Msg == Program.ShowExistingInstanceMsg)
            {
                ShowFromTray();
                return;
            }

            if (m.Msg == WmHotkey)
            {
                int hotkeyId = m.WParam.ToInt32();
                int nowTick = Environment.TickCount;
                if (hotkeyId == HotkeyId)
                {
                    if (unchecked((uint)(nowTick - _lastHotkeyTick)) >= 400U)
                    {
                        _lastHotkeyTick = nowTick;
                        HandleGlobalHotkeyToggle();
                    }
                    return;
                }
                if (hotkeyId == HotkeyOverlayId)
                {
                    if (unchecked((uint)(nowTick - _lastOverlayHotkeyTick)) >= 400U)
                    {
                        _lastOverlayHotkeyTick = nowTick;
                        HandleOverlayHotkeyToggle();
                    }
                    return;
                }
            }

            base.WndProc(ref m);
        }

        private void RegisterGlobalHotkey()
        {
            if (!this.IsHandleCreated)
            {
                return;
            }

            if (!_hotkeyRegistered)
            {
                try
                {
                    _hotkeyRegistered = RegisterHotKey(this.Handle, HotkeyId, ModControl | ModShift, VkD);
                    if (!_hotkeyRegistered)
                    {
                        QueueLog("[UYARI] Global kısayol (Ctrl+Shift+D) kaydedilemedi (başka uygulama kullanıyor olabilir).");
                    }
                }
                catch
                {
                    _hotkeyRegistered = false;
                }
            }

            if (!_overlayHotkeyRegistered)
            {
                try
                {
                    _overlayHotkeyRegistered = RegisterHotKey(this.Handle, HotkeyOverlayId, ModControl | ModShift, VkO);
                    if (!_overlayHotkeyRegistered)
                    {
                        QueueLog("[UYARI] Mini çubuk kısayolu (Ctrl+Shift+O) kaydedilemedi (başka uygulama kullanıyor olabilir).");
                    }
                }
                catch
                {
                    _overlayHotkeyRegistered = false;
                }
            }
        }

        private void UnregisterGlobalHotkey()
        {
            if (_hotkeyRegistered)
            {
                try
                {
                    if (this.IsHandleCreated)
                    {
                        UnregisterHotKey(this.Handle, HotkeyId);
                    }
                }
                catch
                {
                }
                finally
                {
                    _hotkeyRegistered = false;
                }
            }

            if (_overlayHotkeyRegistered)
            {
                try
                {
                    if (this.IsHandleCreated)
                    {
                        UnregisterHotKey(this.Handle, HotkeyOverlayId);
                    }
                }
                catch
                {
                }
                finally
                {
                    _overlayHotkeyRegistered = false;
                }
            }
        }

        private void PlayFeedbackSound()
        {
            if (_chkSoundFeedback == null || !_chkSoundFeedback.Checked)
            {
                return;
            }

            try
            {
                SystemSounds.Asterisk.Play();
            }
            catch
            {
            }
        }

        private void HandleGlobalHotkeyToggle()
        {
            if (_strategyRunning || _isShuttingDown)
            {
                return;
            }
            bool isMinimizedOrHidden = !this.Visible || this.WindowState == FormWindowState.Minimized;
            QueueLog("[KISAYOL] Ctrl+Shift+D ile motor durumu değiştiriliyor...");
            ToggleEngine(isMinimizedOrHidden);
            PlayFeedbackSound();

            if (isMinimizedOrHidden && _notifyIcon != null)
            {
                string tipText = _engine.IsRunning
                    ? L.T("tray.tip.started_hotkey", "DPI Motoru Başlatıldı (Ctrl+Shift+D)")
                    : L.T("tray.tip.stopped_hotkey", "DPI Motoru Durduruldu (Ctrl+Shift+D)");
                _notifyIcon.ShowBalloonTip(2000, "VeloDPI", tipText, ToolTipIcon.Info);
            }
        }

        private void HandleOverlayHotkeyToggle()
        {
            if (_chkMiniOverlay == null)
            {
                return;
            }

            bool nextState = !_chkMiniOverlay.Checked;
            _chkMiniOverlay.Checked = nextState;
            PlayFeedbackSound();
            QueueLog(nextState
                ? "[KISAYOL] Oyun içi mini bilgi çubuğu açıldı (Ctrl+Shift+O)."
                : "[KISAYOL] Oyun içi mini bilgi çubuğu kapatıldı (Ctrl+Shift+O).");
        }

        private static string ResolveListPath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string candidate = Path.Combine(baseDir, "lists", fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            string cwdCandidate = Path.Combine(Directory.GetCurrentDirectory(), "lists", fileName);
            if (File.Exists(cwdCandidate))
            {
                return cwdCandidate;
            }

            return candidate;
        }

        private void InitializeWindow()
        {
            try
            {
                using (Graphics g = this.CreateGraphics())
                {
                    _dpiScale = Math.Max(1.0f, g.DpiX / 96.0f);
                }
            }
            catch
            {
                _dpiScale = 1.0f;
            }

            _appIcon = AppIcon.CreateShieldIcon();
            _headerLogo = AppIcon.CreateShieldBitmap(Dpi(38));
            _compactLogo = AppIcon.CreateShieldBitmap(Dpi(28));

            Rectangle workArea = Screen.PrimaryScreen != null
                ? Screen.PrimaryScreen.WorkingArea
                : new Rectangle(0, 0, 1280, 800);

            int targetW = Math.Min(Dpi(1080), Math.Max(640, workArea.Width - 20));
            int targetH = Math.Min(Dpi(720), Math.Max(480, workArea.Height - 20));
            int minW = Math.Min(Dpi(940), targetW);
            int minH = Math.Min(Dpi(620), targetH);

            _fullMinSize = new Size(minW, minH);
            _savedFullSize = new Size(targetW, targetH);

            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = L.F("app.window_title_fmt", AppVersion);
            this.Icon = _appIcon;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = _fullMinSize;
            this.Size = _savedFullSize;
            this.BackColor = ThemeBg;
            this.ForeColor = ThemeText;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.DoubleBuffered = true;
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint,
                true);

            this.Resize += delegate(object sender, EventArgs e)
            {
                if (!_isInitializing && !_isCompactMode && this.IsHandleCreated && this.WindowState == FormWindowState.Normal)
                {
                    if (this.Width >= _fullMinSize.Width && this.Height >= _fullMinSize.Height)
                    {
                        _savedFullSize = this.Size;
                    }
                }
            };

            _toolTip.BackColor = ThemeSurface;
            _toolTip.ForeColor = ThemeText;
            _toolTip.InitialDelay = 300;
            _toolTip.ReshowDelay = 200;
            _toolTip.AutoPopDelay = 12000;
        }

        private void BuildLayout()
        {
            _rootContainer = new Panel();
            _rootContainer.Dock = DockStyle.Fill;
            _rootContainer.BackColor = ThemeBg;
            _rootContainer.Padding = new Padding(0);
            this.Controls.Add(_rootContainer);

            // 1. Left Fluent Sidebar (~208px fixed width)
            _sidebarPanel = BuildSidebarPanel();
            _sidebarPanel.Dock = DockStyle.Left;
            _sidebarPanel.Width = Dpi(208);

            // 2. Right Content Host (holds Pages 0..3)
            _contentHost = new Panel();
            _contentHost.Dock = DockStyle.Fill;
            _contentHost.BackColor = ThemeBg;
            _contentHost.Padding = new Padding(Dpi(18), Dpi(16), Dpi(18), Dpi(16));

            _panelTabLog = BuildOverviewPage();
            _panelTabBenchmark = BuildBenchmarkTabPanel();
            _panelTabSettings = BuildSettingsTabPanel();
            _panelTabDiagnostics = BuildDiagnosticsTabPanel();

            _panelTabLog.Dock = DockStyle.Fill;
            _panelTabBenchmark.Dock = DockStyle.Fill;
            _panelTabSettings.Dock = DockStyle.Fill;
            _panelTabDiagnostics.Dock = DockStyle.Fill;

            _contentHost.Controls.Add(_panelTabDiagnostics);
            _contentHost.Controls.Add(_panelTabSettings);
            _contentHost.Controls.Add(_panelTabBenchmark);
            _contentHost.Controls.Add(_panelTabLog);

            // 3. Compact View Panel (hidden until switched to Compact Mode)
            _compactPanel = BuildCompactPanel();
            _compactPanel.Dock = DockStyle.Fill;
            _compactPanel.Visible = false;

            // WinForms Dock order: Fill first, then Left
            _rootContainer.Controls.Add(_compactPanel);
            _rootContainer.Controls.Add(_contentHost);
            _rootContainer.Controls.Add(_sidebarPanel);

            SelectTab(0);
            ApplyTooltips();
        }

        private Panel BuildCompactPanel()
        {
            Panel panel = new Panel();
            panel.Width = Dpi(436);
            panel.Height = Dpi(266);
            panel.BackColor = ThemeBg;

            Panel topRow = new Panel();
            topRow.Dock = DockStyle.Top;
            topRow.Width = panel.Width;
            topRow.Height = Dpi(42);
            topRow.BackColor = ThemeBg;

            int cLogoSz = Dpi(28);
            PictureBox picCompactLogo = new PictureBox();
            picCompactLogo.Image = _compactLogo != null ? _compactLogo : _headerLogo;
            picCompactLogo.Size = new Size(cLogoSz, cLogoSz);
            picCompactLogo.Location = new Point(0, Dpi(6));
            picCompactLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picCompactLogo.BackColor = Color.Transparent;

            _lblCompactTitle = new Label();
            _lblCompactTitle.UseMnemonic = false;
            _lblCompactTitle.Text = "VeloDPI v" + AppVersion;
            _lblCompactTitle.Font = new Font("Segoe UI", 12.0F, FontStyle.Bold);
            _lblCompactTitle.ForeColor = ThemeText;
            _lblCompactTitle.AutoSize = true;
            _lblCompactTitle.Location = new Point(cLogoSz + Dpi(8), Dpi(7));
            _lblCompactTitle.BackColor = Color.Transparent;

            Font cExitFont = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            int cExitW = MeasureButtonWidth("Tepsi", cExitFont, 54, 14);
            RoundedButton cExitBtn = new RoundedButton();
            cExitBtn.UseMnemonic = false;
            cExitBtn.Text = "Tepsi";
            cExitBtn.Size = new Size(cExitW, Dpi(30));
            cExitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cExitBtn.Location = new Point(topRow.Width - cExitW, Dpi(5));
            cExitBtn.BackColor = ThemeHover;
            cExitBtn.ForeColor = ThemeText;
            cExitBtn.BorderColor = ThemeBorder;
            cExitBtn.BorderWidth = 1;
            cExitBtn.CornerRadius = Dpi(7);
            cExitBtn.Font = cExitFont;
            cExitBtn.Cursor = Cursors.Hand;
            _btnCompactExit = cExitBtn;

            Font advFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            int advBtnW = MeasureButtonWidth("◰ Gelişmiş", advFont, 92, 16);
            RoundedButton cAdvBtn = new RoundedButton();
            cAdvBtn.UseMnemonic = false;
            cAdvBtn.Text = "◰ Gelişmiş";
            cAdvBtn.Size = new Size(advBtnW, Dpi(30));
            cAdvBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cAdvBtn.Location = new Point(_btnCompactExit.Left - Dpi(5) - advBtnW, Dpi(5));
            cAdvBtn.BackColor = ThemeSurface;
            cAdvBtn.ForeColor = ThemeText;
            cAdvBtn.BorderColor = ThemeBorder;
            cAdvBtn.BorderWidth = 1;
            cAdvBtn.CornerRadius = Dpi(7);
            cAdvBtn.Font = advFont;
            cAdvBtn.Cursor = Cursors.Hand;
            _btnCompactAdvanced = cAdvBtn;

            Font cBadgeFont = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            int cBadgeW = MeasureButtonWidth("●  AKTİF", cBadgeFont, 80, 12);
            _compactBadgePanel = new Panel();
            _compactBadgePanel.Size = new Size(cBadgeW, Dpi(28));
            _compactBadgePanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _compactBadgePanel.Location = new Point(_btnCompactAdvanced.Left - Dpi(5) - cBadgeW, Dpi(6));
            _compactBadgePanel.BackColor = Color.Transparent;
            _compactBadgePanel.Paint += CompactStatusBadge_Paint;

            _lblCompactStatus = new Label();
            _lblCompactStatus.UseMnemonic = false;
            _lblCompactStatus.Dock = DockStyle.Fill;
            _lblCompactStatus.Text = "●  KAPALI";
            _lblCompactStatus.TextAlign = ContentAlignment.MiddleCenter;
            _lblCompactStatus.Font = cBadgeFont;
            _lblCompactStatus.ForeColor = ThemeRed;
            _lblCompactStatus.BackColor = Color.Transparent;
            _compactBadgePanel.Controls.Add(_lblCompactStatus);

            topRow.Controls.Add(picCompactLogo);
            topRow.Controls.Add(_lblCompactTitle);
            topRow.Controls.Add(_compactBadgePanel);
            topRow.Controls.Add(_btnCompactAdvanced);
            topRow.Controls.Add(_btnCompactExit);

            Panel spacer1 = new Panel();
            spacer1.Dock = DockStyle.Top;
            spacer1.Height = Dpi(8);
            spacer1.BackColor = ThemeBg;

            TableLayoutPanel actionRow = new TableLayoutPanel();
            actionRow.Dock = DockStyle.Top;
            actionRow.Width = panel.Width;
            actionRow.Height = Dpi(48);
            actionRow.ColumnCount = 2;
            actionRow.RowCount = 1;
            actionRow.BackColor = ThemeBg;
            actionRow.Margin = new Padding(0);
            actionRow.Padding = new Padding(0);
            actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52.0F));
            actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.0F));
            actionRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0F));

            RoundedButton cStartBtn = new RoundedButton();
            cStartBtn.UseMnemonic = false;
            cStartBtn.Text = "MOTORU BAŞLAT";
            cStartBtn.Dock = DockStyle.Fill;
            cStartBtn.Margin = new Padding(0, 0, Dpi(5), 0);
            cStartBtn.BackColor = ThemeEmerald;
            cStartBtn.ForeColor = Color.White;
            cStartBtn.CornerRadius = Dpi(9);
            cStartBtn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cStartBtn.Cursor = Cursors.Hand;
            _btnCompactStartStop = cStartBtn;

            RoundedButton cWizBtn = new RoundedButton();
            cWizBtn.UseMnemonic = false;
            cWizBtn.Text = "✨ En Hafif Ayarı Bul";
            cWizBtn.Dock = DockStyle.Fill;
            cWizBtn.Margin = new Padding(Dpi(5), 0, 0, 0);
            cWizBtn.BackColor = ThemeHover;
            cWizBtn.ForeColor = ThemeText;
            cWizBtn.BorderColor = ThemeBorder;
            cWizBtn.BorderWidth = 1;
            cWizBtn.CornerRadius = Dpi(9);
            cWizBtn.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            cWizBtn.Cursor = Cursors.Hand;
            _btnCompactWizard = cWizBtn;

            actionRow.Controls.Add(_btnCompactStartStop, 0, 0);
            actionRow.Controls.Add(_btnCompactWizard, 1, 0);

            Panel spacer2 = new Panel();
            spacer2.Dock = DockStyle.Top;
            spacer2.Height = Dpi(10);
            spacer2.BackColor = ThemeBg;

            CardPanel statusCard = new CardPanel();
            statusCard.Dock = DockStyle.Fill;
            statusCard.BackColor = ThemeSurface;
            statusCard.BorderColor = ThemeBorder;
            statusCard.AccentTopColor = ThemeBlue;
            statusCard.Padding = new Padding(Dpi(12), Dpi(12), Dpi(12), Dpi(8));

            _lblCompactProfileDns = new Label();
            _lblCompactProfileDns.UseMnemonic = false;
            _lblCompactProfileDns.Text = "Profil: Auto-TTL  •  DNS: 1.1.1.1";
            _lblCompactProfileDns.ForeColor = ThemeText;
            _lblCompactProfileDns.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            _lblCompactProfileDns.Dock = DockStyle.Top;
            _lblCompactProfileDns.Height = Dpi(22);
            _lblCompactProfileDns.AutoEllipsis = true;
            _lblCompactProfileDns.BackColor = Color.Transparent;

            _lblCompactMetrics = new Label();
            _lblCompactMetrics.UseMnemonic = false;
            _lblCompactMetrics.Text = "Ping: Ölçülüyor...  •  Kayıp: %0.0  •  Tekrar: 0";
            _lblCompactMetrics.ForeColor = ThemeMuted;
            _lblCompactMetrics.Font = new Font("Segoe UI", 9.0F, FontStyle.Bold);
            _lblCompactMetrics.Dock = DockStyle.Top;
            _lblCompactMetrics.Height = Dpi(24);
            _lblCompactMetrics.AutoEllipsis = true;
            _lblCompactMetrics.BackColor = Color.Transparent;

            _lblCompactRegion = new Label();
            _lblCompactRegion.UseMnemonic = false;
            _lblCompactRegion.Text = "Oyun Sunucusu: Bekleniyor...";
            _lblCompactRegion.ForeColor = ThemeMuted;
            _lblCompactRegion.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            _lblCompactRegion.Dock = DockStyle.Top;
            _lblCompactRegion.Height = Dpi(22);
            _lblCompactRegion.AutoEllipsis = true;
            _lblCompactRegion.BackColor = Color.Transparent;

            _lblCompactHint = new Label();
            _lblCompactHint.UseMnemonic = false;
            _lblCompactHint.Text = "Ctrl+Shift+D: Motoru Aç/Kapat  •  Ctrl+Shift+O: Mini Çubuk";
            _lblCompactHint.ForeColor = ThemeMuted;
            _lblCompactHint.Font = new Font("Segoe UI", 7.75F, FontStyle.Regular);
            _lblCompactHint.Dock = DockStyle.Bottom;
            _lblCompactHint.Height = Dpi(18);
            _lblCompactHint.AutoEllipsis = true;
            _lblCompactHint.BackColor = Color.Transparent;

            statusCard.Controls.Add(_lblCompactHint);
            statusCard.Controls.Add(_lblCompactRegion);
            statusCard.Controls.Add(_lblCompactMetrics);
            statusCard.Controls.Add(_lblCompactProfileDns);

            panel.Controls.Add(statusCard);
            panel.Controls.Add(spacer2);
            panel.Controls.Add(actionRow);
            panel.Controls.Add(spacer1);
            panel.Controls.Add(topRow);

            return panel;
        }

        public void ApplyCompactMode(bool compact)
        {
            if (_rootContainer == null || _compactPanel == null)
            {
                return;
            }

            this.SuspendLayout();
            _rootContainer.SuspendLayout();
            try
            {
                if (compact)
                {
                    if (!_isCompactMode && this.WindowState == FormWindowState.Normal)
                    {
                        if (this.Width >= _fullMinSize.Width && this.Height >= _fullMinSize.Height)
                        {
                            _savedFullSize = this.Size;
                        }
                    }

                    _isCompactMode = true;
                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        this.WindowState = FormWindowState.Normal;
                    }

                    _sidebarPanel.Visible = false;
                    _contentHost.Visible = false;
                    _rootContainer.Padding = new Padding(Dpi(12), Dpi(10), Dpi(12), Dpi(10));
                    _compactPanel.Visible = true;
                    _compactPanel.BringToFront();

                    Size compactMin = new Size(Dpi(440), Dpi(310));
                    Size compactTarget = new Size(Dpi(460), Dpi(325));
                    this.MinimumSize = compactMin;
                    this.Size = compactTarget;
                }
                else
                {
                    Size restore = (_savedFullSize.Width >= _fullMinSize.Width && _savedFullSize.Height >= _fullMinSize.Height)
                        ? _savedFullSize
                        : new Size(Math.Max(_fullMinSize.Width, Dpi(1080)), Math.Max(_fullMinSize.Height, Dpi(720)));

                    _compactPanel.Visible = false;
                    _rootContainer.Padding = new Padding(0);
                    _sidebarPanel.Visible = true;
                    _contentHost.Visible = true;

                    this.MinimumSize = _fullMinSize;
                    this.Size = restore;
                    _isCompactMode = false;
                }

                SyncCompactViewLabels();
            }
            finally
            {
                _rootContainer.ResumeLayout(true);
                this.ResumeLayout(true);
            }
        }

        private void CompactStatusBadge_Paint(object sender, PaintEventArgs e)
        {
            if (_compactBadgePanel == null)
            {
                return;
            }
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color bgColor = _visualRunning ? ThemeEmeraldBg : ThemeRedBg;
            Color borderColor = _visualRunning ? Color.FromArgb(40, 110, 86) : Color.FromArgb(110, 40, 48);
            RectangleF rect = new RectangleF(0.5f, 0.5f, _compactBadgePanel.Width - 1.5f, _compactBadgePanel.Height - 1.5f);
            float radius = (_compactBadgePanel.Height - 2) / 2.0f;
            using (GraphicsPath path = CreateRoundedRectPath(rect, radius))
            using (SolidBrush bg = new SolidBrush(bgColor))
            using (Pen p = new Pen(borderColor, 1))
            {
                e.Graphics.FillPath(bg, path);
                e.Graphics.DrawPath(p, path);
            }
        }

        private void SyncCompactViewLabels()
        {
            if (_compactPanel == null)
            {
                return;
            }

            bool isEn = string.Equals(L.CurrentLanguage, "en", StringComparison.OrdinalIgnoreCase);

            if (_lblCompactProfileDns != null)
            {
                SetTextIfChanged(_lblCompactProfileDns, string.Format(
                    isEn ? "Profile: {0}  •  DNS: {1}" : "Profil: {0}  •  DNS: {1}",
                    GetSelectedModeShortLabel(),
                    GetSelectedDnsDisplayShort()));
            }

            if (_lblCompactMetrics != null)
            {
                string pingDisp = _lastPingDisplayText;
                if (isEn && string.Equals(pingDisp, "Ölçülüyor...", StringComparison.Ordinal))
                {
                    pingDisp = "Measuring...";
                }
                SetTextIfChanged(_lblCompactMetrics, string.Format(
                    isEn ? "Ping: {0}  •  Loss: {1:0.0}%  •  Retrans: {2}" : "Ping: {0}  •  Kayıp: %{1:0.0}  •  Tekrar: {2}",
                    pingDisp,
                    _lastCdnLossPercent,
                    _lastTcpRetransmissions));
                if (_lblPingValue != null && _lblCompactMetrics.ForeColor != _lblPingValue.ForeColor)
                {
                    _lblCompactMetrics.ForeColor = _lblPingValue.ForeColor;
                }
            }

            if (_lblCompactRegion != null)
            {
                if (_lastRobloxServerInfo != null && _lastRobloxServerInfo.Found)
                {
                    string prefix = _lastRobloxServerInfo.IsHighPingWarning ? "⚠ " : string.Empty;
                    string lbl = isEn ? "Game Server" : "Oyun Sunucusu";
                    string regTxt = _lastRobloxServerInfo.PingMs.HasValue
                        ? string.Format("{0}{1}: {2} ({3} ms)", prefix, lbl, _lastRobloxServerInfo.RegionName, _lastRobloxServerInfo.PingMs.Value)
                        : string.Format("{0}{1}: {2}", prefix, lbl, _lastRobloxServerInfo.RegionName);
                    SetTextIfChanged(_lblCompactRegion, regTxt);
                    Color regColor = _lastRobloxServerInfo.IsHighPingWarning ? ThemeAmber : ThemeMuted;
                    if (_lblCompactRegion.ForeColor != regColor)
                    {
                        _lblCompactRegion.ForeColor = regColor;
                    }
                }
                else
                {
                    SetTextIfChanged(_lblCompactRegion, isEn ? "Game Server: Waiting..." : "Oyun Sunucusu: Bekleniyor...");
                    if (_lblCompactRegion.ForeColor != ThemeMuted)
                    {
                        _lblCompactRegion.ForeColor = ThemeMuted;
                    }
                }
            }
        }

        private Panel BuildSidebarPanel()
        {
            Panel sidebar = new Panel();
            sidebar.BackColor = ThemeSidebar;
            sidebar.Width = Dpi(208);
            sidebar.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen p = new Pen(ThemeBorder, 1))
                {
                    e.Graphics.DrawLine(p, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
                }
            };

            // Top Brand Area
            Panel brandPanel = new Panel();
            brandPanel.Dock = DockStyle.Top;
            brandPanel.Height = Dpi(68);
            brandPanel.BackColor = Color.Transparent;

            int logoSz = Dpi(30);
            PictureBox picLogo = new PictureBox();
            picLogo.Image = _headerLogo;
            picLogo.Size = new Size(logoSz, logoSz);
            picLogo.Location = new Point(Dpi(16), Dpi(19));
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;

            _lblHeaderTitle = new Label();
            _lblHeaderTitle.UseMnemonic = false;
            _lblHeaderTitle.Text = "VeloDPI";
            _lblHeaderTitle.Font = new Font("Segoe UI", 13.0F, FontStyle.Bold);
            _lblHeaderTitle.ForeColor = ThemeText;
            _lblHeaderTitle.AutoSize = true;
            _lblHeaderTitle.Location = new Point(Dpi(52), Dpi(20));
            _lblHeaderTitle.BackColor = Color.Transparent;

            _lblVersionPill = new Label();
            _lblVersionPill.UseMnemonic = false;
            _lblVersionPill.Text = "v" + AppVersion;
            _lblVersionPill.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            _lblVersionPill.ForeColor = ThemeMuted;
            _lblVersionPill.AutoSize = false;
            _lblVersionPill.Size = new Size(Dpi(44), Dpi(20));
            _lblVersionPill.TextAlign = ContentAlignment.MiddleCenter;
            _lblVersionPill.Location = new Point(_lblHeaderTitle.Left + _lblHeaderTitle.PreferredWidth + Dpi(8), Dpi(24));
            _lblVersionPill.BackColor = Color.Transparent;
            _lblVersionPill.Paint += delegate(object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF rect = new RectangleF(0.5f, 0.5f, _lblVersionPill.Width - 1.5f, _lblVersionPill.Height - 1.5f);
                using (GraphicsPath path = CreateRoundedRectPath(rect, Dpi(9)))
                using (SolidBrush bg = new SolidBrush(ThemeHover))
                using (Pen border = new Pen(ThemeBorder, 1))
                {
                    e.Graphics.FillPath(bg, path);
                    e.Graphics.DrawPath(border, path);
                }
                TextRenderer.DrawText(
                    e.Graphics,
                    _lblVersionPill.Text,
                    _lblVersionPill.Font,
                    _lblVersionPill.ClientRectangle,
                    _lblVersionPill.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };

            brandPanel.Controls.Add(picLogo);
            brandPanel.Controls.Add(_lblHeaderTitle);
            brandPanel.Controls.Add(_lblVersionPill);

            // Navigation Items Panel
            Panel navPanel = new Panel();
            navPanel.Dock = DockStyle.Fill;
            navPanel.BackColor = Color.Transparent;
            navPanel.Padding = new Padding(Dpi(12), Dpi(6), Dpi(12), Dpi(6));

            int navW = Dpi(182);
            int navH = Dpi(40);
            int navGap = Dpi(6);

            _btnTabLog = CreateNavButton("⌂   Genel Bakış", 0, navW, navH);
            _btnTabLog.Location = new Point(Dpi(12), Dpi(6));

            _btnTabBenchmark = CreateNavButton("⚡  Hız Testi", 1, navW, navH);
            _btnTabBenchmark.Location = new Point(Dpi(12), _btnTabLog.Bottom + navGap);

            _btnTabSettings = CreateNavButton("⚙   Ayarlar & Siteler", 2, navW, navH);
            _btnTabSettings.Location = new Point(Dpi(12), _btnTabBenchmark.Bottom + navGap);

            _btnTabDiagnostics = CreateNavButton("🔧  Kurulum & Tanı", 3, navW, navH);
            _btnTabDiagnostics.Location = new Point(Dpi(12), _btnTabSettings.Bottom + navGap);

            navPanel.Controls.Add(_btnTabLog);
            navPanel.Controls.Add(_btnTabBenchmark);
            navPanel.Controls.Add(_btnTabSettings);
            navPanel.Controls.Add(_btnTabDiagnostics);

            // Bottom Pinned Footer (TR|EN, Basit Mod, Arka Plan)
            Panel footerPanel = new Panel();
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Height = Dpi(92);
            footerPanel.BackColor = Color.Transparent;
            footerPanel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen p = new Pen(ThemeBorder, 1))
                {
                    e.Graphics.DrawLine(p, Dpi(12), 0, footerPanel.Width - Dpi(13), 0);
                }
            };

            RoundedButton langBtn = new RoundedButton();
            langBtn.UseMnemonic = false;
            langBtn.Text = "TR | EN";
            langBtn.Size = new Size(Dpi(74), Dpi(30));
            langBtn.Location = new Point(Dpi(12), Dpi(12));
            langBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            langBtn.BackColor = ThemeSurface;
            langBtn.ForeColor = ThemeText;
            langBtn.BorderColor = ThemeBorder;
            langBtn.BorderWidth = 1;
            langBtn.CornerRadius = Dpi(7);
            langBtn.Cursor = Cursors.Hand;
            _btnLangToggle = langBtn;

            RoundedButton compactBtn = new RoundedButton();
            compactBtn.UseMnemonic = false;
            compactBtn.Text = "◱ Basit Mod";
            compactBtn.Size = new Size(Dpi(102), Dpi(30));
            compactBtn.Location = new Point(Dpi(92), Dpi(12));
            compactBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            compactBtn.BackColor = ThemeSurface;
            compactBtn.ForeColor = ThemeText;
            compactBtn.BorderColor = ThemeBorder;
            compactBtn.BorderWidth = 1;
            compactBtn.CornerRadius = Dpi(7);
            compactBtn.Cursor = Cursors.Hand;
            _btnCompactToggle = compactBtn;

            RoundedButton exitBtn = new RoundedButton();
            exitBtn.UseMnemonic = false;
            exitBtn.Text = "Arka Plan";
            exitBtn.Size = new Size(Dpi(182), Dpi(30));
            exitBtn.Location = new Point(Dpi(12), Dpi(50));
            exitBtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            exitBtn.BackColor = ThemeHover;
            exitBtn.ForeColor = ThemeMuted;
            exitBtn.BorderColor = ThemeBorder;
            exitBtn.BorderWidth = 1;
            exitBtn.CornerRadius = Dpi(7);
            exitBtn.Cursor = Cursors.Hand;
            _btnExitApp = exitBtn;

            footerPanel.Controls.Add(_btnLangToggle);
            footerPanel.Controls.Add(_btnCompactToggle);
            footerPanel.Controls.Add(_btnExitApp);

            sidebar.Controls.Add(navPanel);
            sidebar.Controls.Add(footerPanel);
            sidebar.Controls.Add(brandPanel);

            return sidebar;
        }

        private Button CreateNavButton(string text, int tagIndex, int width, int height)
        {
            RoundedButton btn = new RoundedButton();
            btn.UseMnemonic = false;
            btn.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            btn.Text = text;
            btn.Tag = tagIndex;
            btn.Size = new Size(width, height);
            btn.CornerRadius = Dpi(8);
            btn.IsNavButton = true;
            btn.IsActiveNav = false;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.BackColor = ThemeSidebar;
            btn.ForeColor = ThemeMuted;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private int GetTabIndex(Button btn)
        {
            if (btn == _btnTabLog) return 0;
            if (btn == _btnTabBenchmark) return 1;
            if (btn == _btnTabSettings) return 2;
            return 3;
        }

        private Panel BuildOverviewPage()
        {
            Panel page = new Panel();
            page.BackColor = ThemeBg;

            // 1. Top Hero Connection Card
            CardPanel heroCard = new CardPanel();
            heroCard.Dock = DockStyle.Top;
            heroCard.Height = Dpi(266);
            heroCard.CardBackColor = ThemeSurface;
            heroCard.BorderColor = ThemeBorder;
            heroCard.CornerRadius = Dpi(12);
            heroCard.Padding = new Padding(Dpi(16), Dpi(12), Dpi(16), Dpi(12));

            // Uptime pinned top-right inside Hero Card
            Font uptimeFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);
            int uptimeW = MeasureButtonWidth("Çalışma Süresi: 00:00:00", uptimeFont, 152, 6);
            _lblUptime = new Label();
            _lblUptime.UseMnemonic = false;
            _lblUptime.Text = L.T("status.stopped_label", "Durum: Kapalı");
            _lblUptime.ForeColor = ThemeMuted;
            _lblUptime.Font = uptimeFont;
            _lblUptime.TextAlign = ContentAlignment.MiddleRight;
            _lblUptime.AutoSize = false;
            _lblUptime.Size = new Size(uptimeW, Dpi(22));
            _lblUptime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _lblUptime.Location = new Point(heroCard.Width - uptimeW - Dpi(16), Dpi(10));
            _lblUptime.BackColor = ThemeSurface;

            // Centered inner host for ring, badge, CTAs, and inline 3-column selectors
            Panel heroCenter = new Panel();
            heroCenter.Size = new Size(Dpi(664), Dpi(240));
            heroCenter.BackColor = Color.Transparent;

            _statusRing = new StatusRingControl();
            _statusRing.Size = new Size(Dpi(82), Dpi(82));
            _statusRing.Location = new Point((heroCenter.Width - _statusRing.Width) / 2, Dpi(2));
            _statusRing.IsActive = false;

            Font badgeFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            int badgeW = Dpi(226);
            int badgeH = Dpi(26);
            _statusBadgePanel = new Panel();
            _statusBadgePanel.Size = new Size(badgeW, badgeH);
            _statusBadgePanel.Location = new Point((heroCenter.Width - badgeW) / 2, Dpi(90));
            _statusBadgePanel.BackColor = Color.Transparent;
            _statusBadgePanel.Paint += StatusBadge_Paint;

            _lblStatusBadge = new Label();
            _lblStatusBadge.UseMnemonic = false;
            _lblStatusBadge.Dock = DockStyle.Fill;
            _lblStatusBadge.Text = "●  KAPALI";
            _lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            _lblStatusBadge.Font = badgeFont;
            _lblStatusBadge.ForeColor = ThemeRed;
            _lblStatusBadge.BackColor = Color.Transparent;
            _statusBadgePanel.Controls.Add(_lblStatusBadge);

            int ctaGap = Dpi(12);
            int startW = Dpi(182);
            int wizW = Dpi(176);
            int ctaTotalW = startW + ctaGap + wizW;
            int ctaLeft = (heroCenter.Width - ctaTotalW) / 2;

            RoundedButton startBtn = new RoundedButton();
            startBtn.UseMnemonic = false;
            startBtn.Text = "MOTORU BAŞLAT";
            startBtn.Size = new Size(startW, Dpi(38));
            startBtn.Location = new Point(ctaLeft, Dpi(126));
            startBtn.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            startBtn.BackColor = ThemeEmerald;
            startBtn.ForeColor = Color.White;
            startBtn.CornerRadius = Dpi(9);
            startBtn.Cursor = Cursors.Hand;
            _btnStartStop = startBtn;

            RoundedButton wizBtn = new RoundedButton();
            wizBtn.UseMnemonic = false;
            wizBtn.Text = "✨ En Hafif Ayarı Bul";
            wizBtn.Size = new Size(wizW, Dpi(38));
            wizBtn.Location = new Point(startBtn.Right + ctaGap, Dpi(126));
            wizBtn.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            wizBtn.BackColor = ThemeHover;
            wizBtn.ForeColor = ThemeText;
            wizBtn.BorderColor = ThemeBorder;
            wizBtn.BorderWidth = 1;
            wizBtn.CornerRadius = Dpi(9);
            wizBtn.Cursor = Cursors.Hand;
            _btnQuickWizard = wizBtn;

            // Inline 3-column selectors: Profil + Kapsam/Liste + DNS + Özel...
            int selYLabel = Dpi(176);
            int selYCombo = Dpi(196);
            int profW = Dpi(188);
            int scopeW = Dpi(204);
            int dnsW = Dpi(188);
            int custW = Dpi(58);
            int selGap = Dpi(10);
            int selTotalW = profW + selGap + scopeW + selGap + dnsW + Dpi(6) + custW;
            int selLeft = (heroCenter.Width - selTotalW) / 2;

            _lblHeaderProfile = new Label();
            _lblHeaderProfile.UseMnemonic = false;
            _lblHeaderProfile.Text = L.T("header.profile_short", "Profil");
            _lblHeaderProfile.ForeColor = ThemeMuted;
            _lblHeaderProfile.Font = new Font("Segoe UI", 8.0F, FontStyle.Bold);
            _lblHeaderProfile.AutoSize = true;
            _lblHeaderProfile.Location = new Point(selLeft, selYLabel);
            _lblHeaderProfile.BackColor = Color.Transparent;

            _cboProfile = CreateDarkComboBox(profW);
            _cboProfile.DropDownWidth = Dpi(370);
            _cboProfile.Location = new Point(selLeft, selYCombo);
            _cboProfile.Items.Add(new ProfileOption(
                DpiMode.ZeroStutterAutoTtl,
                "Akıllı Dengeli (Önerilen)",
                "Akıllı Dengeli (Önerilen) — Tüm sitelerde takılmasız ve akıcı",
                "Çoğu internet sağlayıcısında (Türk Telekom, TürkNet, Kablonet vb.) takılma ve hız kaybı olmadan çalışır."));
            _cboProfile.Items.Add(new ProfileOption(
                DpiMode.PureFragmentation,
                "Hafif & Hızlı (%0 Kayıp)",
                "Hafif & Hızlı — %0 hız kaybı, hafif engeller için",
                "Ekstra paket göndermeden sadece en hafif yöntemi kullanır; ping ve indirme hızını hiç etkilemez."));
            _cboProfile.Items.Add(new ProfileOption(
                DpiMode.ClassicFixedTtl5,
                "Klasik Uyumluluk",
                "Klasik Uyumluluk — Eski modem ve ağ kartları için",
                "Akıllı Dengeli modda sorun yaşayan eski modemler veya özel ağ kartları için standart uyumluluk ayarı."));
            _cboProfile.Items.Add(new ProfileOption(
                DpiMode.SuperonlineBadSeq,
                "Tam Güç (Katı ISS)",
                "Tam Güç (Katı ISS) — Superonline ve sıkı engeller için",
                "Superonline gibi sıkı engelleme yapan internet sağlayıcıları için en güçlü engel aşma yöntemi."));
            _cboProfile.Items.Add(new ProfileOption(
                DpiMode.Custom,
                "Özel Ayar (Gelişmiş)",
                "Özel Ayar — Ayarlar > Özel Profil tekniklerini kullanır",
                "Ayarlar > Özel Profil sekmesinde tek tek işaretlediğiniz bypass tekniklerini uygular."));
            _cboProfile.SelectedIndex = 0;

            int scopeLeft = _cboProfile.Right + selGap;
            _lblHeaderScope = new Label();
            _lblHeaderScope.UseMnemonic = false;
            _lblHeaderScope.Text = L.T("header.scope_short", "Kapsam / Liste");
            _lblHeaderScope.ForeColor = ThemeMuted;
            _lblHeaderScope.Font = new Font("Segoe UI", 8.0F, FontStyle.Bold);
            _lblHeaderScope.AutoSize = true;
            _lblHeaderScope.Location = new Point(scopeLeft, selYLabel);
            _lblHeaderScope.BackColor = Color.Transparent;

            _cboScope = CreateDarkComboBox(scopeW);
            _cboScope.DropDownWidth = Dpi(340);
            _cboScope.Location = new Point(scopeLeft, selYCombo);
            PopulateScopeDropdown("all_traffic");

            int dnsLeft = _cboScope.Right + selGap;
            _lblHeaderDns = new Label();
            _lblHeaderDns.UseMnemonic = false;
            _lblHeaderDns.Text = L.T("header.dns_short", "DNS");
            _lblHeaderDns.ForeColor = ThemeMuted;
            _lblHeaderDns.Font = new Font("Segoe UI", 8.0F, FontStyle.Bold);
            _lblHeaderDns.AutoSize = true;
            _lblHeaderDns.Location = new Point(dnsLeft, selYLabel);
            _lblHeaderDns.BackColor = Color.Transparent;

            _cboDns = CreateDarkComboBox(dnsW);
            _cboDns.DropDownWidth = Dpi(336);
            _cboDns.Location = new Point(dnsLeft, selYCombo);
            _cboDns.Items.Add(new DnsOption("dns.cloudflare", "Cloudflare — Hızlı (1.1.1.1)", "1.1.1.1", 53, false, null, false));
            _cboDns.Items.Add(new DnsOption("dns.quad9", "Quad9 — Güvenli (9.9.9.9)", "9.9.9.9", 53, false, null, false));
            _cboDns.Items.Add(new DnsOption("dns.adguard", "AdGuard — Reklam Korumalı (94.140.14.140)", "94.140.14.140", 53, false, null, false));
            _cboDns.Items.Add(new DnsOption("dns.adguard_5353", "AdGuard — Engel Aşan Port 5353", "94.140.14.140", 5353, false, null, false));
            _cboDns.Items.Add(new DnsOption("dns.opendns_5353", "OpenDNS — Engel Aşan Port 5353", "208.67.222.222", 5353, false, null, false));
            _cboDns.Items.Add(new DnsOption("dns.doh_cloudflare", "Şifreli DNS — Cloudflare (En Güvenli)", "1.1.1.1", 53, true, "https://1.1.1.1/dns-query", false));
            _cboDns.Items.Add(new DnsOption("dns.doh_opendns", "Şifreli DNS — OpenDNS", "208.67.222.222", 53, true, "https://208.67.222.222/dns-query", false));
            _cboDns.Items.Add(new DnsOption("dns.doh_adguard", "Şifreli DNS — AdGuard", "94.140.14.140", 53, true, "https://94.140.14.140/dns-query", false));
            _cboDns.Items.Add(new DnsOption("dns.doh_google", "Şifreli DNS — Google", "8.8.8.8", 53, true, "https://8.8.8.8/dns-query", false));
            _cboDns.SelectedIndex = 0;

            _btnCustomDns = CreateActionButton("Özel...", ThemeHover, 58, 29);
            _btnCustomDns.Font = new Font("Segoe UI", 8.0F, FontStyle.Bold);
            _btnCustomDns.Size = new Size(custW, Dpi(29));
            _btnCustomDns.Location = new Point(_cboDns.Right + Dpi(6), selYCombo);

            heroCenter.Controls.Add(_statusRing);
            heroCenter.Controls.Add(_statusBadgePanel);
            heroCenter.Controls.Add(_btnStartStop);
            heroCenter.Controls.Add(_btnQuickWizard);
            heroCenter.Controls.Add(_lblHeaderProfile);
            heroCenter.Controls.Add(_cboProfile);
            heroCenter.Controls.Add(_lblHeaderScope);
            heroCenter.Controls.Add(_cboScope);
            heroCenter.Controls.Add(_lblHeaderDns);
            heroCenter.Controls.Add(_cboDns);
            heroCenter.Controls.Add(_btnCustomDns);

            heroCard.Controls.Add(heroCenter);
            heroCard.Controls.Add(_lblUptime);
            heroCenter.SendToBack();
            _lblUptime.BringToFront();
            heroCard.Resize += delegate(object sender, EventArgs e)
            {
                int cx = Math.Max(Dpi(8), (heroCard.ClientSize.Width - heroCenter.Width) / 2);
                int cy = Math.Max(Dpi(8), (heroCard.ClientSize.Height - heroCenter.Height) / 2);
                heroCenter.Location = new Point(cx, cy);
                _lblUptime.Location = new Point(heroCard.ClientSize.Width - _lblUptime.Width - Dpi(16), Dpi(10));
                heroCenter.SendToBack();
                _lblUptime.BringToFront();
            };

            Panel spacer1 = new Panel();
            spacer1.Dock = DockStyle.Top;
            spacer1.Height = Dpi(12);
            spacer1.BackColor = ThemeBg;

            // 2. Middle 3-Card Telemetry Row
            TableLayoutPanel telemetryRow = new TableLayoutPanel();
            telemetryRow.Dock = DockStyle.Top;
            telemetryRow.Height = Dpi(120);
            telemetryRow.ColumnCount = 3;
            telemetryRow.RowCount = 1;
            telemetryRow.BackColor = ThemeBg;
            telemetryRow.Margin = new Padding(0);
            telemetryRow.Padding = new Padding(0);
            telemetryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            telemetryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            telemetryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            telemetryRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0F));

            int cardGap = Dpi(12);
            MiniSparklineControl unusedSpark;

            _cardPing = CreateOverviewTelemetryCard("Anlık Ping", ThemeEmeraldBright, true, out _lblCardPingTitle, out _lblPingValue, out _lblPingSub, out _sparkPing);
            _lblPingValue.Text = "Ölçülüyor...";
            _lblPingValue.ForeColor = ThemeEmeraldBright;
            _lblPingSub.Text = "DNS: 1.1.1.1 • Kayıp: %0.0";
            _cardPing.Margin = new Padding(0, 0, cardGap, 0);

            _cardSni = CreateOverviewTelemetryCard("Oyun Sunucusu", ThemeText, false, out _lblCardServerTitle, out _lblSniValue, out _lblSniSub, out unusedSpark);
            _lblSniValue.Text = L.T("status.waiting", "Bekleniyor...");
            _lblSniValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _lblSniValue.AutoEllipsis = true;
            _lblSniSub.Text = L.T("telemetry.profile_prefix", "Profil: ") + GetSelectedModeShortLabel();
            _cardSni.Margin = new Padding(0, 0, cardGap, 0);

            _cardTls = CreateOverviewTelemetryCard("Koruma", ThemeEmerald, false, out _lblCardProtectTitle, out _lblTlsValue, out _lblTlsSub, out unusedSpark);
            _lblTlsValue.Text = L.T("telemetry.protect_exempt", "Banka & Anti-Cheat Muaf");
            _lblTlsValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _lblTlsValue.AutoEllipsis = true;
            _lblTlsSub.Font = new Font("Segoe UI", 7.35F, FontStyle.Regular);
            _lblTlsSub.Text = L.F("telemetry.protect_sub_fmt", 0, 0, 0, 0);
            _cardTls.Margin = new Padding(0);

            telemetryRow.Controls.Add(_cardPing, 0, 0);
            telemetryRow.Controls.Add(_cardSni, 1, 0);
            telemetryRow.Controls.Add(_cardTls, 2, 0);

            Panel spacer2 = new Panel();
            spacer2.Dock = DockStyle.Top;
            spacer2.Height = Dpi(12);
            spacer2.BackColor = ThemeBg;

            // 3. Bottom Card: 4 Sleek ISP Quick Preset Pills + Compact Live Activity Log
            CardPanel bottomCard = new CardPanel();
            bottomCard.Dock = DockStyle.Fill;
            bottomCard.CardBackColor = ThemeSurface;
            bottomCard.BorderColor = ThemeBorder;
            bottomCard.CornerRadius = Dpi(12);
            bottomCard.Padding = new Padding(Dpi(14), Dpi(10), Dpi(14), Dpi(10));

            Panel bottomToolbar = new Panel();
            bottomToolbar.Dock = DockStyle.Top;
            bottomToolbar.Height = Dpi(38);
            bottomToolbar.BackColor = Color.Transparent;

            FlowLayoutPanel ispPillsFlow = new FlowLayoutPanel();
            ispPillsFlow.Location = new Point(0, Dpi(2));
            ispPillsFlow.Size = new Size(Dpi(520), Dpi(34));
            ispPillsFlow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ispPillsFlow.WrapContents = false;
            ispPillsFlow.BackColor = Color.Transparent;

            _ispQuickButtons = new List<Button>();
            IspPreset[] allPresets = IspPresets.GetAll();
            for (int i = 0; i < allPresets.Length; i++)
            {
                IspPreset preset = allPresets[i];
                string shortName = preset.Name.Replace(" Fiber", "");
                RoundedButton pill = new RoundedButton();
                pill.UseMnemonic = false;
                pill.Text = shortName;
                pill.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
                pill.Size = new Size(MeasureButtonWidth(shortName, pill.Font, 88, 22), Dpi(28));
                pill.Margin = new Padding(0, Dpi(1), Dpi(8), 0);
                pill.BackColor = ThemeInputBg;
                pill.ForeColor = ThemeText;
                pill.BorderColor = ThemeBorder;
                pill.BorderWidth = 1;
                pill.CornerRadius = Dpi(14);
                pill.Cursor = Cursors.Hand;
                pill.Tag = preset;
                IspPreset capturedPreset = preset;
                pill.Click += delegate(object sender, EventArgs e) { ApplyIspPreset(capturedPreset); };
                _toolTip.SetToolTip(pill, preset.Name + " — " + preset.GetDescription(L.CurrentLanguage));
                _ispQuickButtons.Add(pill);
                ispPillsFlow.Controls.Add(pill);
            }

            _btnFlushPrewarm = CreateActionButton("Önbelleği Yenile", ThemeHover, 118, 28);
            _btnFlushPrewarm.Font = new Font("Segoe UI", 8.0F, FontStyle.Bold);
            _btnFlushPrewarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnFlushPrewarm.Location = new Point(bottomToolbar.Width - _btnFlushPrewarm.Width, Dpi(3));

            _btnClearLog = CreateActionButton("Temizle", ThemeHover, 78, 28);
            _btnClearLog.Font = new Font("Segoe UI", 8.0F, FontStyle.Bold);
            _btnClearLog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnClearLog.Location = new Point(_btnFlushPrewarm.Left - Dpi(6) - _btnClearLog.Width, Dpi(3));

            bottomToolbar.Resize += delegate(object sender, EventArgs e)
            {
                _btnFlushPrewarm.Location = new Point(bottomToolbar.ClientSize.Width - _btnFlushPrewarm.Width, Dpi(3));
                _btnClearLog.Location = new Point(_btnFlushPrewarm.Left - Dpi(6) - _btnClearLog.Width, Dpi(3));
                ispPillsFlow.Width = Math.Max(Dpi(120), _btnClearLog.Left - Dpi(8));
            };

            bottomToolbar.Controls.Add(ispPillsFlow);
            bottomToolbar.Controls.Add(_btnClearLog);
            bottomToolbar.Controls.Add(_btnFlushPrewarm);

            CardPanel logBoxFrame = new CardPanel();
            logBoxFrame.Dock = DockStyle.Fill;
            logBoxFrame.CardBackColor = ThemeInputBg;
            logBoxFrame.BorderColor = ThemeBorder;
            logBoxFrame.CornerRadius = Dpi(8);
            logBoxFrame.Padding = new Padding(Dpi(10), Dpi(8), Dpi(10), Dpi(8));

            _rtbLog = new RichTextBox();
            _rtbLog.Dock = DockStyle.Fill;
            _rtbLog.ReadOnly = true;
            _rtbLog.BorderStyle = BorderStyle.None;
            _rtbLog.BackColor = ThemeInputBg;
            _rtbLog.ForeColor = Color.FromArgb(203, 213, 225);
            _rtbLog.Font = new Font("Consolas", 8.75F, FontStyle.Regular);
            _rtbLog.WordWrap = true;
            _rtbLog.DetectUrls = false;
            _rtbLog.HideSelection = false;
            _rtbLog.ScrollBars = RichTextBoxScrollBars.Vertical;

            logBoxFrame.Controls.Add(_rtbLog);

            bottomCard.Controls.Add(logBoxFrame);
            bottomCard.Controls.Add(bottomToolbar);

            page.Controls.Add(bottomCard);
            page.Controls.Add(spacer2);
            page.Controls.Add(telemetryRow);
            page.Controls.Add(spacer1);
            page.Controls.Add(heroCard);

            return page;
        }

        private CardPanel CreateOverviewTelemetryCard(
            string title,
            Color sparkColor,
            bool includeSparkline,
            out Label titleLabel,
            out Label valueLabel,
            out Label subLabel,
            out MiniSparklineControl sparkline)
        {
            CardPanel card = new CardPanel();
            card.Dock = DockStyle.Fill;
            card.CardBackColor = ThemeSurface;
            card.BorderColor = ThemeBorder;
            card.CornerRadius = Dpi(12);
            card.Padding = new Padding(Dpi(14), Dpi(10), Dpi(14), Dpi(10));

            titleLabel = new Label();
            titleLabel.UseMnemonic = false;
            titleLabel.Text = title;
            titleLabel.ForeColor = ThemeMuted;
            titleLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = Dpi(18);
            titleLabel.BackColor = Color.Transparent;

            valueLabel = new Label();
            valueLabel.UseMnemonic = false;
            valueLabel.Text = "-";
            valueLabel.ForeColor = ThemeText;
            valueLabel.Font = new Font("Segoe UI", 16.0F, FontStyle.Bold);
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            valueLabel.BackColor = Color.Transparent;

            subLabel = new Label();
            subLabel.UseMnemonic = false;
            subLabel.Text = "";
            subLabel.ForeColor = ThemeMuted;
            subLabel.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular);
            subLabel.Dock = DockStyle.Bottom;
            subLabel.Height = Dpi(18);
            subLabel.AutoEllipsis = true;
            subLabel.BackColor = Color.Transparent;

            sparkline = null;
            if (includeSparkline)
            {
                sparkline = new MiniSparklineControl();
                sparkline.Dock = DockStyle.Bottom;
                sparkline.Height = Dpi(26);
                sparkline.LineColor = sparkColor;
            }

            card.Controls.Add(valueLabel);
            if (sparkline != null)
            {
                card.Controls.Add(sparkline);
            }
            card.Controls.Add(subLabel);
            card.Controls.Add(titleLabel);

            return card;
        }

        private Panel BuildBenchmarkTabPanel()
        {
            Panel panel = new Panel();
            panel.Width = Dpi(860);
            panel.BackColor = ThemeBg;

            CardPanel surface = new CardPanel();
            surface.Dock = DockStyle.Fill;
            surface.CardBackColor = ThemeSurface;
            surface.BorderColor = ThemeBorder;
            surface.CornerRadius = Dpi(12);
            surface.Padding = new Padding(Dpi(14));

            _panelBenchToolbar = new Panel();
            _panelBenchToolbar.Dock = DockStyle.Top;
            _panelBenchToolbar.Width = Dpi(830);
            _panelBenchToolbar.Height = Dpi(46);
            _panelBenchToolbar.BackColor = Color.Transparent;

            _btnRunBenchmark = CreateActionButton(L.T("bench.start_btn", "Hız Testini Başlat"), ThemeBlue, 154, 34);
            _btnRunBenchmark.Location = new Point(0, Dpi(2));

            _btnAutoTune = CreateActionButton(L.T("bench.autotune_btn", "⚡ En Hızlı DNS'i Seç"), ThemeEmeraldDark, 162, 34);
            _btnAutoTune.Location = new Point(_btnRunBenchmark.Right + Dpi(8), Dpi(2));

            _lblBenchmarkSummary = new Label();
            _lblBenchmarkSummary.UseMnemonic = false;
            _lblBenchmarkSummary.Text = L.T("bench.summary_idle", "En hızlı ve en düşük ping veren DNS sunucusunu tek tıkla ölçün veya otomatik seçin.");
            _lblBenchmarkSummary.ForeColor = ThemeMuted;
            _lblBenchmarkSummary.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            _lblBenchmarkSummary.Location = new Point(_btnAutoTune.Right + Dpi(12), Dpi(9));
            _lblBenchmarkSummary.Size = new Size(Math.Max(Dpi(80), _panelBenchToolbar.Width - _btnAutoTune.Right - Dpi(16)), Dpi(24));
            _lblBenchmarkSummary.AutoEllipsis = true;
            _lblBenchmarkSummary.BackColor = Color.Transparent;

            _panelBenchToolbar.Resize += delegate(object sender, EventArgs e)
            {
                LayoutBenchmarkToolbar();
            };

            _panelBenchToolbar.Controls.Add(_btnRunBenchmark);
            _panelBenchToolbar.Controls.Add(_btnAutoTune);
            _panelBenchToolbar.Controls.Add(_lblBenchmarkSummary);

            CardPanel gridFrame = new CardPanel();
            gridFrame.Dock = DockStyle.Fill;
            gridFrame.CardBackColor = ThemeInputBg;
            gridFrame.BorderColor = ThemeBorder;
            gridFrame.CornerRadius = Dpi(8);
            gridFrame.Padding = new Padding(Dpi(4));

            _dgvBenchmark = new DarkDataGridView();
            ConfigureDarkGridView(_dgvBenchmark);

            AddGridColumn(_dgvBenchmark, "colProvider", L.T("bench.col.provider", "Sağlayıcı"), 14);
            AddGridColumn(_dgvBenchmark, "colDnsIp", L.T("bench.col.server", "Sunucu Adresi"), 13);
            AddGridColumn(_dgvBenchmark, "colDomain", L.T("bench.col.domain", "Test Sitesi"), 14);
            AddGridColumn(_dgvBenchmark, "colResolvedIp", L.T("bench.col.resolved_ip", "IP Adresi"), 13);
            AddGridColumn(_dgvBenchmark, "colDnsMs", L.T("bench.col.dns_ms", "Yanıt Süresi"), 10);
            AddGridColumn(_dgvBenchmark, "colPingMs", L.T("bench.col.ping", "Ping"), 8);
            AddGridColumn(_dgvBenchmark, "colJitterMs", L.T("bench.col.jitter", "Dalgalanma"), 15);
            AddGridColumn(_dgvBenchmark, "colStatus", L.T("bench.col.status", "Durum"), 13);

            gridFrame.Controls.Add(_dgvBenchmark);

            surface.Controls.Add(gridFrame);
            surface.Controls.Add(_panelBenchToolbar);
            panel.Controls.Add(surface);

            return panel;
        }

        private Panel BuildDiagnosticsTabPanel()
        {
            Panel panel = new Panel();
            panel.Width = Dpi(860);
            panel.BackColor = ThemeBg;

            CardPanel surface = new CardPanel();
            surface.Dock = DockStyle.Fill;
            surface.CardBackColor = ThemeSurface;
            surface.BorderColor = ThemeBorder;
            surface.CornerRadius = Dpi(12);
            surface.Padding = new Padding(Dpi(14));

            // FlowLayoutPanel wraps cleanly at 940px or 150% DPI with zero clipping
            FlowLayoutPanel toolbar = new FlowLayoutPanel();
            toolbar.Dock = DockStyle.Top;
            toolbar.AutoSize = true;
            toolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            toolbar.WrapContents = true;
            toolbar.FlowDirection = FlowDirection.LeftToRight;
            toolbar.BackColor = Color.Transparent;
            toolbar.Margin = new Padding(0);
            toolbar.Padding = new Padding(0, 0, 0, Dpi(2));

            _btnRunDiagnostics = CreateToolbarFlowButton("🔍 Bağlantı Kontrolü", ThemeBlue, 152, 32);
            _btnRunRegionPing = CreateToolbarFlowButton("🌍 Sunucu Ping Ölç", ThemeEmeraldDark, 146, 32);
            _btnStrategyFinder = CreateToolbarFlowButton("✨ En Hafif Ayarı Bul", ThemeBlueDark, 166, 32);
            _btnServerHistory = CreateToolbarFlowButton("📜 Oyun Sunucu Geçmişi", ThemeHover, 172, 32);
            _btnExportReport = CreateToolbarFlowButton("📤 Destek Raporu Kaydet", ThemeHover, 168, 32);
            _btnCheckUpdate = CreateToolbarFlowButton("🔄 Güncelleme Kontrolü", ThemeHover, 164, 32);

            toolbar.Controls.Add(_btnRunDiagnostics);
            toolbar.Controls.Add(_btnRunRegionPing);
            toolbar.Controls.Add(_btnStrategyFinder);
            toolbar.Controls.Add(_btnServerHistory);
            toolbar.Controls.Add(_btnExportReport);
            toolbar.Controls.Add(_btnCheckUpdate);

            Panel filterBar = new Panel();
            filterBar.Dock = DockStyle.Top;
            filterBar.Height = Dpi(26);
            filterBar.BackColor = ThemeSurface;

            _chkStopOnFirstPass = CreateSettingsCheckBox("Çalışan ilk en hafif ayarda dur (Hızlı ve önerilen)", true);
            _chkStopOnFirstPass.Location = new Point(0, Dpi(3));
            filterBar.Controls.Add(_chkStopOnFirstPass);

            Panel summaryBar = new Panel();
            summaryBar.Dock = DockStyle.Top;
            summaryBar.Height = Dpi(28);
            summaryBar.BackColor = ThemeSurface;

            _lblDiagnosticsSummary = new Label();
            _lblDiagnosticsSummary.UseMnemonic = false;
            _lblDiagnosticsSummary.Text = L.T("diag.summary_idle", "Hangi ayarı seçeceğinizi bilmiyorsanız '✨ En Hafif Ayarı Bul' düğmesine basın; en hızlı çalışan ayarı sizin için otomatik bulur.");
            _lblDiagnosticsSummary.ForeColor = ThemeMuted;
            _lblDiagnosticsSummary.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            _lblDiagnosticsSummary.Dock = DockStyle.Fill;
            _lblDiagnosticsSummary.TextAlign = ContentAlignment.MiddleLeft;
            _lblDiagnosticsSummary.AutoEllipsis = true;
            _lblDiagnosticsSummary.BackColor = Color.Transparent;
            summaryBar.Controls.Add(_lblDiagnosticsSummary);

            CardPanel gridFrame = new CardPanel();
            gridFrame.Dock = DockStyle.Fill;
            gridFrame.CardBackColor = ThemeInputBg;
            gridFrame.BorderColor = ThemeBorder;
            gridFrame.CornerRadius = Dpi(8);
            gridFrame.Padding = new Padding(Dpi(4));

            _dgvDiagnostics = new DarkDataGridView();
            ConfigureDarkGridView(_dgvDiagnostics);
            SetupDiagnosticsGridColumns();

            gridFrame.Controls.Add(_dgvDiagnostics);

            surface.Controls.Add(gridFrame);
            surface.Controls.Add(summaryBar);
            surface.Controls.Add(filterBar);
            surface.Controls.Add(toolbar);
            panel.Controls.Add(surface);

            return panel;
        }

        private void ApplyTooltips()
        {
            if (_toolTip == null)
            {
                return;
            }

            // Header, Sidebar & Compact controls
            _toolTip.SetToolTip(_btnLangToggle, L.T("tip.lang_toggle"));
            _toolTip.SetToolTip(_btnCompactToggle, L.T("tip.compact_toggle"));
            _toolTip.SetToolTip(_btnQuickWizard, L.T("tip.quick_wizard"));
            _toolTip.SetToolTip(_btnStartStop, L.T("tip.start_stop"));
            _toolTip.SetToolTip(_btnExitApp, L.T("tip.exit_tray"));
            _toolTip.SetToolTip(_btnCompactExit, L.T("tip.exit_tray"));
            _toolTip.SetToolTip(_btnCompactAdvanced, L.T("tip.compact_advanced"));
            _toolTip.SetToolTip(_btnCompactStartStop, L.T("tip.compact_start_stop"));
            _toolTip.SetToolTip(_btnCompactWizard, L.T("tip.compact_wizard"));
            _toolTip.SetToolTip(_statusBadgePanel, L.T("tip.status_badge"));
            _toolTip.SetToolTip(_lblStatusBadge, L.T("tip.status_badge"));
            _toolTip.SetToolTip(_cboProfile, L.T("tip.cbo_profile"));
            if (_cboScope != null) _toolTip.SetToolTip(_cboScope, L.T("tip.cbo_scope"));
            _toolTip.SetToolTip(_cboDns, L.T("tip.cbo_dns"));
            _toolTip.SetToolTip(_btnCustomDns, L.T("tip.custom_dns"));
            _toolTip.SetToolTip(_lblUptime, L.T("tip.uptime"));

            // Overview ISP quick pills
            if (_ispQuickButtons != null)
            {
                for (int i = 0; i < _ispQuickButtons.Count; i++)
                {
                    Button pill = _ispQuickButtons[i];
                    IspPreset preset = pill != null ? (pill.Tag as IspPreset) : null;
                    if (pill != null && preset != null)
                    {
                        _toolTip.SetToolTip(pill, preset.Name + " — " + preset.GetDescription(L.CurrentLanguage));
                    }
                }
            }

            // Telemetry cards
            SetTelemetryCardTooltip(_cardPing, _lblPingValue, L.T("tip.card_ping"));
            SetTelemetryCardTooltip(_cardTls, _lblTlsValue, L.T("tip.card_protect"));
            SetTelemetryCardTooltip(_cardSni, _lblSniValue, L.T("tip.card_server"));

            // Navigation tabs
            _toolTip.SetToolTip(_btnTabLog, L.T("tip.nav_overview"));
            _toolTip.SetToolTip(_btnTabBenchmark, L.T("tip.nav_speedtest"));
            _toolTip.SetToolTip(_btnTabSettings, L.T("tip.nav_settings"));
            _toolTip.SetToolTip(_btnTabDiagnostics, L.T("tip.nav_diagnostics"));

            // Page 0 log buttons
            _toolTip.SetToolTip(_btnClearLog, L.T("tip.clear_log"));
            _toolTip.SetToolTip(_btnFlushPrewarm, L.T("tip.flush_dns"));

            // Page 1 buttons
            _toolTip.SetToolTip(_btnRunBenchmark, L.T("tip.run_benchmark"));
            _toolTip.SetToolTip(_btnAutoTune, L.T("tip.autotune"));

            // Page 2 checkboxes & buttons
            _toolTip.SetToolTip(_chkAutoStart, L.T("tip.chk_autostart"));
            _toolTip.SetToolTip(_chkGameMode, L.T("tip.chk_gamemode"));
            _toolTip.SetToolTip(_chkGameModeAutoStop, L.T("tip.chk_gamemode_stop"));
            _toolTip.SetToolTip(_chkMiniOverlay, L.T("tip.chk_overlay"));
            _toolTip.SetToolTip(_chkSoundFeedback, L.T("tip.chk_sound"));
            _toolTip.SetToolTip(_chkBlockQuic, L.T("tip.chk_quic"));
            _toolTip.SetToolTip(_chkEnableWhitelist, L.T("tip.chk_whitelist"));
            _toolTip.SetToolTip(_chkAutoHeal, L.T("tip.chk_autoheal"));
            _toolTip.SetToolTip(_chkBlockNonEuRoblox, L.T("region.lock_tooltip"));
            _toolTip.SetToolTip(_cboIspPreset, L.T("tip.cbo_isp"));
            _toolTip.SetToolTip(_btnApplyIspPreset, L.T("tip.btn_apply_isp"));
            _toolTip.SetToolTip(_btnLatencyTweaks, L.T("tip.btn_tweaks"));
            _toolTip.SetToolTip(_btnDefenderGuide, L.T("tip.btn_defender"));
            _toolTip.SetToolTip(_btnExportProfile, L.T("tip.btn_export_profile"));
            _toolTip.SetToolTip(_btnImportProfile, L.T("tip.btn_import_profile"));
            _toolTip.SetToolTip(_btnEditBlacklist, L.T("tip.btn_edit_blacklist"));
            _toolTip.SetToolTip(_btnEditWhitelist, L.T("tip.btn_edit_whitelist"));
            _toolTip.SetToolTip(_txtQuickAddDomain, L.T("tip.txt_quick_add"));
            _toolTip.SetToolTip(_btnQuickAddDomain, L.T("tip.btn_quick_add"));
            _toolTip.SetToolTip(_txtSearchDomain, L.T("tip.txt_search"));
            _toolTip.SetToolTip(_btnSaveList, L.T("tip.btn_save_list"));
            _toolTip.SetToolTip(_btnReloadList, L.T("tip.btn_reload_list"));
            _toolTip.SetToolTip(_btnPresetRobloxDiscord, L.T("tip.preset_both"));
            _toolTip.SetToolTip(_btnPresetRobloxOnly, L.T("tip.preset_roblox"));
            _toolTip.SetToolTip(_btnPresetDiscordOnly, L.T("tip.preset_discord"));
            _toolTip.SetToolTip(_btnPresetTurkiyeGenel, L.T("tip.preset_tr_general"));

            // Page 3 controls
            _toolTip.SetToolTip(_btnRunDiagnostics, L.T("tip.btn_diag"));
            _toolTip.SetToolTip(_btnRunRegionPing, L.T("tip.btn_region_ping"));
            _toolTip.SetToolTip(_btnStrategyFinder, L.T("tip.btn_wizard"));
            _toolTip.SetToolTip(_btnServerHistory, L.T("tip.btn_history"));
            _toolTip.SetToolTip(_chkStopOnFirstPass, L.T("tip.chk_stop_first"));
            _toolTip.SetToolTip(_btnExportReport, L.T("tip.btn_export_report"));
            _toolTip.SetToolTip(_btnCheckUpdate, L.T("tip.btn_check_update"));
        }

        private void SetTelemetryCardTooltip(CardPanel card, Label valueLabel, string text)
        {
            if (card != null)
            {
                _toolTip.SetToolTip(card, text);
                for (int i = 0; i < card.Controls.Count; i++)
                {
                    Control child = card.Controls[i];
                    if (child != null && child != _lblPingSub && child != _lblSniSub)
                    {
                        _toolTip.SetToolTip(child, text);
                    }
                }
            }
            if (valueLabel != null)
            {
                _toolTip.SetToolTip(valueLabel, text);
            }
        }

        private Button CreateToolbarFlowButton(string text, Color backColor, int minLogicalWidth, int logicalHeight)
        {
            if (_toolbarFlowFont == null)
            {
                _toolbarFlowFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
            RoundedButton btn = new RoundedButton();
            btn.UseMnemonic = false;
            btn.Font = _toolbarFlowFont;
            btn.Text = text;
            btn.Size = new Size(MeasureButtonWidth(text, btn.Font, minLogicalWidth, 22), Dpi(logicalHeight));
            btn.Margin = new Padding(0, 0, Dpi(6), Dpi(6));
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.CornerRadius = Dpi(8);
            if (backColor == ThemeHover || backColor == ThemeSurface || backColor == ThemeInputBg)
            {
                btn.BorderColor = ThemeBorder;
                btn.BorderWidth = 1;
            }
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void SetupDiagnosticsGridColumns()
        {
            _activeDiagGridMode = 0;
            _dgvDiagnostics.Columns.Clear();
            _dgvDiagnostics.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _dgvDiagnostics.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _dgvDiagnostics.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AddGridColumn(_dgvDiagnostics, "colCheckName", L.T("diag.col.check", "Kontrol"), 24);
            AddGridColumn(_dgvDiagnostics, "colCheckPassed", L.T("diag.col.status", "Durum"), 14);
            AddGridColumn(_dgvDiagnostics, "colCheckDetails", L.T("diag.col.details", "Detaylar"), 34);
            AddGridColumn(_dgvDiagnostics, "colCheckRec", L.T("diag.col.rec", "Öneri"), 28);
        }

        private void SetupRegionPingGridColumns()
        {
            _activeDiagGridMode = 1;
            _dgvDiagnostics.Columns.Clear();
            _dgvDiagnostics.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvDiagnostics.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvDiagnostics.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            AddGridColumn(_dgvDiagnostics, "colRegionName", L.T("region.col.target", "Bölge / Hedef"), 22);
            AddGridColumn(_dgvDiagnostics, "colTargetHost", L.T("region.col.host", "Sunucu"), 18);
            AddGridColumn(_dgvDiagnostics, "colResolvedIp", L.T("region.col.ip", "IP Adresi"), 16);
            AddGridColumn(_dgvDiagnostics, "colRegionPing", L.T("region.col.ping", "Ping"), 10);
            AddGridColumn(_dgvDiagnostics, "colRegionJitter", L.T("region.col.jitter", "Dalgalanma"), 14);
            AddGridColumn(_dgvDiagnostics, "colRegionStatus", L.T("region.col.status", "Durum"), 20);
        }

        private void SetupStrategyFinderGridColumns()
        {
            _activeDiagGridMode = 2;
            _dgvDiagnostics.Columns.Clear();
            _dgvDiagnostics.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvDiagnostics.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvDiagnostics.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            AddGridColumn(_dgvDiagnostics, "colStrategyProfile", L.T("wizard.col.tier", "Kademe ve Yöntem"), 24);
            AddGridColumn(_dgvDiagnostics, "colStrategyImpact", L.T("wizard.col.impact", "Hız Etkisi"), 18);
            AddGridColumn(_dgvDiagnostics, "colStrategyDns", L.T("wizard.col.dns", "DNS"), 15);
            AddGridColumn(_dgvDiagnostics, "colStrategyPassed", L.T("wizard.col.pass", "Başarı"), 9);
            AddGridColumn(_dgvDiagnostics, "colStrategyRtt", L.T("wizard.col.rtt", "Süre"), 9);
            AddGridColumn(_dgvDiagnostics, "colStrategyStatus", L.T("wizard.col.result", "Sonuç"), 25);
        }

        private void SetupServerHistoryGridColumns()
        {
            _activeDiagGridMode = 3;
            _dgvDiagnostics.Columns.Clear();
            _dgvDiagnostics.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvDiagnostics.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvDiagnostics.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            AddGridColumn(_dgvDiagnostics, "colHistTime", L.T("hist.col.time", "Saat"), 14);
            AddGridColumn(_dgvDiagnostics, "colHistEndpoint", L.T("hist.col.endpoint", "Sunucu IP:Port"), 24);
            AddGridColumn(_dgvDiagnostics, "colHistRegion", L.T("hist.col.region", "Bölge"), 24);
            AddGridColumn(_dgvDiagnostics, "colHistPing", L.T("hist.col.ping", "Ping"), 14);
            AddGridColumn(_dgvDiagnostics, "colHistStatus", L.T("hist.col.status", "Durum"), 24);
        }

        private void ConfigureDarkGridView(DarkDataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = ThemeInputBg;
            grid.GridColor = ThemeBorder;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = Dpi(34);
            grid.RowTemplate.Height = Dpi(30);

            grid.ColumnHeadersDefaultCellStyle.BackColor = ThemeSurface;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = ThemeText;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.0F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ThemeSurface;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(Dpi(6), 0, Dpi(6), 0);

            Color neutralSelBg = Color.FromArgb(30, 41, 59);
            grid.DefaultCellStyle.BackColor = ThemeInputBg;
            grid.DefaultCellStyle.ForeColor = ThemeText;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.0F, FontStyle.Regular);
            grid.DefaultCellStyle.SelectionBackColor = neutralSelBg;
            grid.DefaultCellStyle.SelectionForeColor = ThemeText;
            grid.DefaultCellStyle.Padding = new Padding(Dpi(6), Dpi(2), Dpi(6), Dpi(2));

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(15, 19, 28);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = ThemeText;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = neutralSelBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = ThemeText;
        }

        private void AddGridColumn(DataGridView grid, string name, string header, float weight)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.FillWeight = weight;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Columns.Add(col);
        }

        private Panel BuildSettingsTabPanel()
        {
            Panel outerPanel = new Panel();
            outerPanel.Width = Dpi(860);
            outerPanel.BackColor = ThemeBg;

            // Top sub-tab bar: [General Settings & Site Lists] | [Custom Profile (Bypass Techniques)]
            _panelSettingsSubTabs = new Panel();
            _panelSettingsSubTabs.Dock = DockStyle.Top;
            _panelSettingsSubTabs.Height = Dpi(38);
            _panelSettingsSubTabs.BackColor = ThemeBg;
            _panelSettingsSubTabs.Padding = new Padding(0, 0, 0, Dpi(8));

            _btnSubTabGeneral = CreateActionButton(L.T("settings.subtab.general", "⚙ Genel Ayarlar & Site Listeleri"), ThemeBlue, 224, 30);
            _btnSubTabGeneral.Location = new Point(0, 0);
            _btnSubTabGeneral.Click += delegate(object sender, EventArgs e) { SwitchSettingsSubTab(0); };

            _btnSubTabCustom = CreateActionButton(L.T("settings.subtab.custom", "🎛️ Özel Profil (Bypass Teknikleri)"), ThemeHover, 236, 30);
            _btnSubTabCustom.Location = new Point(_btnSubTabGeneral.Right + Dpi(8), 0);
            _btnSubTabCustom.Click += delegate(object sender, EventArgs e) { SwitchSettingsSubTab(1); };

            _panelSettingsSubTabs.Controls.Add(_btnSubTabGeneral);
            _panelSettingsSubTabs.Controls.Add(_btnSubTabCustom);

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Width = Dpi(860);
            panel.BackColor = ThemeBg;
            panel.AutoScroll = true;
            _panelSettingsGeneralHost = panel;

            // Top settings card sized cleanly so 940x620 needs zero scrollbars at 100% DPI (AutoScroll fallback for 150%+ DPI)
            CardPanel settingsCard = new CardPanel();
            settingsCard.Dock = DockStyle.Top;
            settingsCard.Width = Dpi(830);
            settingsCard.Height = Dpi(234);
            settingsCard.CardBackColor = ThemeSurface;
            settingsCard.BorderColor = ThemeBorder;
            settingsCard.CornerRadius = Dpi(12);
            settingsCard.Padding = new Padding(Dpi(14), Dpi(10), Dpi(14), Dpi(8));

            _panelSettingsScroll = new Panel();
            _panelSettingsScroll.Width = Dpi(798);
            _panelSettingsScroll.Height = Dpi(232);
            _panelSettingsScroll.Dock = DockStyle.Fill;
            _panelSettingsScroll.AutoScroll = true;
            _panelSettingsScroll.BackColor = Color.Transparent;

            _lblSettingsHeader = new Label();
            _lblSettingsHeader.UseMnemonic = false;
            _lblSettingsHeader.Text = L.T("settings.header", "Genel Ayarlar, Oyun Modu ve Bağlantı Koruması");
            _lblSettingsHeader.ForeColor = ThemeText;
            _lblSettingsHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblSettingsHeader.AutoSize = true;
            _lblSettingsHeader.Location = new Point(0, 0);
            _lblSettingsHeader.BackColor = Color.Transparent;

            // Column 1 (4 clean checkboxes)
            _chkAutoStart = CreateSettingsCheckBox(L.T("settings.chk.autostart", "Bilgisayar açılınca kayıtlı ayarlarımla otomatik çalış"), false);
            _chkAutoStart.Location = new Point(0, Dpi(22));

            _chkGameMode = CreateSettingsCheckBox(L.T("settings.chk.gamemode", "Roblox veya Discord açılınca otomatik başlat"), false);
            _chkGameMode.Location = new Point(0, Dpi(44));

            _chkGameModeAutoStop = CreateSettingsCheckBox(L.T("settings.chk.gamemode_stop", "Roblox ve Discord kapanınca otomatik durdur"), false);
            _chkGameModeAutoStop.Location = new Point(0, Dpi(66));
            _chkGameModeAutoStop.Enabled = false;

            _chkMiniOverlay = CreateSettingsCheckBox(L.T("settings.chk.overlay", "Oyun içi mini ping çubuğu (Ctrl+Shift+O)"), false);
            _chkMiniOverlay.Location = new Point(0, Dpi(88));

            int leftMaxRight = 0;
            CheckBox[] leftBoxes = new CheckBox[]
            {
                _chkAutoStart,
                _chkGameMode,
                _chkGameModeAutoStop,
                _chkMiniOverlay
            };
            for (int i = 0; i < leftBoxes.Length; i++)
            {
                if (leftBoxes[i].PreferredSize.Width > leftMaxRight)
                {
                    leftMaxRight = leftBoxes[i].PreferredSize.Width;
                }
            }
            int rightColX = leftMaxRight + Dpi(16);

            // Column 2 (4 clean checkboxes)
            _chkEnableWhitelist = CreateSettingsCheckBox(L.T("settings.chk.whitelist", "Banka, e-Devlet ve oyun korumalarına dokunma"), true);
            _chkEnableWhitelist.Location = new Point(rightColX, Dpi(22));

            _chkBlockQuic = CreateSettingsCheckBox(L.T("settings.chk.quic", "Tarayıcı QUIC düzeltmesi (Önerilen)"), true);
            _chkBlockQuic.Location = new Point(rightColX, Dpi(44));

            _chkAutoHeal = CreateSettingsCheckBox(L.T("settings.chk.autoheal", "İnternet kopunca bağlantıyı otomatik onar"), true);
            _chkAutoHeal.Location = new Point(rightColX, Dpi(66));

            _chkSoundFeedback = CreateSettingsCheckBox(L.T("settings.chk.sound", "Kısayol ve durum değişikliklerinde sesli uyarı"), false);
            _chkSoundFeedback.Location = new Point(rightColX, Dpi(88));

            _chkBlockNonEuRoblox = CreateSettingsCheckBox(L.T("region.lock_checkbox", "Uzak Roblox Sunucularını Engelle (Sadece Avrupa)"), false);
            _chkBlockNonEuRoblox.Location = new Point(0, Dpi(110));

            _lblIspPreset = new Label();
            _lblIspPreset.UseMnemonic = false;
            _lblIspPreset.Text = L.T("isp.label", "ISS Hızlı Ayar:");
            _lblIspPreset.ForeColor = ThemeMuted;
            _lblIspPreset.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            _lblIspPreset.AutoSize = true;
            _lblIspPreset.Location = new Point(0, Dpi(139));
            _lblIspPreset.BackColor = Color.Transparent;

            int ispCboX = Math.Max(Dpi(104), _lblIspPreset.PreferredWidth + Dpi(8));
            _cboIspPreset = CreateDarkComboBox(Dpi(210));
            _cboIspPreset.DropDownWidth = Dpi(250);
            _cboIspPreset.Location = new Point(ispCboX, Dpi(134));
            IspPreset[] ispPresets = IspPresets.GetAll();
            for (int i = 0; i < ispPresets.Length; i++)
            {
                _cboIspPreset.Items.Add(ispPresets[i]);
            }
            if (_cboIspPreset.Items.Count > 0)
            {
                _cboIspPreset.SelectedIndex = 0;
            }

            _btnApplyIspPreset = CreateActionButton(L.T("isp.apply", "Uygula"), ThemeBlue, 90, 26);
            _btnApplyIspPreset.Location = new Point(_cboIspPreset.Right + Dpi(8), Dpi(134));

            _lblAutoNote = new Label();
            _lblAutoNote.UseMnemonic = false;
            _lblAutoNote.Text = L.T("settings.auto_note", "IPv6 sızıntı koruması, Discord ses düzeltmesi ve sessiz oyun modu arka planda her zaman otomatik aktiftir.");
            _lblAutoNote.ForeColor = ThemeMuted;
            _lblAutoNote.Font = new Font("Segoe UI", 8.0F, FontStyle.Regular);
            _lblAutoNote.AutoSize = false;
            _lblAutoNote.Size = new Size(_panelSettingsScroll.Width, Dpi(18));
            _lblAutoNote.Location = new Point(0, Dpi(166));
            _lblAutoNote.AutoEllipsis = true;
            _lblAutoNote.BackColor = Color.Transparent;

            _panelSettingsToolsFlow = new FlowLayoutPanel();
            _panelSettingsToolsFlow.Location = new Point(0, Dpi(186));
            _panelSettingsToolsFlow.Size = new Size(_panelSettingsScroll.Width, Dpi(34));
            _panelSettingsToolsFlow.MaximumSize = new Size(Math.Max(Dpi(300), _panelSettingsScroll.Width), 0);
            _panelSettingsToolsFlow.AutoSize = true;
            _panelSettingsToolsFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _panelSettingsToolsFlow.WrapContents = true;
            _panelSettingsToolsFlow.BackColor = Color.Transparent;
            _panelSettingsScroll.Resize += delegate(object sender, EventArgs e)
            {
                LayoutSettingsCardControls();
            };

            _btnLatencyTweaks = CreateToolbarFlowButton(L.T("settings.btn.tweaks_checking", "⚡ Windows Ağ Hızlandırma: Kontrol Ediliyor"), ThemeBlueDark, 200, 26);
            _btnDefenderGuide = CreateToolbarFlowButton(L.T("settings.btn.defender_guide", "🛡️ Antivirüs İstisna Rehberi"), ThemeHover, 148, 26);
            _btnExportProfile = CreateToolbarFlowButton(L.T("settings.btn.backup_export", "💾 Ayarları Yedekle"), ThemeHover, 114, 26);
            _btnImportProfile = CreateToolbarFlowButton(L.T("settings.btn.backup_import", "📂 Yedekten Yükle"), ThemeHover, 114, 26);

            _panelSettingsToolsFlow.Controls.Add(_btnLatencyTweaks);
            _panelSettingsToolsFlow.Controls.Add(_btnDefenderGuide);
            _panelSettingsToolsFlow.Controls.Add(_btnExportProfile);
            _panelSettingsToolsFlow.Controls.Add(_btnImportProfile);

            _panelSettingsScroll.Controls.Add(_lblSettingsHeader);
            _panelSettingsScroll.Controls.Add(_chkAutoStart);
            _panelSettingsScroll.Controls.Add(_chkGameMode);
            _panelSettingsScroll.Controls.Add(_chkGameModeAutoStop);
            _panelSettingsScroll.Controls.Add(_chkMiniOverlay);
            _panelSettingsScroll.Controls.Add(_chkEnableWhitelist);
            _panelSettingsScroll.Controls.Add(_chkBlockQuic);
            _panelSettingsScroll.Controls.Add(_chkAutoHeal);
            _panelSettingsScroll.Controls.Add(_chkSoundFeedback);
            _panelSettingsScroll.Controls.Add(_chkBlockNonEuRoblox);
            _panelSettingsScroll.Controls.Add(_lblIspPreset);
            _panelSettingsScroll.Controls.Add(_cboIspPreset);
            _panelSettingsScroll.Controls.Add(_btnApplyIspPreset);
            _panelSettingsScroll.Controls.Add(_lblAutoNote);
            _panelSettingsScroll.Controls.Add(_panelSettingsToolsFlow);

            settingsCard.Controls.Add(_panelSettingsScroll);

            Panel spacer = new Panel();
            spacer.Dock = DockStyle.Top;
            spacer.Height = Dpi(12);
            spacer.BackColor = ThemeBg;

            // Domain List Editor Section wrapped in rounded CardPanel
            CardPanel editorSection = new CardPanel();
            editorSection.Width = Dpi(860);
            editorSection.Dock = DockStyle.Top;
            editorSection.Height = Dpi(270);
            editorSection.CardBackColor = ThemeSurface;
            editorSection.BorderColor = ThemeBorder;
            editorSection.CornerRadius = Dpi(12);
            editorSection.Padding = new Padding(Dpi(14), Dpi(12), Dpi(14), Dpi(12));

            _panelEditorToolbar = new Panel();
            _panelEditorToolbar.Dock = DockStyle.Top;
            _panelEditorToolbar.Width = Dpi(830);
            _panelEditorToolbar.Height = Dpi(68);
            _panelEditorToolbar.BackColor = Color.Transparent;

            _btnEditBlacklist = CreateActionButton(L.T("domains.btn.blacklist", "Açılacak Siteler"), ThemeBlue, 122, 28);
            _btnEditBlacklist.Location = new Point(0, Dpi(1));

            _btnEditWhitelist = CreateActionButton(L.T("domains.btn.whitelist", "Dokunulmayacak Siteler"), ThemeHover, 164, 28);
            _btnEditWhitelist.Location = new Point(_btnEditBlacklist.Right + Dpi(6), Dpi(1));

            _btnSaveList = CreateActionButton(L.T("domains.btn.save", "Listeyi Kaydet"), ThemeEmerald, 120, 30);
            _btnReloadList = CreateActionButton(L.T("domains.btn.reload", "Yenile"), ThemeHover, 80, 30);

            _lblDomainCount = new Label();
            _lblDomainCount.UseMnemonic = false;
            _lblDomainCount.Text = RelativeBlacklistDisplay;
            _lblDomainCount.ForeColor = ThemeMuted;
            _lblDomainCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _lblDomainCount.AutoSize = false;
            _lblDomainCount.TextAlign = ContentAlignment.MiddleLeft;
            _lblDomainCount.AutoEllipsis = true;
            _lblDomainCount.BackColor = Color.Transparent;

            _lblPresets = new Label();
            _lblPresets.UseMnemonic = false;
            _lblPresets.Text = L.T("domains.presets_label", "Hazır Listeler:");
            _lblPresets.ForeColor = ThemeMuted;
            _lblPresets.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _lblPresets.AutoSize = true;
            _lblPresets.Location = new Point(0, Dpi(40));
            _lblPresets.BackColor = Color.Transparent;

            _btnPresetRobloxDiscord = CreateActionButton(L.T("domains.preset.both", "Roblox+Discord"), ThemeHover, 102, 28);
            _btnPresetRobloxOnly = CreateActionButton(L.T("domains.preset.roblox", "Sadece Roblox"), ThemeHover, 96, 28);
            _btnPresetDiscordOnly = CreateActionButton(L.T("domains.preset.discord", "Sadece Discord"), ThemeHover, 98, 28);
            _btnPresetTurkiyeGenel = CreateActionButton(L.T("domains.preset.tr_general", "Türkiye Genel"), ThemeHover, 94, 28);

            _lblPresetHint = new Label();
            _lblPresetHint.UseMnemonic = false;
            _lblPresetHint.Text = L.T("domains.preset_hint", "Uygulamak için 'Listeyi Kaydet'e basın.");
            _lblPresetHint.ForeColor = ThemeMuted;
            _lblPresetHint.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular);
            _lblPresetHint.AutoSize = false;
            _lblPresetHint.AutoEllipsis = true;
            _lblPresetHint.BackColor = Color.Transparent;

            _lblWhitelistInfo = new Label();
            _lblWhitelistInfo.UseMnemonic = false;
            _lblWhitelistInfo.Text = L.T("domains.whitelist_info", "Banka, e-Devlet ve oyun koruma siteleri bu listededir; bu sitelere hiçbir müdahale yapılmaz.");
            _lblWhitelistInfo.ForeColor = ThemeMuted;
            _lblWhitelistInfo.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
            _lblWhitelistInfo.Location = new Point(0, Dpi(40));
            _lblWhitelistInfo.AutoSize = false;
            _lblWhitelistInfo.AutoEllipsis = true;
            _lblWhitelistInfo.Visible = false;
            _lblWhitelistInfo.BackColor = Color.Transparent;

            _panelEditorToolbar.Controls.Add(_btnEditBlacklist);
            _panelEditorToolbar.Controls.Add(_btnEditWhitelist);
            _panelEditorToolbar.Controls.Add(_lblDomainCount);
            _panelEditorToolbar.Controls.Add(_btnReloadList);
            _panelEditorToolbar.Controls.Add(_btnSaveList);
            _panelEditorToolbar.Controls.Add(_lblPresets);
            _panelEditorToolbar.Controls.Add(_btnPresetRobloxDiscord);
            _panelEditorToolbar.Controls.Add(_btnPresetRobloxOnly);
            _panelEditorToolbar.Controls.Add(_btnPresetDiscordOnly);
            _panelEditorToolbar.Controls.Add(_btnPresetTurkiyeGenel);
            _panelEditorToolbar.Controls.Add(_lblPresetHint);
            _panelEditorToolbar.Controls.Add(_lblWhitelistInfo);
            _panelEditorToolbar.Resize += delegate(object sender, EventArgs e)
            {
                LayoutEditorToolbars();
            };

            _panelQuickAddBar = new Panel();
            _panelQuickAddBar.Dock = DockStyle.Top;
            _panelQuickAddBar.Width = Dpi(830);
            _panelQuickAddBar.Height = Dpi(34);
            _panelQuickAddBar.BackColor = Color.Transparent;

            _txtQuickAddDomain = new TextBox();
            _txtQuickAddDomain.Location = new Point(0, Dpi(4));
            _txtQuickAddDomain.Width = Dpi(196);
            _txtQuickAddDomain.BorderStyle = BorderStyle.FixedSingle;
            _txtQuickAddDomain.BackColor = ThemeInputBg;
            _txtQuickAddDomain.ForeColor = ThemeText;
            _txtQuickAddDomain.Font = new Font("Consolas", 9.0F, FontStyle.Regular);

            _btnQuickAddDomain = CreateActionButton(L.T("domains.btn.quick_add", "+ Site Ekle"), ThemeBlue, 92, 26);
            _btnQuickAddDomain.Location = new Point(_txtQuickAddDomain.Right + Dpi(6), Dpi(3));

            _lblSearchMatch = new Label();
            _lblSearchMatch.UseMnemonic = false;
            _lblSearchMatch.Text = L.F("domains.search_matches_fmt", 0);
            _lblSearchMatch.ForeColor = ThemeMuted;
            _lblSearchMatch.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
            _lblSearchMatch.AutoSize = false;
            _lblSearchMatch.Size = new Size(Dpi(68), Dpi(22));
            _lblSearchMatch.TextAlign = ContentAlignment.MiddleRight;
            _lblSearchMatch.BackColor = Color.Transparent;

            _txtSearchDomain = new TextBox();
            _txtSearchDomain.Width = Dpi(148);
            _txtSearchDomain.BorderStyle = BorderStyle.FixedSingle;
            _txtSearchDomain.BackColor = ThemeInputBg;
            _txtSearchDomain.ForeColor = ThemeText;
            _txtSearchDomain.Font = new Font("Consolas", 9.0F, FontStyle.Regular);

            _lblSearchDomain = new Label();
            _lblSearchDomain.UseMnemonic = false;
            _lblSearchDomain.Text = L.T("domains.search_label", "Ara:");
            _lblSearchDomain.ForeColor = ThemeMuted;
            _lblSearchDomain.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _lblSearchDomain.AutoSize = true;
            _lblSearchDomain.BackColor = Color.Transparent;

            _panelQuickAddBar.Controls.Add(_txtQuickAddDomain);
            _panelQuickAddBar.Controls.Add(_btnQuickAddDomain);
            _panelQuickAddBar.Controls.Add(_lblSearchDomain);
            _panelQuickAddBar.Controls.Add(_txtSearchDomain);
            _panelQuickAddBar.Controls.Add(_lblSearchMatch);
            _panelQuickAddBar.Resize += delegate(object sender, EventArgs e)
            {
                LayoutEditorToolbars();
            };

            CardPanel editorFrame = new CardPanel();
            editorFrame.Dock = DockStyle.Fill;
            editorFrame.CardBackColor = ThemeInputBg;
            editorFrame.BorderColor = ThemeBorder;
            editorFrame.CornerRadius = Dpi(8);
            editorFrame.Padding = new Padding(Dpi(10));

            _txtDomainList = new TextBox();
            _txtDomainList.Dock = DockStyle.Fill;
            _txtDomainList.Multiline = true;
            _txtDomainList.AcceptsReturn = true;
            _txtDomainList.WordWrap = false;
            _txtDomainList.HideSelection = false;
            _txtDomainList.ScrollBars = ScrollBars.Vertical;
            _txtDomainList.BorderStyle = BorderStyle.None;
            _txtDomainList.BackColor = ThemeInputBg;
            _txtDomainList.ForeColor = ThemeText;
            _txtDomainList.Font = new Font("Consolas", 9.5F, FontStyle.Regular);

            editorFrame.Controls.Add(_txtDomainList);

            _panelCountryPackBar = new Panel();
            _panelCountryPackBar.Dock = DockStyle.Top;
            _panelCountryPackBar.Width = Dpi(830);
            _panelCountryPackBar.Height = Dpi(32);
            _panelCountryPackBar.BackColor = Color.Transparent;

            _lblCountryPack = new Label();
            _lblCountryPack.UseMnemonic = false;
            _lblCountryPack.Text = L.T("country.label", "Ülke Paketi:");
            _lblCountryPack.ForeColor = ThemeMuted;
            _lblCountryPack.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _lblCountryPack.AutoSize = true;
            _lblCountryPack.Location = new Point(0, Dpi(7));
            _lblCountryPack.BackColor = Color.Transparent;

            _cboCountryPack = CreateDarkComboBox(Dpi(280));
            _cboCountryPack.DropDownWidth = Dpi(340);
            _cboCountryPack.Location = new Point(Dpi(86), Dpi(3));

            _btnLoadCountryPack = CreateActionButton(L.T("country.load_btn", "Paketi Yükle"), ThemeBlue, 96, 25);
            _btnOpenCountriesFolder = CreateActionButton(L.T("country.folder_btn", "Klasörü Aç"), ThemeHover, 90, 25);

            _panelCountryPackBar.Controls.Add(_lblCountryPack);
            _panelCountryPackBar.Controls.Add(_cboCountryPack);
            _panelCountryPackBar.Controls.Add(_btnLoadCountryPack);
            _panelCountryPackBar.Controls.Add(_btnOpenCountriesFolder);
            _panelCountryPackBar.Resize += delegate(object sender, EventArgs e)
            {
                LayoutEditorToolbars();
            };
            RefreshCountryPacksDropdown();

            editorSection.Controls.Add(editorFrame);
            editorSection.Controls.Add(_panelQuickAddBar);
            editorSection.Controls.Add(_panelCountryPackBar);
            editorSection.Controls.Add(_panelEditorToolbar);

            LayoutSettingsCardControls();
            LayoutEditorToolbars();

            panel.Controls.Add(editorSection);
            panel.Controls.Add(spacer);
            panel.Controls.Add(settingsCard);

            bool adjustingEditorHeight = false;
            panel.SizeChanged += delegate(object sender, EventArgs e)
            {
                if (adjustingEditorHeight || panel.ClientSize.Height <= 0)
                {
                    return;
                }

                int targetEditorH = Math.Max(Dpi(215), panel.ClientSize.Height - settingsCard.Height - spacer.Height);
                if (editorSection.Height != targetEditorH)
                {
                    adjustingEditorHeight = true;
                    try
                    {
                        editorSection.Height = targetEditorH;
                    }
                    finally
                    {
                        adjustingEditorHeight = false;
                    }
                }
            };

            _panelSettingsCustomHost = BuildCustomProfilePanel();
            _panelSettingsCustomHost.Dock = DockStyle.Fill;
            _panelSettingsCustomHost.Visible = false;

            outerPanel.Controls.Add(_panelSettingsCustomHost);
            outerPanel.Controls.Add(_panelSettingsGeneralHost);
            outerPanel.Controls.Add(_panelSettingsSubTabs);
            SwitchSettingsSubTab(0);

            return outerPanel;
        }

        private Panel BuildCustomProfilePanel()
        {
            Panel host = new Panel();
            host.BackColor = ThemeBg;
            host.AutoScroll = true;

            // Top template & activate card
            CardPanel topCard = new CardPanel();
            topCard.Dock = DockStyle.Top;
            topCard.Height = Dpi(86);
            topCard.CardBackColor = ThemeSurface;
            topCard.BorderColor = ThemeBorder;
            topCard.CornerRadius = Dpi(12);
            topCard.Padding = new Padding(Dpi(14), Dpi(10), Dpi(14), Dpi(10));

            _lblCustomHeader = new Label();
            _lblCustomHeader.UseMnemonic = false;
            _lblCustomHeader.Text = L.T("custom.header", "Özel Profil — Bypass & Maskeleme Teknikleri");
            _lblCustomHeader.ForeColor = ThemeText;
            _lblCustomHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblCustomHeader.AutoSize = true;
            _lblCustomHeader.Location = new Point(Dpi(14), Dpi(10));
            _lblCustomHeader.BackColor = Color.Transparent;

            _lblCustomSub = new Label();
            _lblCustomSub.UseMnemonic = false;
            _lblCustomSub.Text = L.T("custom.sub", "Ana ekranda Profil olarak 'Özel Ayar' seçildiğinde aşağıdaki işaretli teknikler birlikte çalışır.");
            _lblCustomSub.ForeColor = ThemeMuted;
            _lblCustomSub.Font = new Font("Segoe UI", 8.0F, FontStyle.Regular);
            _lblCustomSub.AutoSize = false;
            _lblCustomSub.Size = new Size(Dpi(640), Dpi(16));
            _lblCustomSub.AutoEllipsis = true;
            _lblCustomSub.Location = new Point(Dpi(14), Dpi(30));
            _lblCustomSub.BackColor = Color.Transparent;

            _lblCustomCopy = new Label();
            _lblCustomCopy.UseMnemonic = false;
            _lblCustomCopy.Text = L.T("custom.copy_label", "Şablon Kopyala:");
            _lblCustomCopy.ForeColor = ThemeMuted;
            _lblCustomCopy.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            _lblCustomCopy.AutoSize = true;
            _lblCustomCopy.Location = new Point(Dpi(14), Dpi(54));
            _lblCustomCopy.BackColor = Color.Transparent;

            int btnY = Dpi(49);
            _btnCopyPure = CreateActionButton(L.T("custom.copy.pure", "Hafif & Hızlı"), ThemeHover, 94, 26);
            _btnCopyBalanced = CreateActionButton(L.T("custom.copy.balanced", "Akıllı Dengeli"), ThemeHover, 98, 26);
            _btnCopyClassic = CreateActionButton(L.T("custom.copy.classic", "Klasik"), ThemeHover, 66, 26);
            _btnCopyBadSeq = CreateActionButton(L.T("custom.copy.badseq", "Tam Güç"), ThemeHover, 78, 26);
            _btnActivateCustom = CreateActionButton(L.T("custom.activate_btn", "✓ Özel Profili Seç"), ThemeEmerald, 134, 26);

            _btnCopyPure.Click += delegate(object s, EventArgs e) { CopyPresetToCustomOptions(DpiMode.PureFragmentation); };
            _btnCopyBalanced.Click += delegate(object s, EventArgs e) { CopyPresetToCustomOptions(DpiMode.ZeroStutterAutoTtl); };
            _btnCopyClassic.Click += delegate(object s, EventArgs e) { CopyPresetToCustomOptions(DpiMode.ClassicFixedTtl5); };
            _btnCopyBadSeq.Click += delegate(object s, EventArgs e) { CopyPresetToCustomOptions(DpiMode.SuperonlineBadSeq); };
            _btnActivateCustom.Click += delegate(object s, EventArgs e) { ActivateCustomProfileFromBuilder(); };

            topCard.Controls.Add(_lblCustomHeader);
            topCard.Controls.Add(_lblCustomSub);
            topCard.Controls.Add(_lblCustomCopy);
            topCard.Controls.Add(_btnCopyPure);
            topCard.Controls.Add(_btnCopyBalanced);
            topCard.Controls.Add(_btnCopyClassic);
            topCard.Controls.Add(_btnCopyBadSeq);
            topCard.Controls.Add(_btnActivateCustom);

            topCard.Resize += delegate(object s, EventArgs e)
            {
                int w = Math.Max(Dpi(420), topCard.ClientSize.Width);
                _lblCustomSub.Width = Math.Max(Dpi(240), w - Dpi(28));
                int x = _lblCustomCopy.Right + Dpi(8);
                _btnCopyPure.Location = new Point(x, btnY);
                _btnCopyBalanced.Location = new Point(_btnCopyPure.Right + Dpi(6), btnY);
                _btnCopyClassic.Location = new Point(_btnCopyBalanced.Right + Dpi(6), btnY);
                _btnCopyBadSeq.Location = new Point(_btnCopyClassic.Right + Dpi(6), btnY);
                int actX = Math.Max(_btnCopyBadSeq.Right + Dpi(8), w - _btnActivateCustom.Width - Dpi(14));
                _btnActivateCustom.Location = new Point(actX, btnY);
            };

            Panel topSpacer = new Panel();
            topSpacer.Dock = DockStyle.Top;
            topSpacer.Height = Dpi(10);
            topSpacer.BackColor = ThemeBg;

            // 2x2 Grid of Bypass Technique Cards
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Top;
            grid.ColumnCount = 2;
            grid.RowCount = 2;
            grid.BackColor = ThemeBg;
            grid.Height = Dpi(372);
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, Dpi(200)));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, Dpi(166)));

            // Group 1: TLS / SNI Fragmentation
            _chkCustTlsFrag = CreateSettingsCheckBox(L.T("custom.chk.tls_frag", "TLS ClientHello Parçalama (2'li Bölme)"), true);
            _chkCustTls3Way = CreateSettingsCheckBox(L.T("custom.chk.tls_3way", "3'lü Agresif TLS Parçalama"), false);
            _chkCustReverseOrder = CreateSettingsCheckBox(L.T("custom.chk.reverse", "Ters Sıralı Gönderim (Out-of-Order)"), true);
            _chkCustMidSni = CreateSettingsCheckBox(L.T("custom.chk.mid_sni", "Mid-SNI Ortadan Bölme"), true);
            _chkCustRandomSni = CreateSettingsCheckBox(L.T("custom.chk.rand_sni", "Rastgele SNI Kaydırma (±2 Bayt)"), true);
            CardPanel grpTls = CreateCustomGroupCard(
                L.T("custom.grp.tls", "TLS / SNI Parçalama"),
                out _lblCustGrpTls,
                new CheckBox[] { _chkCustTlsFrag, _chkCustTls3Way, _chkCustReverseOrder, _chkCustMidSni, _chkCustRandomSni });
            grpTls.Margin = new Padding(0, 0, Dpi(6), Dpi(8));

            // Group 2: Fake Packet (Desync)
            _chkCustFakeAutoTtl = CreateSettingsCheckBox(L.T("custom.chk.fake_autottl", "Auto-TTL Sahte Paket (Akıllı Mesafe)"), true);
            _chkCustFakeFixedTtl5 = CreateSettingsCheckBox(L.T("custom.chk.fake_ttl5", "Sabit TTL=5 Sahte Paket"), false);
            _chkCustFakeBadSeq = CreateSettingsCheckBox(L.T("custom.chk.fake_badseq", "BadSeq Sahte Paket (Seq - 10000)"), false);
            _chkCustFakeWrongChksum = CreateSettingsCheckBox(L.T("custom.chk.fake_chksum", "Bozuk Checksum (Wrong Chksum)"), false);
            _chkCustFakeDynamicTls = CreateSettingsCheckBox(L.T("custom.chk.fake_dynamic", "Dinamik Gerçekçi Sahte TLS Havuzu"), true);
            _chkCustFakeBurst2x = CreateSettingsCheckBox(L.T("custom.chk.fake_burst2x", "2x Çift Sahte Paket Gönderimi (Burst)"), false);
            CardPanel grpFake = CreateCustomGroupCard(
                L.T("custom.grp.fake", "Sahte Paket (Fake / Desync)"),
                out _lblCustGrpFake,
                new CheckBox[] { _chkCustFakeAutoTtl, _chkCustFakeFixedTtl5, _chkCustFakeBadSeq, _chkCustFakeWrongChksum, _chkCustFakeDynamicTls, _chkCustFakeBurst2x });
            grpFake.Margin = new Padding(Dpi(6), 0, 0, Dpi(8));

            // Group 3: HTTP & Passive DPI
            _chkCustHttpHostTamper = CreateSettingsCheckBox(L.T("custom.chk.http_host", "HTTP Host Başlığı Dönüşümü (hOsT:)"), false);
            _chkCustHttpFrag = CreateSettingsCheckBox(L.T("custom.chk.http_frag", "HTTP (Port 80) İstek Parçalama"), true);
            _chkCustBlockPassiveDpi = CreateSettingsCheckBox(L.T("custom.chk.passive_dpi", "Pasif DPI Engelleme (Sahte 302 Düşür)"), true);
            CardPanel grpHttp = CreateCustomGroupCard(
                L.T("custom.grp.http", "HTTP & Pasif DPI Koruması"),
                out _lblCustGrpHttp,
                new CheckBox[] { _chkCustHttpHostTamper, _chkCustHttpFrag, _chkCustBlockPassiveDpi });
            grpHttp.Margin = new Padding(0, 0, Dpi(6), 0);

            // Group 4: UDP & Protocol Layer
            _chkCustBlockQuic = CreateSettingsCheckBox(L.T("custom.chk.quic", "QUIC (UDP 443) Engelleme → TCP"), true);
            _chkCustDiscordRtc = CreateSettingsCheckBox(L.T("custom.chk.discord_rtc", "Discord Ses (RTC) UDP Desync"), true);
            _chkCustDiscordMulti = CreateSettingsCheckBox(L.T("custom.chk.discord_multi", "Discord 2x Kısa-TTL Çoklu Desync"), true);
            _chkCustBlockIpv6 = CreateSettingsCheckBox(L.T("custom.chk.ipv6_dns", "IPv6 DNS Sızıntı Koruması"), true);
            CardPanel grpProto = CreateCustomGroupCard(
                L.T("custom.grp.proto", "UDP & Protokol Katmanı"),
                out _lblCustGrpProto,
                new CheckBox[] { _chkCustBlockQuic, _chkCustDiscordRtc, _chkCustDiscordMulti, _chkCustBlockIpv6 });
            grpProto.Margin = new Padding(Dpi(6), 0, 0, 0);

            grid.Controls.Add(grpTls, 0, 0);
            grid.Controls.Add(grpFake, 1, 0);
            grid.Controls.Add(grpHttp, 0, 1);
            grid.Controls.Add(grpProto, 1, 1);

            CheckBox[] allCustomChecks = GetAllCustomBypassCheckBoxes();
            for (int i = 0; i < allCustomChecks.Length; i++)
            {
                if (allCustomChecks[i] != null)
                {
                    allCustomChecks[i].CheckedChanged += OnCustomBypassOptionChanged;
                }
            }

            host.Controls.Add(grid);
            host.Controls.Add(topSpacer);
            host.Controls.Add(topCard);
            return host;
        }

        private CardPanel CreateCustomGroupCard(string title, out Label headerLabel, CheckBox[] checkboxes)
        {
            CardPanel card = new CardPanel();
            card.Dock = DockStyle.Fill;
            card.CardBackColor = ThemeSurface;
            card.BorderColor = ThemeBorder;
            card.CornerRadius = Dpi(12);
            card.Padding = new Padding(Dpi(12), Dpi(10), Dpi(12), Dpi(10));

            headerLabel = new Label();
            headerLabel.UseMnemonic = false;
            headerLabel.Text = title;
            headerLabel.ForeColor = ThemeEmeraldBright;
            headerLabel.Font = new Font("Segoe UI", 9.0F, FontStyle.Bold);
            headerLabel.AutoSize = true;
            headerLabel.Location = new Point(Dpi(12), Dpi(10));
            headerLabel.BackColor = Color.Transparent;
            card.Controls.Add(headerLabel);

            int y = Dpi(34);
            for (int i = 0; i < checkboxes.Length; i++)
            {
                CheckBox chk = checkboxes[i];
                if (chk != null)
                {
                    chk.Location = new Point(Dpi(12), y);
                    card.Controls.Add(chk);
                    y += Dpi(25);
                }
            }

            return card;
        }

        private CheckBox[] GetAllCustomBypassCheckBoxes()
        {
            return new CheckBox[]
            {
                _chkCustTlsFrag,
                _chkCustTls3Way,
                _chkCustReverseOrder,
                _chkCustMidSni,
                _chkCustRandomSni,
                _chkCustFakeAutoTtl,
                _chkCustFakeFixedTtl5,
                _chkCustFakeBadSeq,
                _chkCustFakeWrongChksum,
                _chkCustFakeDynamicTls,
                _chkCustFakeBurst2x,
                _chkCustHttpHostTamper,
                _chkCustHttpFrag,
                _chkCustBlockPassiveDpi,
                _chkCustBlockQuic,
                _chkCustDiscordRtc,
                _chkCustDiscordMulti,
                _chkCustBlockIpv6
            };
        }

        private void SwitchSettingsSubTab(int index)
        {
            _settingsSubTabIndex = (index == 1) ? 1 : 0;
            if (_panelSettingsGeneralHost != null)
            {
                _panelSettingsGeneralHost.Visible = (_settingsSubTabIndex == 0);
            }
            if (_panelSettingsCustomHost != null)
            {
                _panelSettingsCustomHost.Visible = (_settingsSubTabIndex == 1);
            }
            if (_btnSubTabGeneral != null)
            {
                _btnSubTabGeneral.BackColor = (_settingsSubTabIndex == 0) ? ThemeBlue : ThemeHover;
                _btnSubTabGeneral.ForeColor = (_settingsSubTabIndex == 0) ? Color.White : ThemeText;
            }
            if (_btnSubTabCustom != null)
            {
                _btnSubTabCustom.BackColor = (_settingsSubTabIndex == 1) ? ThemeBlue : ThemeHover;
                _btnSubTabCustom.ForeColor = (_settingsSubTabIndex == 1) ? Color.White : ThemeText;
            }
        }

        private void SyncCustomCheckboxesFromOptions()
        {
            if (_customBypassOptions == null || _chkCustTlsFrag == null)
            {
                return;
            }

            bool prevInit = _isInitializing;
            _isInitializing = true;
            try
            {
                _chkCustTlsFrag.Checked = _customBypassOptions.TlsFragmentation;
                _chkCustTls3Way.Checked = _customBypassOptions.TlsThreeWaySplit;
                _chkCustReverseOrder.Checked = _customBypassOptions.ReverseOrderSplit;
                _chkCustMidSni.Checked = _customBypassOptions.MidSniSplit;
                _chkCustRandomSni.Checked = _customBypassOptions.RandomizeSniSplit;
                _chkCustFakeAutoTtl.Checked = _customBypassOptions.FakeAutoTtl;
                _chkCustFakeFixedTtl5.Checked = _customBypassOptions.FakeFixedTtl5;
                _chkCustFakeBadSeq.Checked = _customBypassOptions.FakeBadSeq;
                _chkCustFakeWrongChksum.Checked = _customBypassOptions.FakeWrongChecksum;
                _chkCustFakeDynamicTls.Checked = _customBypassOptions.FakeDynamicTls;
                _chkCustFakeBurst2x.Checked = _customBypassOptions.FakeBurst2x;
                _chkCustHttpHostTamper.Checked = _customBypassOptions.HttpHostTamper;
                _chkCustHttpFrag.Checked = _customBypassOptions.HttpFragmentation;
                _chkCustBlockPassiveDpi.Checked = _customBypassOptions.BlockPassiveDpi;
                _chkCustBlockQuic.Checked = _customBypassOptions.BlockQuic;
                _chkCustDiscordRtc.Checked = _customBypassOptions.DiscordRtcDesync;
                _chkCustDiscordMulti.Checked = _customBypassOptions.DiscordMultiDesync;
                _chkCustBlockIpv6.Checked = _customBypassOptions.BlockIpv6Dns;
            }
            finally
            {
                _isInitializing = prevInit;
            }
        }

        private void SyncOptionsFromCustomCheckboxes()
        {
            if (_customBypassOptions == null || _chkCustTlsFrag == null)
            {
                return;
            }

            _customBypassOptions.TlsFragmentation = _chkCustTlsFrag.Checked;
            _customBypassOptions.TlsThreeWaySplit = _chkCustTls3Way.Checked;
            _customBypassOptions.ReverseOrderSplit = _chkCustReverseOrder.Checked;
            _customBypassOptions.MidSniSplit = _chkCustMidSni.Checked;
            _customBypassOptions.RandomizeSniSplit = _chkCustRandomSni.Checked;
            _customBypassOptions.FakeAutoTtl = _chkCustFakeAutoTtl.Checked;
            _customBypassOptions.FakeFixedTtl5 = _chkCustFakeFixedTtl5.Checked;
            _customBypassOptions.FakeBadSeq = _chkCustFakeBadSeq.Checked;
            _customBypassOptions.FakeWrongChecksum = _chkCustFakeWrongChksum.Checked;
            _customBypassOptions.FakeDynamicTls = _chkCustFakeDynamicTls.Checked;
            _customBypassOptions.FakeBurst2x = _chkCustFakeBurst2x.Checked;
            _customBypassOptions.HttpHostTamper = _chkCustHttpHostTamper.Checked;
            _customBypassOptions.HttpFragmentation = _chkCustHttpFrag.Checked;
            _customBypassOptions.BlockPassiveDpi = _chkCustBlockPassiveDpi.Checked;
            _customBypassOptions.BlockQuic = _chkCustBlockQuic.Checked;
            _customBypassOptions.DiscordRtcDesync = _chkCustDiscordRtc.Checked;
            _customBypassOptions.DiscordMultiDesync = _chkCustDiscordMulti.Checked;
            _customBypassOptions.BlockIpv6Dns = _chkCustBlockIpv6.Checked;
        }

        private void CopyPresetToCustomOptions(DpiMode presetMode)
        {
            _customBypassOptions = CustomBypassOptions.FromPreset(presetMode);
            SyncCustomCheckboxesFromOptions();
            SavePreferences();
            QueueLog(L.F("custom.copied_log_fmt", L.ProfileShortName(presetMode)));

            if (_engine.IsRunning && GetSelectedMode() == DpiMode.Custom)
            {
                TryExportWarmDohCache();
                _engine.Stop();
                StartEngineInternal(false);
            }
        }

        private void ActivateCustomProfileFromBuilder()
        {
            int idx = FindProfileComboIndex(DpiMode.Custom);
            if (idx >= 0 && _cboProfile != null)
            {
                _cboProfile.SelectedIndex = idx;
                QueueLog(L.T("custom.activated_log", "[ÖZEL PROFİL] Ana profil 'Özel Ayar (Gelişmiş)' olarak seçildi."));
            }
        }

        private void OnCustomBypassOptionChanged(object sender, EventArgs e)
        {
            if (_isInitializing || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            SyncOptionsFromCustomCheckboxes();
            SavePreferences();
            if (_engine.IsRunning && GetSelectedMode() == DpiMode.Custom)
            {
                QueueLog("[BİLGİ] Özel Profil bypass tekniği değiştirildi; motor yeniden başlatılıyor...");
                TryExportWarmDohCache();
                _engine.Stop();
                StartEngineInternal(false);
            }
        }

        private void PopulateScopeDropdown(string preserveId)
        {
            if (_cboScope == null)
            {
                return;
            }

            string targetId = preserveId;
            if (string.IsNullOrEmpty(targetId))
            {
                ScopeOption cur = _cboScope.SelectedItem as ScopeOption;
                targetId = cur != null ? cur.Id : "all_traffic";
            }

            bool prevInit = _isInitializing;
            _isInitializing = true;
            try
            {
                _cboScope.BeginUpdate();
                _cboScope.Items.Clear();
                _cboScope.Items.Add(new ScopeOption("all_traffic", "scope.all_traffic", "Tüm Trafik (Her Bağlantı)", null));
                _cboScope.Items.Add(new ScopeOption("roblox_only", "scope.roblox_only", "Sadece Roblox", null));
                _cboScope.Items.Add(new ScopeOption("discord_only", "scope.discord_only", "Sadece Discord", null));
                _cboScope.Items.Add(new ScopeOption("roblox_discord", "scope.roblox_discord", "Roblox + Discord", null));

                List<CountryPack> packs = CountryPacks.DiscoverAll(AppDomain.CurrentDomain.BaseDirectory);
                for (int i = 0; i < packs.Count; i++)
                {
                    _cboScope.Items.Add(new ScopeOption("country:" + packs[i].Id, null, packs[i].NameTr, packs[i]));
                }

                _cboScope.Items.Add(new ScopeOption("custom_list", "scope.custom_list", "Özel Liste (Ayarlar)", null));

                int selectIdx = 0;
                for (int i = 0; i < _cboScope.Items.Count; i++)
                {
                    ScopeOption opt = _cboScope.Items[i] as ScopeOption;
                    if (opt != null && string.Equals(opt.Id, targetId, StringComparison.OrdinalIgnoreCase))
                    {
                        selectIdx = i;
                        break;
                    }
                }
                if (_cboScope.Items.Count > 0)
                {
                    _cboScope.SelectedIndex = selectIdx;
                }
            }
            finally
            {
                _cboScope.EndUpdate();
                _isInitializing = prevInit;
            }
        }

        private ScopeOption GetSelectedScopeOption()
        {
            if (_cboScope != null)
            {
                ScopeOption opt = _cboScope.SelectedItem as ScopeOption;
                if (opt != null)
                {
                    return opt;
                }
            }
            return new ScopeOption("all_traffic", "scope.all_traffic", "Tüm Trafik (Her Bağlantı)", null);
        }

        private string GetSelectedScopeId()
        {
            return GetSelectedScopeOption().Id;
        }

        private void SelectScopeById(string scopeId)
        {
            if (_cboScope == null || string.IsNullOrEmpty(scopeId))
            {
                return;
            }

            for (int i = 0; i < _cboScope.Items.Count; i++)
            {
                ScopeOption opt = _cboScope.Items[i] as ScopeOption;
                if (opt != null && string.Equals(opt.Id, scopeId, StringComparison.OrdinalIgnoreCase))
                {
                    _cboScope.SelectedIndex = i;
                    return;
                }
            }
        }

        private static CheckBox CreateSettingsCheckBox(string text, bool defaultChecked)
        {
            DarkCheckBox chk = new DarkCheckBox();
            chk.UseMnemonic = false;
            chk.Text = text;
            chk.ForeColor = ThemeText;
            chk.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            chk.AutoSize = true;
            chk.Checked = defaultChecked;
            chk.BackColor = Color.Transparent;
            chk.Cursor = Cursors.Hand;
            return chk;
        }

        private ComboBox CreateDarkComboBox(int width)
        {
            DarkComboBox cbo = new DarkComboBox();
            cbo.Width = width;
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.DrawMode = DrawMode.OwnerDrawFixed;
            cbo.FlatStyle = FlatStyle.Flat;
            cbo.BackColor = ThemeInputBg;
            cbo.ForeColor = ThemeText;
            cbo.Font = new Font("Segoe UI", 9.0F, FontStyle.Regular);
            cbo.ItemHeight = Dpi(24);
            cbo.Cursor = Cursors.Hand;

            cbo.DrawItem += delegate(object sender, DrawItemEventArgs e)
            {
                ComboBox box = sender as ComboBox;
                if (box == null || e.Index < 0)
                {
                    return;
                }

                bool isEdit = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
                bool selected = !isEdit && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                Color bg = selected ? ThemeNavActiveBg : ThemeInputBg;
                Color fg = box.Enabled ? ThemeText : ThemeMuted;

                using (SolidBrush bgBrush = new SolidBrush(bg))
                {
                    e.Graphics.FillRectangle(bgBrush, e.Bounds);
                }

                ProfileOption profOpt = box.Items[e.Index] as ProfileOption;
                string itemText = (isEdit && profOpt != null)
                    ? profOpt.ShortName
                    : box.GetItemText(box.Items[e.Index]);
                TextRenderer.DrawText(
                    e.Graphics,
                    itemText,
                    box.Font,
                    new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height),
                    fg,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };

            return cbo;
        }

        private void LayoutBenchmarkToolbar()
        {
            if (_panelBenchToolbar == null || _btnRunBenchmark == null || _btnAutoTune == null || _lblBenchmarkSummary == null)
            {
                return;
            }
            _btnRunBenchmark.Location = new Point(0, Dpi(2));
            _btnAutoTune.Location = new Point(_btnRunBenchmark.Right + Dpi(8), Dpi(2));
            int sumX = _btnAutoTune.Right + Dpi(12);
            int sumW = Math.Max(Dpi(60), _panelBenchToolbar.ClientSize.Width - sumX - Dpi(4));
            _lblBenchmarkSummary.Location = new Point(sumX, Dpi(9));
            _lblBenchmarkSummary.Size = new Size(sumW, Dpi(24));
        }

        private void LayoutSettingsCardControls()
        {
            if (_panelSettingsScroll == null)
            {
                return;
            }

            int leftMaxRight = 0;
            CheckBox[] leftBoxes = new CheckBox[]
            {
                _chkAutoStart,
                _chkGameMode,
                _chkGameModeAutoStop,
                _chkMiniOverlay,
                _chkBlockNonEuRoblox
            };
            for (int i = 0; i < leftBoxes.Length; i++)
            {
                if (leftBoxes[i] != null && leftBoxes[i].PreferredSize.Width > leftMaxRight)
                {
                    leftMaxRight = leftBoxes[i].PreferredSize.Width;
                }
            }

            int rightColX = leftMaxRight + Dpi(16);
            if (_chkEnableWhitelist != null) _chkEnableWhitelist.Location = new Point(rightColX, Dpi(22));
            if (_chkBlockQuic != null) _chkBlockQuic.Location = new Point(rightColX, Dpi(44));
            if (_chkAutoHeal != null) _chkAutoHeal.Location = new Point(rightColX, Dpi(66));
            if (_chkSoundFeedback != null) _chkSoundFeedback.Location = new Point(rightColX, Dpi(88));

            if (_lblIspPreset != null && _cboIspPreset != null && _btnApplyIspPreset != null)
            {
                int ispCboX = Math.Max(Dpi(100), _lblIspPreset.PreferredWidth + Dpi(8));
                _cboIspPreset.Location = new Point(ispCboX, Dpi(134));
                _btnApplyIspPreset.Location = new Point(_cboIspPreset.Right + Dpi(8), Dpi(134));
            }

            int availW = Math.Max(Dpi(300), _panelSettingsScroll.ClientSize.Width - Dpi(4));
            if (_lblAutoNote != null)
            {
                _lblAutoNote.Size = new Size(availW, Dpi(18));
            }
            if (_panelSettingsToolsFlow != null)
            {
                _panelSettingsToolsFlow.MaximumSize = new Size(availW, 0);
                _panelSettingsToolsFlow.Width = availW;
            }
        }

        private void LayoutEditorToolbars()
        {
            if (_panelEditorToolbar != null)
            {
                int w = Math.Max(Dpi(420), _panelEditorToolbar.ClientSize.Width);
                if (_btnEditBlacklist != null && _btnEditWhitelist != null)
                {
                    _btnEditBlacklist.Location = new Point(0, Dpi(1));
                    _btnEditWhitelist.Location = new Point(_btnEditBlacklist.Right + Dpi(6), Dpi(1));
                }
                if (_btnSaveList != null && _btnReloadList != null && _lblDomainCount != null && _btnEditWhitelist != null)
                {
                    _btnSaveList.Location = new Point(w - _btnSaveList.Width, Dpi(1));
                    _btnReloadList.Location = new Point(_btnSaveList.Left - Dpi(6) - _btnReloadList.Width, Dpi(1));
                    int countX = _btnEditWhitelist.Right + Dpi(8);
                    int countW = Math.Max(Dpi(40), _btnReloadList.Left - countX - Dpi(8));
                    _lblDomainCount.Location = new Point(countX, Dpi(4));
                    _lblDomainCount.Size = new Size(countW, Dpi(22));
                }

                if (_lblPresets != null &&
                    _btnPresetRobloxDiscord != null &&
                    _btnPresetRobloxOnly != null &&
                    _btnPresetDiscordOnly != null &&
                    _btnPresetTurkiyeGenel != null &&
                    _lblPresetHint != null)
                {
                    int px = _lblPresets.PreferredWidth + Dpi(6);
                    _btnPresetRobloxDiscord.Location = new Point(px, Dpi(35));
                    _btnPresetRobloxOnly.Location = new Point(_btnPresetRobloxDiscord.Right + Dpi(5), Dpi(35));
                    _btnPresetDiscordOnly.Location = new Point(_btnPresetRobloxOnly.Right + Dpi(5), Dpi(35));
                    _btnPresetTurkiyeGenel.Location = new Point(_btnPresetDiscordOnly.Right + Dpi(5), Dpi(35));

                    int hintX = _btnPresetTurkiyeGenel.Right + Dpi(8);
                    int hintW = Math.Max(Dpi(30), w - hintX - Dpi(2));
                    _lblPresetHint.Location = new Point(hintX, Dpi(41));
                    _lblPresetHint.Size = new Size(hintW, Dpi(18));
                }

                if (_lblWhitelistInfo != null)
                {
                    _lblWhitelistInfo.Size = new Size(Math.Max(Dpi(120), w - Dpi(4)), Dpi(20));
                }
            }

            if (_panelCountryPackBar != null &&
                _lblCountryPack != null &&
                _cboCountryPack != null &&
                _btnLoadCountryPack != null &&
                _btnOpenCountriesFolder != null)
            {
                int cw = Math.Max(Dpi(420), _panelCountryPackBar.ClientSize.Width);
                _lblCountryPack.Location = new Point(0, Dpi(7));
                _btnOpenCountriesFolder.Location = new Point(cw - _btnOpenCountriesFolder.Width, Dpi(3));
                _btnLoadCountryPack.Location = new Point(_btnOpenCountriesFolder.Left - Dpi(6) - _btnLoadCountryPack.Width, Dpi(3));
                int cboX = _lblCountryPack.PreferredWidth + Dpi(8);
                int cboW = Math.Max(Dpi(160), _btnLoadCountryPack.Left - cboX - Dpi(8));
                _cboCountryPack.Location = new Point(cboX, Dpi(3));
                _cboCountryPack.Width = cboW;
            }

            if (_panelQuickAddBar != null &&
                _txtQuickAddDomain != null &&
                _btnQuickAddDomain != null &&
                _lblSearchDomain != null &&
                _txtSearchDomain != null &&
                _lblSearchMatch != null)
            {
                int qw = Math.Max(Dpi(420), _panelQuickAddBar.ClientSize.Width);
                _txtQuickAddDomain.Location = new Point(0, Dpi(4));
                _btnQuickAddDomain.Location = new Point(_txtQuickAddDomain.Right + Dpi(6), Dpi(3));

                _lblSearchMatch.Location = new Point(qw - _lblSearchMatch.Width, Dpi(5));
                _txtSearchDomain.Location = new Point(_lblSearchMatch.Left - Dpi(6) - _txtSearchDomain.Width, Dpi(4));
                _lblSearchDomain.Location = new Point(_txtSearchDomain.Left - Dpi(6) - _lblSearchDomain.PreferredWidth, Dpi(7));
            }
        }

        private Button CreateActionButton(string text, Color backColor, int minLogicalWidth, int logicalHeight)
        {
            if (_actionBtnFont == null)
            {
                _actionBtnFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
            RoundedButton btn = new RoundedButton();
            btn.UseMnemonic = false;
            btn.Font = _actionBtnFont;
            btn.Text = text;
            btn.Size = new Size(MeasureButtonWidth(text, btn.Font, minLogicalWidth, 22), Dpi(logicalHeight));
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.CornerRadius = Dpi(8);
            if (backColor == ThemeHover || backColor == ThemeSurface || backColor == ThemeInputBg)
            {
                btn.BorderColor = ThemeBorder;
                btn.BorderWidth = 1;
            }
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private static string EscapeMenuText(string text)
        {
            return string.IsNullOrEmpty(text) ? string.Empty : text.Replace("&", "&&");
        }

        private void BuildTrayIcon()
        {
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Renderer = new DarkToolStripRenderer();
            _trayMenu.ShowImageMargin = false;
            _trayMenu.BackColor = ThemeSurface;
            _trayMenu.ForeColor = ThemeText;
            _trayMenu.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);

            _trayShowItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.show", "Uygulamayı Göster")));
            _trayShowItem.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _trayShowItem.Click += delegate(object sender, EventArgs e) { ShowFromTray(); };

            _trayPingInfoItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.ping_init", "Anlık Ping: Ölçülüyor...")));
            _trayPingInfoItem.Enabled = false;

            _trayServerInfoItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.server_waiting", "Oyun Sunucusu: Bekleniyor...")));
            _trayServerInfoItem.Enabled = false;

            _trayToggleItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.start", "Motoru Başlat")));
            _trayToggleItem.Click += delegate(object sender, EventArgs e) { ToggleEngine(true); };

            _trayRestartItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.restart", "🔄 Motoru Yeniden Başlat")));
            _trayRestartItem.Click += delegate(object sender, EventArgs e) { RestartEngineQuick(); };

            _trayWizardItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.wizard", "✨ En Hafif Ayarı Bul")));
            _trayWizardItem.Click += delegate(object sender, EventArgs e)
            {
                ShowFromTray();
                if (_isCompactMode)
                {
                    ApplyCompactMode(false);
                }
                SelectTab(3);
                RunStrategyFinderAsync();
            };

            _trayOverlayItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.overlay", "Oyun İçi Mini Ping Çubuğu (Ctrl+Shift+O)")));
            _trayOverlayItem.Click += delegate(object sender, EventArgs e)
            {
                if (_chkMiniOverlay != null)
                {
                    _chkMiniOverlay.Checked = !_chkMiniOverlay.Checked;
                }
            };

            _trayProfileMenu = new ToolStripMenuItem(EscapeMenuText(L.T("tray.profile_menu", "Çalışma Profili")));
            ConfigureDarkSubmenuDropDown(_trayProfileMenu);
            RebuildTrayProfileSubmenu();

            _trayDnsMenu = new ToolStripMenuItem(EscapeMenuText(L.T("tray.dns_menu", "DNS Sunucusu")));
            ConfigureDarkSubmenuDropDown(_trayDnsMenu);
            RebuildTrayDnsSubmenu();

            _trayFlushDnsItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.flush_dns", "İnternet Önbelleğini Yenile")));
            _trayFlushDnsItem.Click += delegate(object sender, EventArgs e) { RunDnsFlushAndPrewarm(); };

            _trayUpdateItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.check_update", "Güncelleme Kontrolü")));
            _trayUpdateItem.Click += delegate(object sender, EventArgs e) { RunUpdateCheckAsync(true); };

            _trayExitItem = new ToolStripMenuItem(EscapeMenuText(L.T("tray.exit", "Tamamen Çıkış")));
            _trayExitItem.ForeColor = ThemeRed;
            _trayExitItem.Click += delegate(object sender, EventArgs e) { ExitApplication(); };

            _trayMenu.Items.Add(_trayShowItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayPingInfoItem);
            _trayMenu.Items.Add(_trayServerInfoItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayToggleItem);
            _trayMenu.Items.Add(_trayRestartItem);
            _trayMenu.Items.Add(_trayWizardItem);
            _trayMenu.Items.Add(_trayOverlayItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayProfileMenu);
            _trayMenu.Items.Add(_trayDnsMenu);
            _trayMenu.Items.Add(_trayFlushDnsItem);
            _trayMenu.Items.Add(_trayUpdateItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayExitItem);

            _trayMenu.Opening += delegate(object sender, System.ComponentModel.CancelEventArgs e)
            {
                SyncTraySelectionMenus();
                if (!IsSilentGameModeSuppressed())
                {
                    TriggerBackgroundCdnPing();
                    TriggerBackgroundRobloxServerCheck();
                }
            };

            _trayStatusIcon = AppIcon.CreateStatusShieldIcon(false);
            _lastTrayIconState = 0;

            _notifyIcon = new NotifyIcon();
            _notifyIcon.Icon = _trayStatusIcon != null ? _trayStatusIcon : _appIcon;
            _notifyIcon.Text = "VeloDPI — Kapalı";
            _notifyIcon.ContextMenuStrip = _trayMenu;
            _notifyIcon.Visible = true;
            _notifyIcon.DoubleClick += delegate(object sender, EventArgs e) { ShowFromTray(); };
        }

        private static void DisposeAndClearDropDownItems(ToolStripMenuItem menu)
        {
            if (menu == null)
            {
                return;
            }
            while (menu.DropDownItems.Count > 0)
            {
                ToolStripItem oldItem = menu.DropDownItems[0];
                menu.DropDownItems.RemoveAt(0);
                if (oldItem != null)
                {
                    oldItem.Dispose();
                }
            }
        }

        private void RebuildTrayProfileSubmenu()
        {
            if (_trayProfileMenu == null || _cboProfile == null)
            {
                return;
            }
            DisposeAndClearDropDownItems(_trayProfileMenu);
            for (int i = 0; i < _cboProfile.Items.Count; i++)
            {
                int capturedIndex = i;
                ToolStripMenuItem sub = new ToolStripMenuItem(_cboProfile.Items[i].ToString().Replace("&", "&&"));
                sub.Click += delegate(object sender, EventArgs e)
                {
                    if (!_strategyRunning && capturedIndex >= 0 && capturedIndex < _cboProfile.Items.Count)
                    {
                        _cboProfile.SelectedIndex = capturedIndex;
                    }
                };
                _trayProfileMenu.DropDownItems.Add(sub);
            }
        }

        private void RebuildTrayDnsSubmenu()
        {
            if (_trayDnsMenu == null || _cboDns == null)
            {
                return;
            }

            DisposeAndClearDropDownItems(_trayDnsMenu);
            for (int i = 0; i < _cboDns.Items.Count; i++)
            {
                int capturedIndex = i;
                ToolStripMenuItem sub = new ToolStripMenuItem(_cboDns.Items[i].ToString().Replace("&", "&&"));
                sub.Click += delegate(object sender, EventArgs e)
                {
                    if (!_strategyRunning && capturedIndex >= 0 && capturedIndex < _cboDns.Items.Count)
                    {
                        _cboDns.SelectedIndex = capturedIndex;
                    }
                };
                _trayDnsMenu.DropDownItems.Add(sub);
            }

            _trayDnsMenu.DropDownItems.Add(new ToolStripSeparator());
            ToolStripMenuItem customItem = new ToolStripMenuItem(L.T("tray.custom_dns", "Özel DNS (IP:Port)...").Replace("&", "&&"));
            customItem.Click += delegate(object sender, EventArgs e)
            {
                if (!_strategyRunning)
                {
                    PromptCustomDnsDialog();
                }
            };
            _trayDnsMenu.DropDownItems.Add(customItem);
        }

        private static void ConfigureDarkSubmenuDropDown(ToolStripMenuItem parentItem)
        {
            ToolStripDropDownMenu drop = parentItem.DropDown as ToolStripDropDownMenu;
            if (drop != null)
            {
                drop.ShowImageMargin = false;
                drop.ShowCheckMargin = true;
                drop.BackColor = ThemeSurface;
                drop.ForeColor = ThemeText;
            }
        }

        private void SyncTraySelectionMenus()
        {
            if (_trayProfileMenu != null)
            {
                for (int i = 0; i < _trayProfileMenu.DropDownItems.Count; i++)
                {
                    ToolStripMenuItem item = _trayProfileMenu.DropDownItems[i] as ToolStripMenuItem;
                    if (item != null)
                    {
                        item.Checked = (i == _cboProfile.SelectedIndex);
                    }
                }
            }

            if (_trayDnsMenu != null)
            {
                for (int i = 0; i < _cboDns.Items.Count && i < _trayDnsMenu.DropDownItems.Count; i++)
                {
                    ToolStripMenuItem item = _trayDnsMenu.DropDownItems[i] as ToolStripMenuItem;
                    if (item != null)
                    {
                        item.Checked = (i == _cboDns.SelectedIndex);
                    }
                }
            }

            if (_trayOverlayItem != null && _chkMiniOverlay != null)
            {
                _trayOverlayItem.Checked = _chkMiniOverlay.Checked;
            }

            if (_trayToggleItem != null)
            {
                _trayToggleItem.Enabled = !_strategyRunning;
            }
            if (_trayRestartItem != null)
            {
                _trayRestartItem.Enabled = !_strategyRunning;
            }
            if (_trayProfileMenu != null)
            {
                _trayProfileMenu.Enabled = !_strategyRunning;
            }
            if (_trayDnsMenu != null)
            {
                _trayDnsMenu.Enabled = !_strategyRunning;
            }
            if (_trayWizardItem != null)
            {
                _trayWizardItem.Enabled = !_diagRunning;
            }

            UpdateTrayInfoItems();
        }

        private string LocalizePingDisplayText(string rawPingText)
        {
            if (string.IsNullOrEmpty(rawPingText) ||
                string.Equals(rawPingText, "Ölçülüyor...", StringComparison.Ordinal) ||
                string.Equals(rawPingText, "Measuring...", StringComparison.Ordinal))
            {
                return L.T("status.measuring", "Ölçülüyor...");
            }
            if (string.Equals(rawPingText, "Erişim Yok", StringComparison.Ordinal) ||
                string.Equals(rawPingText, "Unreachable", StringComparison.Ordinal))
            {
                return L.T("status.unreachable", "Erişim Yok");
            }
            return rawPingText;
        }

        private void UpdateTrayInfoItems()
        {
            if (_trayPingInfoItem != null)
            {
                _trayPingInfoItem.Text = L.F("tray.ping_fmt", LocalizePingDisplayText(_lastPingDisplayText), GetSelectedDnsDisplayShort()).Replace("&", "&&");
            }

            if (_trayServerInfoItem != null)
            {
                if (_lastRobloxServerInfo != null && _lastRobloxServerInfo.Found)
                {
                    string prefix = _lastRobloxServerInfo.IsHighPingWarning
                        ? L.T("tray.server_warn_prefix", "Oyun Sunucusu: ⚠ ")
                        : L.T("tray.server_prefix", "Oyun Sunucusu: ");
                    string body = _lastRobloxServerInfo.PingMs.HasValue
                        ? string.Format("{0}{1} ({2} ms)", prefix, _lastRobloxServerInfo.RegionName, _lastRobloxServerInfo.PingMs.Value)
                        : string.Format("{0}{1}", prefix, _lastRobloxServerInfo.RegionName);
                    _trayServerInfoItem.Text = body.Replace("&", "&&");
                }
                else
                {
                    _trayServerInfoItem.Text = L.T("tray.server_waiting", "Oyun Sunucusu: Bekleniyor...").Replace("&", "&&");
                }
            }
        }

        private void UpdateTrayStatusIcon(bool isRunning)
        {
            int nextState = isRunning ? 1 : 0;
            if (_lastTrayIconState == nextState && _trayStatusIcon != null)
            {
                return;
            }

            Icon nextIcon = null;
            try
            {
                nextIcon = AppIcon.CreateStatusShieldIcon(isRunning);
            }
            catch
            {
                nextIcon = null;
            }

            if (nextIcon == null)
            {
                return;
            }

            Icon oldIcon = _trayStatusIcon;
            _trayStatusIcon = nextIcon;
            _lastTrayIconState = nextState;

            if (_notifyIcon != null)
            {
                _notifyIcon.Icon = nextIcon;
            }

            if (oldIcon != null && oldIcon != _appIcon)
            {
                try
                {
                    oldIcon.Dispose();
                }
                catch
                {
                }
            }
        }

        private void BindEvents()
        {
            _btnCompactToggle.Click += delegate(object sender, EventArgs e)
            {
                ApplyCompactMode(true);
                SavePreferences();
            };
            _btnCompactAdvanced.Click += delegate(object sender, EventArgs e)
            {
                ApplyCompactMode(false);
                SavePreferences();
            };
            _btnCompactExit.Click += delegate(object sender, EventArgs e) { HideToTray(); };
            _btnCompactStartStop.Click += delegate(object sender, EventArgs e) { ToggleEngine(false); };
            _btnCompactWizard.Click += delegate(object sender, EventArgs e)
            {
                if (_isCompactMode && !_strategyRunning)
                {
                    ApplyCompactMode(false);
                    SavePreferences();
                }
                SelectTab(3);
                RunStrategyFinderAsync();
            };

            _btnQuickWizard.Click += delegate(object sender, EventArgs e)
            {
                SelectTab(3);
                RunStrategyFinderAsync();
            };
            _btnLangToggle.Click += delegate(object sender, EventArgs e) { ToggleLanguage(); };
            _btnStartStop.Click += delegate(object sender, EventArgs e) { ToggleEngine(false); };
            _btnExitApp.Click += delegate(object sender, EventArgs e) { HideToTray(); };
            _btnCustomDns.Click += delegate(object sender, EventArgs e) { PromptCustomDnsDialog(); };

            _btnTabLog.Click += delegate(object sender, EventArgs e) { SelectTab(0); };
            _btnTabBenchmark.Click += delegate(object sender, EventArgs e) { SelectTab(1); };
            _btnTabSettings.Click += delegate(object sender, EventArgs e) { SelectTab(2); };
            _btnTabDiagnostics.Click += delegate(object sender, EventArgs e) { SelectTab(3); };

            _btnClearLog.Click += delegate(object sender, EventArgs e)
            {
                _rtbLog.Clear();
                QueueLog("[BİLGİ] Günlük temizlendi.");
            };
            _btnFlushPrewarm.Click += delegate(object sender, EventArgs e) { RunDnsFlushAndPrewarm(); };
            _btnRunBenchmark.Click += delegate(object sender, EventArgs e) { RunBenchmarkAsync(); };
            _btnAutoTune.Click += delegate(object sender, EventArgs e) { RunAutoTuneAsync(); };

            _btnRunDiagnostics.Click += delegate(object sender, EventArgs e) { RunDiagnosticsAsync(); };
            _btnRunRegionPing.Click += delegate(object sender, EventArgs e) { RunRegionPingAsync(); };
            _btnStrategyFinder.Click += delegate(object sender, EventArgs e) { RunStrategyFinderAsync(); };
            _btnServerHistory.Click += delegate(object sender, EventArgs e) { ShowServerHistoryInGrid(); };
            _chkStopOnFirstPass.CheckedChanged += delegate(object sender, EventArgs e)
            {
                if (!_isInitializing)
                {
                    SavePreferences();
                }
            };
            _btnExportReport.Click += delegate(object sender, EventArgs e) { ExportSupportReport(); };
            _btnCheckUpdate.Click += delegate(object sender, EventArgs e) { RunUpdateCheckAsync(true); };

            _btnLatencyTweaks.Click += delegate(object sender, EventArgs e) { ToggleWindowsLatencyTweaks(); };
            _btnDefenderGuide.Click += delegate(object sender, EventArgs e) { ShowDefenderGuideDialog(); };
            _btnExportProfile.Click += delegate(object sender, EventArgs e) { ExportProfileToFile(); };
            _btnImportProfile.Click += delegate(object sender, EventArgs e) { ImportProfileFromFile(); };

            _btnApplyIspPreset.Click += delegate(object sender, EventArgs e)
            {
                IspPreset selected = _cboIspPreset != null ? (_cboIspPreset.SelectedItem as IspPreset) : null;
                ApplyIspPreset(selected);
            };

            _btnEditBlacklist.Click += delegate(object sender, EventArgs e)
            {
                if (_editingWhitelist)
                {
                    _editingWhitelist = false;
                    UpdateEditorModeButtons();
                    LoadDomainList(false);
                }
            };
            _btnEditWhitelist.Click += delegate(object sender, EventArgs e)
            {
                if (!_editingWhitelist)
                {
                    _editingWhitelist = true;
                    UpdateEditorModeButtons();
                    LoadDomainList(false);
                }
            };
            _btnSaveList.Click += delegate(object sender, EventArgs e) { SaveDomainList(); };
            _btnReloadList.Click += delegate(object sender, EventArgs e) { LoadDomainList(true); };
            _txtDomainList.TextChanged += delegate(object sender, EventArgs e)
            {
                UpdateDomainCountLabel();
                UpdateDomainSearchMatches(false);
            };
            _btnQuickAddDomain.Click += delegate(object sender, EventArgs e) { PerformQuickAddDomain(); };
            _txtQuickAddDomain.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    PerformQuickAddDomain();
                }
            };
            _txtSearchDomain.TextChanged += delegate(object sender, EventArgs e) { UpdateDomainSearchMatches(true); };

            _btnPresetRobloxDiscord.Click += delegate(object sender, EventArgs e) { ApplyDomainPreset(0); };
            _btnPresetRobloxOnly.Click += delegate(object sender, EventArgs e) { ApplyDomainPreset(1); };
            _btnPresetDiscordOnly.Click += delegate(object sender, EventArgs e) { ApplyDomainPreset(3); };
            _btnPresetTurkiyeGenel.Click += delegate(object sender, EventArgs e) { ApplyDomainPreset(2); };

            _cboProfile.SelectedIndexChanged += OnConfigSelectionChanged;
            if (_cboScope != null) _cboScope.SelectedIndexChanged += OnConfigSelectionChanged;
            _cboDns.SelectedIndexChanged += OnConfigSelectionChanged;
            _chkAutoStart.CheckedChanged += OnAutoStartCheckedChanged;
            _chkBlockQuic.CheckedChanged += OnEngineProtectionOptionChanged;
            _chkEnableWhitelist.CheckedChanged += OnEngineProtectionOptionChanged;
            _chkAutoHeal.CheckedChanged += delegate(object sender, EventArgs e)
            {
                if (!_isInitializing)
                {
                    SavePreferences();
                }
            };
            _chkMiniOverlay.CheckedChanged += OnMiniOverlayCheckedChanged;
            _chkSoundFeedback.CheckedChanged += delegate(object sender, EventArgs e)
            {
                if (!_isInitializing)
                {
                    SavePreferences();
                }
            };
            _chkBlockNonEuRoblox.CheckedChanged += delegate(object sender, EventArgs e)
            {
                if (_engine != null)
                {
                    _engine.BlockNonEuRobloxServers = _chkBlockNonEuRoblox.Checked;
                }
                if (!_isInitializing)
                {
                    SavePreferences();
                    QueueLog(_chkBlockNonEuRoblox.Checked
                        ? "[BÖLGE] Uzak Roblox sunucu engelleme (Sadece Avrupa) etkinleştirildi."
                        : "[BÖLGE] Uzak Roblox sunucu engelleme devre dışı bırakıldı.");
                    if (!_strategyRunning && !_isShuttingDown && _engine != null && _engine.IsRunning)
                    {
                        QueueLog("[BÖLGE] WinDivert filtresi güncelleniyor; motor yeniden başlatılıyor...");
                        TryExportWarmDohCache();
                        _engine.Stop();
                        StartEngineInternal(false);
                    }
                }
            };
            _btnLoadCountryPack.Click += delegate(object sender, EventArgs e)
            {
                LoadSelectedCountryPack();
            };
            _btnOpenCountriesFolder.Click += delegate(object sender, EventArgs e)
            {
                try
                {
                    string cdir = CountryPacks.GetCountriesDirectory(AppDomain.CurrentDomain.BaseDirectory);
                    if (!Directory.Exists(cdir))
                    {
                        Directory.CreateDirectory(cdir);
                    }
                    Process.Start("explorer.exe", "\"" + cdir + "\"");
                }
                catch
                {
                }
            };
            _chkGameMode.CheckedChanged += OnGameModeCheckedChanged;
            _chkGameModeAutoStop.CheckedChanged += delegate(object sender, EventArgs e)
            {
                _gameAbsentTicks = 0;
                if (!_isInitializing)
                {
                    SavePreferences();
                }
            };

            _engine.OnLog += Engine_OnLog;
            _engine.OnSniDetected += Engine_OnSniDetected;

            _uiTimer = new System.Windows.Forms.Timer();
            _uiTimer.Interval = 500;
            _uiTimer.Tick += UiTimer_Tick;

            _pingTimer = new System.Windows.Forms.Timer();
            _pingTimer.Interval = 10000;
            _pingTimer.Tick += delegate(object sender, EventArgs e)
            {
                if (IsSilentGameModeSuppressed())
                {
                    return;
                }
                if (this.Visible && this.WindowState != FormWindowState.Minimized)
                {
                    TriggerBackgroundCdnPing();
                }
                TriggerBackgroundRobloxServerCheck();
            };

            _gameDetectTimer = new System.Windows.Forms.Timer();
            _gameDetectTimer.Interval = 5000;
            _gameDetectTimer.Tick += GameDetectTimer_Tick;

            this.Load += MainForm_Load;
            this.Shown += MainForm_Shown;
            this.FormClosing += MainForm_FormClosing;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _uiTimer.Start();
            _pingTimer.Start();
            SubscribeNetworkWatchdog();

            if (_chkGameMode.Checked)
            {
                _gameDetectTimer.Start();
            }

            if (_chkMiniOverlay != null && _chkMiniOverlay.Checked)
            {
                SetMiniOverlayVisible(true);
            }

            QueueLog("[BİLGİ] VeloDPI v" + AppVersion + " Akıllı Kademeli Motor başlatıldı.");
            QueueLog("[BİLGİ] Alan adı listesi: " + RelativeBlacklistDisplay + " | Kısayollar: Ctrl+Shift+D, Ctrl+Shift+O");

            Task.Run(delegate
            {
                try
                {
                    string healthMsg = NetworkTools.RunStartupHealthCleanup();
                    if (!string.IsNullOrEmpty(healthMsg))
                    {
                        QueueLog("[SAĞLIK] " + healthMsg);
                    }
                }
                catch
                {
                }
            });

            TriggerBackgroundCdnPing();
            TriggerBackgroundRobloxServerCheck();

            if (_isAutoStart)
            {
                QueueLog("[OTO-BAŞLAT] Sistem açılışında otomatik başlatma algılandı; kayıtlı ayarlarınızla motor başlatılıyor...");
                ToggleEngine(true);
                if (!_engine.IsRunning)
                {
                    Task.Run(delegate
                    {
                        Thread.Sleep(4000);
                        if (_isShuttingDown || this.IsDisposed || !this.IsHandleCreated || _engine.IsRunning || _strategyRunning)
                        {
                            return;
                        }
                        try
                        {
                            this.BeginInvoke(new Action(delegate
                            {
                                if (!_isShuttingDown && !this.IsDisposed && !_engine.IsRunning && !_strategyRunning)
                                {
                                    QueueLog(L.T("log.autostart_retry", "[OTO-BAŞLAT] Açılış sonrası otomatik yeniden deneniyor..."));
                                    ToggleEngine(true);
                                }
                            }));
                        }
                        catch
                        {
                        }
                    });
                }
            }
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (_isAutoStart)
            {
                this.Hide();
                this.Opacity = 1.0;
            }
        }

        private void HideToTray()
        {
            this.Hide();
            this.ShowInTaskbar = false;
            SyncEnginePacketLogSuppression();

            if (!_trayTipShown && _notifyIcon != null)
            {
                _trayTipShown = true;
                _notifyIcon.ShowBalloonTip(
                    2500,
                    "VeloDPI",
                    L.T("tray.tip.minimized", "Uygulama sağ alt sistem tepsisinde çalışmaya devam ediyor (Kısayol: Ctrl+Shift+D)."),
                    ToolTipIcon.Info);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            ShutdownAndCleanup();
        }

        private void SubscribeNetworkWatchdog()
        {
            if (_networkEventsSubscribed)
            {
                return;
            }

            try
            {
                NetworkChange.NetworkAddressChanged += OnSystemNetworkAddressChanged;
                NetworkChange.NetworkAvailabilityChanged += OnSystemNetworkAvailabilityChanged;
                _networkEventsSubscribed = true;
            }
            catch
            {
                _networkEventsSubscribed = false;
            }
        }

        private void UnsubscribeNetworkWatchdog()
        {
            if (!_networkEventsSubscribed)
            {
                return;
            }

            try
            {
                NetworkChange.NetworkAddressChanged -= OnSystemNetworkAddressChanged;
                NetworkChange.NetworkAvailabilityChanged -= OnSystemNetworkAvailabilityChanged;
            }
            catch
            {
            }
            finally
            {
                _networkEventsSubscribed = false;
            }
        }

        private void OnSystemNetworkAddressChanged(object sender, EventArgs e)
        {
            bool isAvailable = false;
            try
            {
                isAvailable = NetworkInterface.GetIsNetworkAvailable();
            }
            catch
            {
                isAvailable = false;
            }
            TriggerAutoHealOnNetworkChange(isAvailable);
        }

        private void OnSystemNetworkAvailabilityChanged(object sender, NetworkAvailabilityEventArgs e)
        {
            bool isAvailable = e != null && e.IsAvailable;
            TriggerAutoHealOnNetworkChange(isAvailable);
        }

        private void TriggerAutoHealOnNetworkChange(bool isNetworkAvailable)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
            {
                return;
            }

            try
            {
                this.BeginInvoke(new Action(delegate
                {
                    HandleNetworkWatchdogEvent(isNetworkAvailable);
                }));
            }
            catch
            {
            }
        }

        private void HandleNetworkWatchdogEvent(bool isNetworkAvailable)
        {
            if (this.IsDisposed || _isShuttingDown || _strategyRunning)
            {
                return;
            }

            string nextFingerprint = SafeGetNetworkFingerprint();
            bool fingerprintChanged = !string.IsNullOrEmpty(nextFingerprint) &&
                                      !string.Equals(nextFingerprint, _currentNetFingerprint, StringComparison.OrdinalIgnoreCase);
            _currentNetFingerprint = nextFingerprint;

            NetworkProfileEntry savedEntry;
            if (fingerprintChanged && _networkProfiles.TryGetValue(_currentNetFingerprint, out savedEntry) && savedEntry != null)
            {
                ApplyNetworkProfileEntry(savedEntry);
                QueueLog("[AĞ HAFIZASI] Yeni ağ algılandı; kayıtlı en iyi profil uygulandı.");
                if (_engine.IsRunning)
                {
                    TryExportWarmDohCache();
                    _engine.Stop();
                    StartEngineInternal(true);
                }
            }

            if (_chkAutoHeal == null || !_chkAutoHeal.Checked || !_engine.IsRunning)
            {
                return;
            }

            DateTime nowUtc = DateTime.UtcNow;
            if (_lastAutoHealUtc != DateTime.MinValue && (nowUtc - _lastAutoHealUtc).TotalSeconds < 5.0)
            {
                return;
            }
            _lastAutoHealUtc = nowUtc;

            NetworkTools.FlushDnsCacheFast();
            _engine.ClearDohCache();
            QueueLog("[OTO-ONARIM] Ağ değişikliği algılandı; DNS/DoH önbelleği yenilendi.");

            if (isNetworkAvailable)
            {
                DnsOption dnsOpt = GetSelectedDnsOption();
                string dnsEndpoint = dnsOpt != null ? dnsOpt.EndpointString : "1.1.1.1";
                bool useDoh = dnsOpt != null && dnsOpt.UseDohProxy;
                NetworkTools.PrewarmRobloxDnsAsync(dnsEndpoint, useDoh, null);
                TriggerBackgroundCdnPing();
                SchedulePostReconnectProbe();
            }
        }

        private void SchedulePostReconnectProbe()
        {
            int token = Interlocked.Increment(ref _reconnectProbeToken);
            Task.Run(delegate
            {
                try
                {
                    Thread.Sleep(1500);
                    if (Volatile.Read(ref _reconnectProbeToken) != token || !_engine.IsRunning || this.IsDisposed)
                    {
                        return;
                    }

                    if (QuickCheckHttpsConnectivity())
                    {
                        return;
                    }

                    Thread.Sleep(4000);
                    if (Volatile.Read(ref _reconnectProbeToken) != token || !_engine.IsRunning || this.IsDisposed)
                    {
                        return;
                    }

                    if (QuickCheckHttpsConnectivity())
                    {
                        return;
                    }

                    if (_isShuttingDown || this.IsDisposed || !this.IsHandleCreated)
                    {
                        return;
                    }

                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown ||
                            this.IsDisposed ||
                            _strategyRunning ||
                            Volatile.Read(ref _reconnectProbeToken) != token ||
                            _chkAutoHeal == null ||
                            !_chkAutoHeal.Checked ||
                            !_engine.IsRunning)
                        {
                            return;
                        }
                        TryAutoEscalateOneTier();
                    }));
                }
                catch
                {
                }
            });
        }

        private static bool QuickCheckHttpsConnectivity()
        {
            return NetworkTools.QuickCheckHttpsConnectivity(2500);
        }

        private void TryAutoEscalateOneTier()
        {
            DpiMode curMode = GetSelectedMode();
            DnsOption curDns = GetSelectedDnsOption();
            bool curUseDoh = curDns != null && curDns.UseDohProxy;

            DpiMode nextMode = curMode;
            bool switchToCloudflareDoh = false;
            bool enableQuicBlock = _chkBlockQuic != null && _chkBlockQuic.Checked;
            string desc;

            if (curMode == DpiMode.FilteredRobloxDiscord)
            {
                nextMode = DpiMode.PureFragmentation;
                desc = L.ProfileShortName(DpiMode.PureFragmentation);
            }
            else if (curMode == DpiMode.PureFragmentation || curMode == DpiMode.ClassicFixedTtl5)
            {
                nextMode = DpiMode.ZeroStutterAutoTtl;
                enableQuicBlock = true;
                desc = L.ProfileShortName(DpiMode.ZeroStutterAutoTtl);
            }
            else if (curMode == DpiMode.ZeroStutterAutoTtl)
            {
                nextMode = DpiMode.SuperonlineBadSeq;
                enableQuicBlock = true;
                desc = L.ProfileShortName(DpiMode.SuperonlineBadSeq);
            }
            else if (curMode == DpiMode.SuperonlineBadSeq && !curUseDoh)
            {
                nextMode = DpiMode.SuperonlineBadSeq;
                switchToCloudflareDoh = true;
                enableQuicBlock = true;
                desc = L.T("profile.max_shield.short", "Maksimum Kalkan (Tam Güç + Şifreli DoH)");
            }
            else
            {
                QueueLog("[OTO-YÜKSELTME] Bağlantı doğrulanamadı; zaten en yüksek koruma kademesi aktif.");
                return;
            }

            _isInitializing = true;
            try
            {
                int profIdx = FindProfileComboIndex(nextMode);
                if (profIdx >= 0)
                {
                    _cboProfile.SelectedIndex = profIdx;
                }
                if (switchToCloudflareDoh)
                {
                    int dohIdx = SelectDnsOptionFromStrategy("1.1.1.1", true, "https://1.1.1.1/dns-query");
                    if (dohIdx >= 0)
                    {
                        _cboDns.SelectedIndex = dohIdx;
                    }
                }
                if (_chkBlockQuic != null)
                {
                    _chkBlockQuic.Checked = enableQuicBlock;
                }
            }
            finally
            {
                _isInitializing = false;
            }

            SavePreferences();
            SyncTraySelectionMenus();
            UpdateProfileTooltip();
            UpdateSniSubtitleLabel();
            SyncCompactViewLabels();

            string msg = L.F("tray.tip.autoescalate_fmt", desc);
            QueueLog("[OTO-YÜKSELTME] " + msg);
            PlayFeedbackSound();

            if (_engine.IsRunning)
            {
                TryExportWarmDohCache();
                _engine.Stop();
                StartEngineInternal(true);
            }

            if ((!this.Visible || this.WindowState == FormWindowState.Minimized) && _notifyIcon != null)
            {
                _notifyIcon.ShowBalloonTip(3500, L.T("tray.tip.autoescalate_title", "VeloDPI — Otomatik Yükseltme"), msg, ToolTipIcon.Warning);
            }
        }

        private void ExitApplication()
        {
            this.Close();
        }

        private void ShutdownAndCleanup()
        {
            if (_isShuttingDown)
            {
                return;
            }
            _isShuttingDown = true;
            Interlocked.Increment(ref _reconnectProbeToken);
            UnsubscribeNetworkWatchdog();
            UnregisterGlobalHotkey();

            try
            {
                if (_uiTimer != null)
                {
                    _uiTimer.Stop();
                }
                if (_pingTimer != null)
                {
                    _pingTimer.Stop();
                }
                if (_gameDetectTimer != null)
                {
                    _gameDetectTimer.Stop();
                }
            }
            catch
            {
            }

            try
            {
                TryExportWarmDohCache();
                if (_engine.IsRunning)
                {
                    _engine.Stop();
                }
                _engine.Dispose();
            }
            catch
            {
            }

            if (_miniOverlay != null)
            {
                try
                {
                    if (!_miniOverlay.IsDisposed)
                    {
                        _miniOverlay.Close();
                        _miniOverlay.Dispose();
                    }
                }
                catch
                {
                }
                _miniOverlay = null;
            }

            try
            {
                if (_notifyIcon != null)
                {
                    _notifyIcon.Visible = false;
                    _notifyIcon.Dispose();
                    _notifyIcon = null;
                }
            }
            catch
            {
            }

            if (_trayStatusIcon != null && _trayStatusIcon != _appIcon)
            {
                try
                {
                    _trayStatusIcon.Dispose();
                }
                catch
                {
                }
                _trayStatusIcon = null;
            }
        }

        private void ShowFromTray()
        {
            this.ShowInTaskbar = true;
            this.Opacity = 1.0;
            if (!this.Visible)
            {
                this.Show();
            }
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            this.BringToFront();
            this.Activate();
            SyncEnginePacketLogSuppression();
            FlushLogQueue();
            RefreshTelemetryNow(true);
            TriggerBackgroundCdnPing();
            TriggerBackgroundRobloxServerCheck();
        }

        private void SelectTab(int index)
        {
            _activeTabIndex = index;

            _panelTabLog.Visible = (index == 0);
            _panelTabBenchmark.Visible = (index == 1);
            _panelTabSettings.Visible = (index == 2);
            _panelTabDiagnostics.Visible = (index == 3);

            StyleTabButton(_btnTabLog, index == 0);
            StyleTabButton(_btnTabBenchmark, index == 1);
            StyleTabButton(_btnTabSettings, index == 2);
            StyleTabButton(_btnTabDiagnostics, index == 3);
        }

        private void StyleTabButton(Button btn, bool active)
        {
            if (_navFontActive == null)
            {
                _navFontActive = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            }
            if (_navFontNormal == null)
            {
                _navFontNormal = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            }

            RoundedButton rb = btn as RoundedButton;
            if (rb != null)
            {
                rb.IsActiveNav = active;
                rb.BackColor = active ? ThemeNavActiveBg : ThemeSidebar;
                rb.ForeColor = active ? ThemeText : ThemeMuted;
                Font targetFont = active ? _navFontActive : _navFontNormal;
                if (!object.ReferenceEquals(rb.Font, targetFont))
                {
                    rb.Font = targetFont;
                }
                rb.Invalidate();
                return;
            }
            btn.BackColor = active ? ThemeNavActiveBg : ThemeSidebar;
            btn.ForeColor = active ? ThemeText : ThemeMuted;
            btn.Invalidate();
        }

        private DpiMode GetSelectedMode()
        {
            ProfileOption opt = _cboProfile.SelectedItem as ProfileOption;
            if (opt != null)
            {
                return opt.Mode;
            }
            return DpiMode.ZeroStutterAutoTtl;
        }

        private string GetSelectedModeShortLabel()
        {
            ProfileOption opt = _cboProfile.SelectedItem as ProfileOption;
            if (opt != null && !string.IsNullOrEmpty(opt.ShortName))
            {
                return opt.ShortName;
            }
            DpiMode mode = GetSelectedMode();
            switch (mode)
            {
                case DpiMode.ZeroStutterAutoTtl:
                    return "Akıllı Dengeli (Önerilen)";
                case DpiMode.PureFragmentation:
                    return "Hafif & Hızlı (%0 Kayıp)";
                case DpiMode.ClassicFixedTtl5:
                    return "Klasik Uyumluluk";
                case DpiMode.FilteredRobloxDiscord:
                    return "Seçili Siteler (Liste Modu)";
                case DpiMode.SuperonlineBadSeq:
                    return "Tam Güç (Katı ISS)";
                case DpiMode.Custom:
                    return "Özel Ayar (Gelişmiş)";
                default:
                    return "Akıllı Dengeli (Önerilen)";
            }
        }

        private void UpdateProfileTooltip()
        {
            ProfileOption opt = _cboProfile != null ? (_cboProfile.SelectedItem as ProfileOption) : null;
            if (opt != null && !string.IsNullOrEmpty(opt.TooltipText))
            {
                SetToolTipIfChanged(_cboProfile, opt.ShortName + ": " + opt.TooltipText);
            }
        }

        private DnsOption GetSelectedDnsOption()
        {
            DnsOption opt = _cboDns.SelectedItem as DnsOption;
            if (opt != null)
            {
                return opt;
            }
            return _cboDns.Items.Count > 0 ? (_cboDns.Items[0] as DnsOption) : null;
        }

        private string GetSelectedDnsIp()
        {
            DnsOption opt = GetSelectedDnsOption();
            return opt != null ? opt.Ip : "1.1.1.1";
        }

        private ushort GetSelectedDnsPort()
        {
            DnsOption opt = GetSelectedDnsOption();
            return opt != null ? opt.Port : (ushort)53;
        }

        private string GetSelectedDnsEndpointString()
        {
            DnsOption opt = GetSelectedDnsOption();
            return opt != null ? opt.EndpointString : "1.1.1.1";
        }

        private string GetSelectedDnsDisplayShort()
        {
            DnsOption opt = GetSelectedDnsOption();
            if (opt == null)
            {
                return "1.1.1.1";
            }
            if (opt.UseDohProxy)
            {
                return "DoH " + opt.Ip;
            }
            return opt.EndpointString;
        }

        private void PromptCustomDnsDialog()
        {
            using (Font dlgFont = new Font("Segoe UI", 9.0F, FontStyle.Regular))
            using (Font inputFont = new Font("Consolas", 10.0F, FontStyle.Regular))
            using (Form dlg = new Form())
            {
                dlg.Text = L.T("dlg.dns.title", "Özel DNS (IPv4:Port)");
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ClientSize = new Size(Dpi(380), Dpi(168));
                dlg.BackColor = ThemeSurface;
                dlg.ForeColor = ThemeText;
                dlg.Font = dlgFont;
                dlg.HandleCreated += delegate(object sender, EventArgs e)
                {
                    ApplyDarkTitleBar(dlg.Handle);
                };

                Label lblPrompt = new Label();
                lblPrompt.UseMnemonic = false;
                lblPrompt.Text = L.T("dlg.dns.prompt", "Özel DNS IPv4 veya IPv4:Port girin (ör. 1.0.0.1 veya 94.140.15.15:5353):");
                lblPrompt.ForeColor = ThemeText;
                lblPrompt.Location = new Point(Dpi(16), Dpi(14));
                lblPrompt.Size = new Size(Dpi(348), Dpi(36));
                lblPrompt.BackColor = Color.Transparent;

                TextBox txtInput = new TextBox();
                txtInput.Location = new Point(Dpi(16), Dpi(54));
                txtInput.Size = new Size(Dpi(348), Dpi(26));
                txtInput.BackColor = ThemeInputBg;
                txtInput.ForeColor = ThemeText;
                txtInput.BorderStyle = BorderStyle.FixedSingle;
                txtInput.Font = inputFont;
                txtInput.Text = !string.IsNullOrEmpty(_customDnsSpec) ? _customDnsSpec : "1.0.0.1";
                txtInput.SelectAll();

                Label lblErr = new Label();
                lblErr.UseMnemonic = false;
                lblErr.Text = string.Empty;
                lblErr.ForeColor = ThemeRed;
                lblErr.Location = new Point(Dpi(16), Dpi(86));
                lblErr.Size = new Size(Dpi(348), Dpi(20));
                lblErr.BackColor = Color.Transparent;

                Button btnCancel = CreateActionButton(L.T("dlg.dns.cancel", "İptal"), ThemeHover, 92, 32);
                btnCancel.Location = new Point(Dpi(364) - btnCancel.Width, Dpi(120));
                btnCancel.DialogResult = DialogResult.Cancel;

                Button btnOk = CreateActionButton(L.T("dlg.dns.apply", "Uygula"), ThemeEmerald, 102, 32);
                btnOk.Location = new Point(btnCancel.Left - Dpi(8) - btnOk.Width, Dpi(120));

                string validatedSpec = null;
                IPAddress validatedAddr = null;
                int validatedPort = 53;

                btnOk.Click += delegate(object sender, EventArgs e)
                {
                    IPAddress addr;
                    int port;
                    if (!NetworkTools.ParseDnsEndpoint(txtInput.Text, out addr, out port))
                    {
                        lblErr.Text = L.T("dlg.dns.invalid", "Geçersiz format! Örnek: 1.0.0.1 veya 94.140.15.15:5353");
                        return;
                    }

                    validatedAddr = addr;
                    validatedPort = port;
                    validatedSpec = port == 53 ? addr.ToString() : string.Format("{0}:{1}", addr, port);
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };

                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;
                dlg.Controls.Add(lblPrompt);
                dlg.Controls.Add(txtInput);
                dlg.Controls.Add(lblErr);
                dlg.Controls.Add(btnOk);
                dlg.Controls.Add(btnCancel);

                if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(validatedSpec))
                {
                    _customDnsSpec = validatedSpec;
                    int customIdx = UpsertCustomDnsOption(validatedAddr.ToString(), (ushort)validatedPort, validatedSpec);
                    RebuildTrayDnsSubmenu();
                    _cboDns.SelectedIndex = customIdx;
                    SavePreferences();
                    SyncTraySelectionMenus();
                    QueueLog(string.Format("[DNS] Özel DNS sunucusu ayarlandı: {0}", validatedSpec));
                }
            }
        }

        private int UpsertCustomDnsOption(string ip, ushort port, string spec)
        {
            DnsOption customOpt = new DnsOption(
                string.Format("Özel DNS ({0})", spec),
                ip,
                port,
                false,
                null,
                true);

            for (int i = 0; i < _cboDns.Items.Count; i++)
            {
                DnsOption existing = _cboDns.Items[i] as DnsOption;
                if (existing != null && existing.IsCustomSlot)
                {
                    _cboDns.Items[i] = customOpt;
                    return i;
                }
            }

            return _cboDns.Items.Add(customOpt);
        }

        private void OnConfigSelectionChanged(object sender, EventArgs e)
        {
            if (_isInitializing || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            if (sender == _cboDns && _sparkPing != null)
            {
                _sparkPing.Reset();
            }

            SavePreferences();
            SyncTraySelectionMenus();
            UpdateProfileTooltip();
            UpdateSniSubtitleLabel();
            SyncCompactViewLabels();

            if (_engine.IsRunning)
            {
                QueueLog("[BİLGİ] Profil/DNS değişikliği algılandı; motor yeniden başlatılıyor...");
                TryExportWarmDohCache();
                _engine.Stop();
                StartEngineInternal(false);
            }
            else
            {
                TriggerBackgroundCdnPing();
            }
        }

        private void OnEngineProtectionOptionChanged(object sender, EventArgs e)
        {
            if (_isInitializing || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            SavePreferences();
            if (_engine.IsRunning)
            {
                QueueLog("[BİLGİ] Ağ koruma seçeneği değiştirildi; motor yeniden başlatılıyor...");
                TryExportWarmDohCache();
                _engine.Stop();
                StartEngineInternal(false);
            }
        }

        private void OnMiniOverlayCheckedChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            bool wantShow = _chkMiniOverlay != null && _chkMiniOverlay.Checked;
            SetMiniOverlayVisible(wantShow);
            SavePreferences();
            SyncTraySelectionMenus();
        }

        private void SetMiniOverlayVisible(bool visible)
        {
            try
            {
                if (visible)
                {
                    if (_miniOverlay == null || _miniOverlay.IsDisposed)
                    {
                        _miniOverlay = new MiniOverlayForm(_dpiScale);
                    }
                    SyncMiniOverlay();
                    _miniOverlay.PositionTopRight();
                    if (!_miniOverlay.Visible)
                    {
                        _miniOverlay.Show();
                    }
                }
                else
                {
                    if (_miniOverlay != null && !_miniOverlay.IsDisposed)
                    {
                        _miniOverlay.Hide();
                    }
                }
            }
            catch
            {
            }
        }

        private void SyncMiniOverlay()
        {
            if (_miniOverlay == null || _miniOverlay.IsDisposed || !_miniOverlay.Visible)
            {
                return;
            }

            try
            {
                string regionText = (_lastRobloxServerInfo != null && _lastRobloxServerInfo.Found && !string.IsNullOrEmpty(_lastRobloxServerInfo.RegionName))
                    ? _lastRobloxServerInfo.RegionName
                    : L.T("overlay.ready", "Hazır");
                _miniOverlay.UpdateStatus(_visualRunning, LocalizePingDisplayText(_lastPingDisplayText), regionText);
            }
            catch
            {
            }
        }

        private void OnGameModeCheckedChanged(object sender, EventArgs e)
        {
            if (_chkGameModeAutoStop != null)
            {
                _chkGameModeAutoStop.Enabled = _chkGameMode.Checked;
            }

            if (_isInitializing)
            {
                return;
            }

            SavePreferences();
            _gameAutoStartCooldownUtc = DateTime.MinValue;
            _gameAbsentTicks = 0;

            if (_chkGameMode.Checked)
            {
                _gameDetectTimer.Start();
                QueueLog("[OYUN MODU] Roblox / Discord otomatik algılama etkinleştirildi (5 sn aralık).");
                CheckGameModeProcessAndStart();
            }
            else
            {
                _startedByGameMode = false;
                _gameDetectTimer.Stop();
                QueueLog("[OYUN MODU] Roblox / Discord otomatik algılama devre dışı bırakıldı.");
            }
        }

        private void GameDetectTimer_Tick(object sender, EventArgs e)
        {
            if (_isShuttingDown || _strategyRunning || !_chkGameMode.Checked)
            {
                _gameAbsentTicks = 0;
                return;
            }

            if (!_engine.IsRunning)
            {
                _gameAbsentTicks = 0;
                CheckGameModeProcessAndStart();
                return;
            }

            if (IsGameOrDiscordProcessRunning())
            {
                _gameAbsentTicks = 0;
                return;
            }

            if (_startedByGameMode && _chkGameModeAutoStop.Checked)
            {
                _gameAbsentTicks++;
                if (_gameAbsentTicks >= 3)
                {
                    _gameAbsentTicks = 0;
                    _startedByGameMode = false;
                    Interlocked.Increment(ref _reconnectProbeToken);
                    TryExportWarmDohCache();
                    _engine.Stop();
                    QueueLog("[OYUN MODU] Roblox ve Discord kapandı; motor otomatik durduruluyor.");
                    UpdateRunningVisualState(false);
                    TriggerBackgroundCdnPing();
                }
            }
            else
            {
                _gameAbsentTicks = 0;
            }
        }

        private void CheckGameModeProcessAndStart()
        {
            if (_isShuttingDown || _strategyRunning || _engine.IsRunning)
            {
                return;
            }

            if (DateTime.UtcNow < _gameAutoStartCooldownUtc)
            {
                return;
            }

            if (!IsGameOrDiscordProcessRunning())
            {
                return;
            }

            QueueLog("[OYUN MODU] Roblox/Discord işlemi algılandı; DPI motoru otomatik başlatılıyor...");
            StartEngineInternal(true);
            if (_engine.IsRunning)
            {
                _startedByGameMode = true;
                _gameAbsentTicks = 0;
                if (_notifyIcon != null && (!this.Visible || this.WindowState == FormWindowState.Minimized))
                {
                    _notifyIcon.ShowBalloonTip(
                        2500,
                        L.T("tray.tip.gamemode_title", "VeloDPI — Oyun Modu"),
                        L.T("tray.tip.gamemode_body", "Roblox/Discord algılandı; DPI motoru otomatik başlatıldı."),
                        ToolTipIcon.Info);
                }
            }
            else
            {
                _startedByGameMode = false;
                _gameAutoStartCooldownUtc = DateTime.UtcNow.AddSeconds(60);
            }
        }

        private static bool IsAnyProcessRunning(string[] names)
        {
            if (names == null)
            {
                return false;
            }
            for (int n = 0; n < names.Length; n++)
            {
                try
                {
                    Process[] procs = Process.GetProcessesByName(names[n]);
                    if (procs != null)
                    {
                        bool found = procs.Length > 0;
                        for (int i = 0; i < procs.Length; i++)
                        {
                            procs[i].Dispose();
                        }
                        if (found)
                        {
                            return true;
                        }
                    }
                }
                catch
                {
                }
            }
            return false;
        }

        private static bool IsRobloxProcessRunning()
        {
            return IsAnyProcessRunning(new string[] { "RobloxPlayerBeta", "RobloxStudioBeta" });
        }

        private static bool IsGameOrDiscordProcessRunning()
        {
            return IsAnyProcessRunning(new string[]
            {
                "RobloxPlayerBeta",
                "RobloxStudioBeta",
                "Discord",
                "DiscordPTB",
                "DiscordCanary"
            });
        }

        private static bool IsRobloxForegroundWindow()
        {
            try
            {
                IntPtr hwnd = GetForegroundWindow();
                if (hwnd == IntPtr.Zero)
                {
                    return false;
                }

                uint pid;
                GetWindowThreadProcessId(hwnd, out pid);
                if (pid == 0)
                {
                    return false;
                }

                using (Process proc = Process.GetProcessById((int)pid))
                {
                    string name = proc.ProcessName;
                    return string.Equals(name, "RobloxPlayerBeta", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(name, "RobloxStudioBeta", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                return false;
            }
        }

        private bool IsSilentGameModeSuppressed()
        {
            return _engine.IsRunning &&
                   !this.Focused &&
                   IsRobloxForegroundWindow();
        }

        private void ToggleEngine(bool silentOnError)
        {
            if (_strategyRunning || _isShuttingDown)
            {
                return;
            }
            _startedByGameMode = false;
            _gameAbsentTicks = 0;

            if (_engine.IsRunning)
            {
                Interlocked.Increment(ref _reconnectProbeToken);
                TryExportWarmDohCache();
                _engine.Stop();
                QueueLog("[MOTOR] WinDivert DPI motoru durduruldu.");
                UpdateRunningVisualState(false);
                TriggerBackgroundCdnPing();
            }
            else
            {
                StartEngineInternal(silentOnError);
            }
        }

        private void RestartEngineQuick()
        {
            if (_strategyRunning)
            {
                return;
            }

            if (_engine.IsRunning)
            {
                QueueLog("[MOTOR] Sistem tepsisinden hızlı yeniden başlatılıyor...");
                Interlocked.Increment(ref _reconnectProbeToken);
                TryExportWarmDohCache();
                _engine.Stop();
                NetworkTools.FlushDnsCacheFast();
                _engine.ClearDohCache();
                StartEngineInternal(true);
            }
            else
            {
                _startedByGameMode = false;
                _gameAbsentTicks = 0;
                QueueLog("[MOTOR] Sistem tepsisinden motor başlatılıyor...");
                StartEngineInternal(true);
            }
        }

        private void StartEngineInternal(bool silentOnError)
        {
            DpiMode mode = GetSelectedMode();
            DnsOption dnsOpt = GetSelectedDnsOption();
            string dnsIp = dnsOpt != null ? dnsOpt.Ip : "1.1.1.1";
            ushort dnsPort = dnsOpt != null ? dnsOpt.Port : (ushort)53;
            bool useDoh = dnsOpt != null && dnsOpt.UseDohProxy;
            string dohUrl = dnsOpt != null && !string.IsNullOrEmpty(dnsOpt.DohEndpointUrl)
                ? dnsOpt.DohEndpointUrl
                : "https://1.1.1.1/dns-query";
            string dnsDisplay = GetSelectedDnsDisplayShort();

            ScopeOption scopeOpt = GetSelectedScopeOption();
            string scopeId = scopeOpt.Id;
            bool isAllTraffic = string.Equals(scopeId, "all_traffic", StringComparison.OrdinalIgnoreCase);

            DpiEngineConfig cfg = new DpiEngineConfig();
            cfg.Mode = mode;
            cfg.DnsIpv4 = dnsIp;
            cfg.DnsPort = dnsPort;
            cfg.BlacklistFilePath = _blacklistPath;
            cfg.InlineDomainList = null;
            cfg.ExcludeListFilePath = _whitelistPath;
            cfg.PrewarmDnsOnStart = true;
            cfg.BlockIpv6Dns = true;
            cfg.EnableDiscordRtcFix = true;
            cfg.EnableDiscordMultiDesync = true;
            cfg.SplitAtMidSni = true;
            cfg.RandomizeSniSplit = true;
            cfg.DynamicFakeTls = true;
            cfg.EnableWhitelist = _chkEnableWhitelist.Checked;
            cfg.BlockQuicInitial = _chkBlockQuic.Checked;
            cfg.UseDohProxy = useDoh;
            cfg.DohEndpointUrl = DpiEngine.NormalizeDohEndpointUrl(dohUrl);
            cfg.EnableDohFailover = true;
            cfg.OnlyListedDomains = !isAllTraffic;
            SyncOptionsFromCustomCheckboxes();
            cfg.CustomOptions = _customBypassOptions.Clone();

            if (string.Equals(scopeId, "roblox_only", StringComparison.OrdinalIgnoreCase))
            {
                cfg.InlineDomainList = DefaultRobloxDomains;
            }
            else if (string.Equals(scopeId, "discord_only", StringComparison.OrdinalIgnoreCase))
            {
                cfg.InlineDomainList = DefaultDiscordDomains;
            }
            else if (string.Equals(scopeId, "roblox_discord", StringComparison.OrdinalIgnoreCase))
            {
                List<string> both = new List<string>(DefaultRobloxDomains.Length + DefaultDiscordDomains.Length);
                both.AddRange(DefaultRobloxDomains);
                both.AddRange(DefaultDiscordDomains);
                cfg.InlineDomainList = both.ToArray();
            }
            else if (scopeOpt.Pack != null && !string.IsNullOrEmpty(scopeOpt.Pack.FilePath))
            {
                cfg.BlacklistFilePath = scopeOpt.Pack.FilePath;
            }
            else if (string.Equals(scopeId, "custom_list", StringComparison.OrdinalIgnoreCase))
            {
                if (!File.Exists(_blacklistPath))
                {
                    string missingMsg = L.F("dlg.engine.missing_list_fmt", RelativeBlacklistDisplay);
                    QueueLog("[HATA] " + missingMsg);
                    if (!silentOnError)
                    {
                        MessageBox.Show(missingMsg, "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    UpdateRunningVisualState(false);
                    return;
                }
                cfg.BlacklistFilePath = _blacklistPath;
            }

            if (cfg.UseDohProxy)
            {
                _dohUsedInSession = true;
                TryImportWarmDohCache();
            }

            SyncEnginePacketLogSuppression();
            _engine.BlockNonEuRobloxServers = _chkBlockNonEuRoblox != null && _chkBlockNonEuRoblox.Checked;

            string errorMessage;
            bool ok = _engine.Start(cfg, out errorMessage);
            if (!ok)
            {
                string errText = SanitizeText(string.IsNullOrEmpty(errorMessage) ? L.T("dlg.engine.unknown_err", "Bilinmeyen başlatma hatası.") : errorMessage);
                QueueLog("[HATA] Motor başlatılamadı: " + errText);
                UpdateRunningVisualState(false);

                if (silentOnError)
                {
                    if (_notifyIcon != null)
                    {
                        _notifyIcon.ShowBalloonTip(4000, L.T("tray.tip.start_err_title", "VeloDPI — Başlatma Hatası"), errText, ToolTipIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show(
                        L.F("dlg.engine.start_err_fmt", errText),
                        L.T("dlg.engine_error_title", "VeloDPI — Hata"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                return;
            }

            SaveCurrentProfileToNetworkMemory();

            _prevSnapshotUtc = DateTime.UtcNow;
            _prevTotalBytes = 0;
            _prevTotalPackets = 0;
            _lastThroughputText = "0.0 KB/s • 0 pkt/s";

            QueueLog(string.Format(
                "[AKTİF] Motor başlatıldı. Profil: {0} | Kapsam: {1} | DNS: {2} | Mid-SNI: Açık (Dinamik: {3}) | Sahte-TLS: {4} | Whitelist: {5} | IPv6: {6} | RTC: {7} | QUIC Drop: {8} | DoH: {9}",
                _cboProfile.Text,
                scopeOpt.DisplayName,
                dnsDisplay,
                cfg.RandomizeSniSplit ? "Açık" : "Kapalı",
                cfg.DynamicFakeTls ? "Dinamik" : "Sabit",
                cfg.EnableWhitelist ? "Açık" : "Kapalı",
                cfg.BlockIpv6Dns ? "Açık" : "Kapalı",
                cfg.EnableDiscordRtcFix ? "2x-Desync" : "Kapalı",
                cfg.BlockQuicInitial ? "Açık" : "Kapalı",
                cfg.UseDohProxy ? "Açık" : "Kapalı"));
            UpdateRunningVisualState(true);
            RefreshTelemetryNow(true);
            TriggerBackgroundCdnPing();
        }

        private void TryImportWarmDohCache()
        {
            try
            {
                if (string.IsNullOrEmpty(_dohCachePath) || !File.Exists(_dohCachePath))
                {
                    return;
                }

                string[] rawLines = File.ReadAllLines(_dohCachePath, Encoding.UTF8);
                if (rawLines == null || rawLines.Length == 0)
                {
                    return;
                }

                List<string> toImport = new List<string>(32);
                for (int i = 0; i < rawLines.Length && toImport.Count < 32; i++)
                {
                    string line = rawLines[i] != null ? rawLines[i].Trim() : string.Empty;
                    if (!string.IsNullOrEmpty(line))
                    {
                        toImport.Add(line);
                    }
                }

                if (toImport.Count > 0)
                {
                    int imported = _engine.ImportDohCacheEntries(toImport, 120);
                    if (imported > 0)
                    {
                        QueueLog(string.Format("[DOH] Sıcak DoH önbelleğinden {0} kayıt yüklendi.", imported));
                    }
                }
            }
            catch
            {
            }
        }

        private void TryExportWarmDohCache()
        {
            try
            {
                List<string> entries = _engine.ExportDohCacheEntries(32);
                bool hasEntries = entries != null && entries.Count > 0;
                if (!hasEntries && !_dohUsedInSession)
                {
                    return;
                }

                if (hasEntries)
                {
                    File.WriteAllLines(_dohCachePath, entries.ToArray(), new UTF8Encoding(false));
                }
                else if (File.Exists(_dohCachePath))
                {
                    File.WriteAllText(_dohCachePath, string.Empty, new UTF8Encoding(false));
                }
            }
            catch
            {
            }
        }

        private static string SafeGetNetworkFingerprint()
        {
            try
            {
                string fp = NetworkTools.GetActiveNetworkFingerprint();
                return string.IsNullOrEmpty(fp) ? "DEFAULT" : fp;
            }
            catch
            {
                return "DEFAULT";
            }
        }

        private void SaveCurrentProfileToNetworkMemory()
        {
            try
            {
                string fp = SafeGetNetworkFingerprint();
                _currentNetFingerprint = fp;
                if (string.IsNullOrEmpty(fp))
                {
                    return;
                }

                DnsOption dnsOpt = GetSelectedDnsOption();
                NetworkProfileEntry entry = new NetworkProfileEntry();
                entry.Mode = GetSelectedMode();
                entry.DnsEndpoint = dnsOpt != null ? dnsOpt.EndpointString : "1.1.1.1";
                entry.UseDohProxy = dnsOpt != null && dnsOpt.UseDohProxy;
                entry.DohUrl = dnsOpt != null && !string.IsNullOrEmpty(dnsOpt.DohEndpointUrl) ? dnsOpt.DohEndpointUrl : string.Empty;
                entry.BlockQuicInitial = _chkBlockQuic != null && _chkBlockQuic.Checked;
                entry.UpdatedUtc = DateTime.UtcNow;

                _networkProfiles[fp] = entry;
                TrimNetworkProfilesIfNeeded();
                SaveSettingsJson();
            }
            catch
            {
            }
        }

        private void TrimNetworkProfilesIfNeeded()
        {
            while (_networkProfiles.Count > MaxNetworkProfiles)
            {
                string oldestKey = null;
                DateTime oldestTime = DateTime.MaxValue;
                foreach (KeyValuePair<string, NetworkProfileEntry> kv in _networkProfiles)
                {
                    if (kv.Value == null || kv.Value.UpdatedUtc < oldestTime)
                    {
                        oldestTime = kv.Value != null ? kv.Value.UpdatedUtc : DateTime.MinValue;
                        oldestKey = kv.Key;
                    }
                }

                if (oldestKey == null)
                {
                    break;
                }
                _networkProfiles.Remove(oldestKey);
            }
        }

        private void ApplyNetworkProfileEntry(NetworkProfileEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            _isInitializing = true;
            try
            {
                int profIdx = FindProfileComboIndex(entry.Mode);
                if (profIdx >= 0)
                {
                    _cboProfile.SelectedIndex = profIdx;
                }

                int dnsIdx = SelectDnsOptionFromStrategy(entry.DnsEndpoint, entry.UseDohProxy, entry.DohUrl);
                if (dnsIdx >= 0)
                {
                    _cboDns.SelectedIndex = dnsIdx;
                }

                if (_chkBlockQuic != null)
                {
                    _chkBlockQuic.Checked = entry.BlockQuicInitial;
                }
            }
            finally
            {
                _isInitializing = false;
            }

            SavePreferences();
            RebuildTrayDnsSubmenu();
            SyncTraySelectionMenus();
            UpdateSniSubtitleLabel();
            SyncCompactViewLabels();
        }

        private void ApplyIspPreset(IspPreset preset)
        {
            if (preset == null || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            _isInitializing = true;
            try
            {
                int profIdx = FindProfileComboIndex(preset.Mode);
                if (profIdx >= 0)
                {
                    _cboProfile.SelectedIndex = profIdx;
                }

                int dnsIdx = SelectDnsOptionFromStrategy(preset.DnsServer, preset.UseDoH, preset.DoHUrl);
                if (dnsIdx >= 0)
                {
                    _cboDns.SelectedIndex = dnsIdx;
                }

                if (_chkBlockQuic != null)
                {
                    _chkBlockQuic.Checked = preset.BlockQuic;
                }
            }
            finally
            {
                _isInitializing = false;
            }

            SavePreferences();
            RebuildTrayDnsSubmenu();
            SyncTraySelectionMenus();
            UpdateProfileTooltip();
            UpdateSniSubtitleLabel();
            SyncCompactViewLabels();
            PlayFeedbackSound();

            string desc = preset.GetDescription(L.CurrentLanguage);
            QueueLog(string.Format("[ISS] {0}: {1} — {2}", L.T("isp.applied", "ISS profili uygulandı"), preset.Name, desc));

            if (_engine.IsRunning)
            {
                QueueLog("[ISS] Yeni ISS ayarları uygulanıyor; motor yeniden başlatılıyor...");
                TryExportWarmDohCache();
                _engine.Stop();
                StartEngineInternal(false);
            }
        }

        private void ToggleLanguage()
        {
            string nextLang = string.Equals(L.CurrentLanguage, "en", StringComparison.OrdinalIgnoreCase) ? "tr" : "en";
            L.SetLanguage(nextLang);
            ApplyLocalization();
            SavePreferences();
            QueueLog(string.Equals(nextLang, "en", StringComparison.OrdinalIgnoreCase)
                ? "[LANG] Interface language switched to English (EN)."
                : "[DİL] Arayüz dili Türkçe (TR) olarak değiştirildi.");
        }

        private void ResizeActionButtonText(Button btn, string text, int minLogicalWidth)
        {
            if (btn == null)
            {
                return;
            }
            btn.Text = text;
            btn.Width = MeasureButtonWidth(text, btn.Font, minLogicalWidth, 22);
        }

        private void ApplyLocalization()
        {
            this.Text = L.F("app.window_title_fmt", AppVersion);

            if (_lblHeaderTitle != null)
            {
                _lblHeaderTitle.Text = L.T("header.title", "VeloDPI");
                if (_lblVersionPill != null)
                {
                    _lblVersionPill.Location = new Point(_lblHeaderTitle.Left + _lblHeaderTitle.PreferredWidth + Dpi(8), Dpi(24));
                }
            }
            if (_lblHeaderProfile != null)
            {
                _lblHeaderProfile.Text = L.T("header.profile_short", "Profil");
            }
            if (_lblHeaderScope != null)
            {
                _lblHeaderScope.Text = L.T("header.scope_short", "Kapsam / Liste");
            }
            if (_lblHeaderDns != null)
            {
                _lblHeaderDns.Text = L.T("header.dns_short", "DNS");
            }
            if (_cboProfile != null)
            {
                _cboProfile.Invalidate();
            }
            if (_cboScope != null)
            {
                _cboScope.Invalidate();
            }
            if (_cboDns != null)
            {
                _cboDns.Invalidate();
            }
            if (_btnCustomDns != null)
            {
                _btnCustomDns.Text = L.T("header.custom_dns_btn", "Özel...");
            }
            if (_btnLangToggle != null)
            {
                _btnLangToggle.Text = L.T("header.lang_toggle", "TR | EN");
            }
            if (_btnCompactToggle != null)
            {
                _btnCompactToggle.Text = L.T("btn.compact_mode", "◱ Basit Mod");
            }
            if (_btnCompactAdvanced != null)
            {
                _btnCompactAdvanced.Text = L.T("btn.advanced", "◰ Gelişmiş");
            }
            if (_btnExitApp != null)
            {
                _btnExitApp.Text = L.T("btn.background", "Arka Plan");
            }
            if (_btnCompactExit != null)
            {
                _btnCompactExit.Text = L.T("btn.tray", "Tepsi");
            }
            if (_btnQuickWizard != null && !_strategyRunning)
            {
                _btnQuickWizard.Text = L.T("btn.wizard_compact", "✨ En Hafif Ayarı Bul");
            }
            if (_btnCompactWizard != null && !_strategyRunning)
            {
                _btnCompactWizard.Text = L.T("btn.wizard_compact", "✨ En Hafif Ayarı Bul");
            }
            if (_lblCompactHint != null)
            {
                _lblCompactHint.Text = L.T("compact.hint", "Ctrl+Shift+D: Motoru Aç/Kapat  •  Ctrl+Shift+O: Mini Çubuk");
            }

            // Sidebar Navigation
            if (_btnTabLog != null && _btnTabBenchmark != null && _btnTabSettings != null && _btnTabDiagnostics != null)
            {
                _btnTabLog.Text = L.T("nav.overview", "⌂   Genel Bakış");
                _btnTabBenchmark.Text = L.T("nav.speedtest", "⚡  Hız Testi");
                _btnTabSettings.Text = L.T("nav.settings", "⚙   Ayarlar & Siteler");
                _btnTabDiagnostics.Text = L.T("nav.diagnostics", "🔧  Kurulum & Tanı");
            }

            // Page 0 Telemetry & Log Toolbar
            if (_lblCardPingTitle != null)
            {
                _lblCardPingTitle.Text = L.T("telemetry.ping_title", "Anlık Ping");
            }
            if (_lblPingValue != null)
            {
                _lblPingValue.Text = LocalizePingDisplayText(_lastPingDisplayText);
            }
            if (_lblCardServerTitle != null)
            {
                _lblCardServerTitle.Text = L.T("telemetry.server_title", "Oyun Sunucusu");
            }
            if (_lblSniValue != null &&
                (_lblSniValue.Text == "Bekleniyor..." || _lblSniValue.Text == "Waiting..."))
            {
                _lblSniValue.Text = L.T("status.waiting", "Bekleniyor...");
            }
            if (_lblCardProtectTitle != null)
            {
                _lblCardProtectTitle.Text = L.T("telemetry.protect_title", "Koruma");
            }
            if (_lblTlsValue != null)
            {
                bool wlOn = _chkEnableWhitelist == null || _chkEnableWhitelist.Checked;
                _lblTlsValue.Text = wlOn
                    ? L.T("telemetry.protect_exempt", "Banka & Anti-Cheat Muaf")
                    : L.T("telemetry.protect_active", "Koruma Aktif");
            }
            if (_btnClearLog != null)
            {
                _btnClearLog.Text = L.T("log.clear_short", "Temizle");
            }
            if (_btnFlushPrewarm != null)
            {
                _btnFlushPrewarm.Text = _dnsActionRunning
                    ? L.T("log.flushing_short", "Yenileniyor...")
                    : L.T("log.flush_short", "Önbelleği Yenile");
            }

            // Page 1: Speed Test
            if (_btnRunBenchmark != null)
            {
                ResizeActionButtonText(
                    _btnRunBenchmark,
                    _benchmarkRunning ? L.T("bench.running_btn") : L.T("bench.start_btn"),
                    154);
            }
            if (_btnAutoTune != null)
            {
                ResizeActionButtonText(
                    _btnAutoTune,
                    _autoTuneRunning ? L.T("bench.autotune_running_btn") : L.T("bench.autotune_btn"),
                    162);
            }
            if (_lblBenchmarkSummary != null && !_benchmarkRunning && !_autoTuneRunning && (_dgvBenchmark == null || _dgvBenchmark.Rows.Count == 0))
            {
                _lblBenchmarkSummary.Text = L.T("bench.summary_idle");
            }
            if (_dgvBenchmark != null && _dgvBenchmark.Columns.Count >= 8)
            {
                _dgvBenchmark.Columns[0].HeaderText = L.T("bench.col.provider");
                _dgvBenchmark.Columns[1].HeaderText = L.T("bench.col.server");
                _dgvBenchmark.Columns[2].HeaderText = L.T("bench.col.domain");
                _dgvBenchmark.Columns[3].HeaderText = L.T("bench.col.resolved_ip");
                _dgvBenchmark.Columns[4].HeaderText = L.T("bench.col.dns_ms");
                _dgvBenchmark.Columns[5].HeaderText = L.T("bench.col.ping");
                _dgvBenchmark.Columns[6].HeaderText = L.T("bench.col.jitter");
                _dgvBenchmark.Columns[7].HeaderText = L.T("bench.col.status");
            }
            LayoutBenchmarkToolbar();

            // Page 2: Settings & Domain Editor
            if (_lblSettingsHeader != null) _lblSettingsHeader.Text = L.T("settings.header");
            if (_chkAutoStart != null) _chkAutoStart.Text = L.T("settings.chk.autostart");
            if (_chkGameMode != null) _chkGameMode.Text = L.T("settings.chk.gamemode");
            if (_chkGameModeAutoStop != null) _chkGameModeAutoStop.Text = L.T("settings.chk.gamemode_stop");
            if (_chkMiniOverlay != null) _chkMiniOverlay.Text = L.T("settings.chk.overlay");
            if (_chkEnableWhitelist != null) _chkEnableWhitelist.Text = L.T("settings.chk.whitelist");
            if (_chkBlockQuic != null) _chkBlockQuic.Text = L.T("settings.chk.quic");
            if (_chkAutoHeal != null) _chkAutoHeal.Text = L.T("settings.chk.autoheal");
            if (_chkSoundFeedback != null) _chkSoundFeedback.Text = L.T("settings.chk.sound");
            if (_chkBlockNonEuRoblox != null) _chkBlockNonEuRoblox.Text = L.T("region.lock_checkbox");
            if (_btnSubTabGeneral != null) ResizeActionButtonText(_btnSubTabGeneral, L.T("settings.subtab.general"), 224);
            if (_btnSubTabCustom != null)
            {
                ResizeActionButtonText(_btnSubTabCustom, L.T("settings.subtab.custom"), 236);
                if (_btnSubTabGeneral != null)
                {
                    _btnSubTabCustom.Location = new Point(_btnSubTabGeneral.Right + Dpi(8), 0);
                }
            }
            if (_lblCustomHeader != null) _lblCustomHeader.Text = L.T("custom.header");
            if (_lblCustomSub != null) _lblCustomSub.Text = L.T("custom.sub");
            if (_lblCustomCopy != null) _lblCustomCopy.Text = L.T("custom.copy_label");
            if (_btnCopyPure != null) ResizeActionButtonText(_btnCopyPure, L.T("custom.copy.pure"), 94);
            if (_btnCopyBalanced != null) ResizeActionButtonText(_btnCopyBalanced, L.T("custom.copy.balanced"), 98);
            if (_btnCopyClassic != null) ResizeActionButtonText(_btnCopyClassic, L.T("custom.copy.classic"), 66);
            if (_btnCopyBadSeq != null) ResizeActionButtonText(_btnCopyBadSeq, L.T("custom.copy.badseq"), 78);
            if (_btnActivateCustom != null) ResizeActionButtonText(_btnActivateCustom, L.T("custom.activate_btn"), 134);
            if (_lblCustGrpTls != null) _lblCustGrpTls.Text = L.T("custom.grp.tls");
            if (_lblCustGrpFake != null) _lblCustGrpFake.Text = L.T("custom.grp.fake");
            if (_lblCustGrpHttp != null) _lblCustGrpHttp.Text = L.T("custom.grp.http");
            if (_lblCustGrpProto != null) _lblCustGrpProto.Text = L.T("custom.grp.proto");
            if (_chkCustTlsFrag != null) _chkCustTlsFrag.Text = L.T("custom.chk.tls_frag");
            if (_chkCustTls3Way != null) _chkCustTls3Way.Text = L.T("custom.chk.tls_3way");
            if (_chkCustReverseOrder != null) _chkCustReverseOrder.Text = L.T("custom.chk.reverse");
            if (_chkCustMidSni != null) _chkCustMidSni.Text = L.T("custom.chk.mid_sni");
            if (_chkCustRandomSni != null) _chkCustRandomSni.Text = L.T("custom.chk.rand_sni");
            if (_chkCustFakeAutoTtl != null) _chkCustFakeAutoTtl.Text = L.T("custom.chk.fake_autottl");
            if (_chkCustFakeFixedTtl5 != null) _chkCustFakeFixedTtl5.Text = L.T("custom.chk.fake_ttl5");
            if (_chkCustFakeBadSeq != null) _chkCustFakeBadSeq.Text = L.T("custom.chk.fake_badseq");
            if (_chkCustFakeWrongChksum != null) _chkCustFakeWrongChksum.Text = L.T("custom.chk.fake_chksum");
            if (_chkCustFakeDynamicTls != null) _chkCustFakeDynamicTls.Text = L.T("custom.chk.fake_dynamic");
            if (_chkCustFakeBurst2x != null) _chkCustFakeBurst2x.Text = L.T("custom.chk.fake_burst2x");
            if (_chkCustHttpHostTamper != null) _chkCustHttpHostTamper.Text = L.T("custom.chk.http_host");
            if (_chkCustHttpFrag != null) _chkCustHttpFrag.Text = L.T("custom.chk.http_frag");
            if (_chkCustBlockPassiveDpi != null) _chkCustBlockPassiveDpi.Text = L.T("custom.chk.passive_dpi");
            if (_chkCustBlockQuic != null) _chkCustBlockQuic.Text = L.T("custom.chk.quic");
            if (_chkCustDiscordRtc != null) _chkCustDiscordRtc.Text = L.T("custom.chk.discord_rtc");
            if (_chkCustDiscordMulti != null) _chkCustDiscordMulti.Text = L.T("custom.chk.discord_multi");
            if (_chkCustBlockIpv6 != null) _chkCustBlockIpv6.Text = L.T("custom.chk.ipv6_dns");
            if (_lblCountryPack != null) _lblCountryPack.Text = L.T("country.label");
            if (_btnLoadCountryPack != null) ResizeActionButtonText(_btnLoadCountryPack, L.T("country.load_btn"), 96);
            if (_btnOpenCountriesFolder != null) ResizeActionButtonText(_btnOpenCountriesFolder, L.T("country.folder_btn"), 90);
            RefreshCountryPacksDropdown();
            if (_lblIspPreset != null) _lblIspPreset.Text = L.T("isp.label");
            if (_btnApplyIspPreset != null) ResizeActionButtonText(_btnApplyIspPreset, L.T("isp.apply"), 90);
            if (_lblAutoNote != null) _lblAutoNote.Text = L.T("settings.auto_note");

            RefreshLatencyTweaksButton();
            ResizeActionButtonText(_btnDefenderGuide, L.T("settings.btn.defender_guide"), 162);
            ResizeActionButtonText(_btnExportProfile, L.T("settings.btn.backup_export"), 124);
            ResizeActionButtonText(_btnImportProfile, L.T("settings.btn.backup_import"), 124);

            ResizeActionButtonText(_btnEditBlacklist, L.T("domains.btn.blacklist"), 122);
            ResizeActionButtonText(_btnEditWhitelist, L.T("domains.btn.whitelist"), 164);
            ResizeActionButtonText(_btnSaveList, L.T("domains.btn.save"), 120);
            ResizeActionButtonText(_btnReloadList, L.T("domains.btn.reload"), 80);
            if (_lblPresets != null) _lblPresets.Text = L.T("domains.presets_label");
            ResizeActionButtonText(_btnPresetRobloxDiscord, L.T("domains.preset.both"), 102);
            ResizeActionButtonText(_btnPresetRobloxOnly, L.T("domains.preset.roblox"), 96);
            ResizeActionButtonText(_btnPresetDiscordOnly, L.T("domains.preset.discord"), 98);
            ResizeActionButtonText(_btnPresetTurkiyeGenel, L.T("domains.preset.tr_general"), 94);
            if (_lblPresetHint != null) _lblPresetHint.Text = L.T("domains.preset_hint");
            if (_lblWhitelistInfo != null) _lblWhitelistInfo.Text = L.T("domains.whitelist_info");
            ResizeActionButtonText(_btnQuickAddDomain, L.T("domains.btn.quick_add"), 92);
            if (_lblSearchDomain != null) _lblSearchDomain.Text = L.T("domains.search_label");
            if (_txtDomainList != null)
            {
                UpdateDomainCountLabel();
                UpdateDomainSearchMatches(false);
            }
            LayoutSettingsCardControls();
            LayoutEditorToolbars();

            // Page 3: Setup & Diagnostics
            if (!_diagRunning)
            {
                ResizeActionButtonText(_btnRunDiagnostics, L.T("diag.btn.check"), 148);
                ResizeActionButtonText(_btnRunRegionPing, L.T("diag.btn.region_ping"), 142);
            }
            if (!_strategyRunning)
            {
                ResizeActionButtonText(_btnStrategyFinder, L.T("diag.btn.wizard"), 162);
            }
            ResizeActionButtonText(_btnServerHistory, L.T("diag.btn.history"), 166);
            ResizeActionButtonText(_btnExportReport, L.T("diag.btn.export_report"), 162);
            if (_btnCheckUpdate != null && !_updateCheckRunning)
            {
                ResizeActionButtonText(_btnCheckUpdate, "🔄 " + L.T("update.check_btn"), 158);
            }
            if (_chkStopOnFirstPass != null)
            {
                _chkStopOnFirstPass.Text = L.T("diag.chk.stop_first");
            }
            if (_lblDiagnosticsSummary != null && !_diagRunning && !_strategyRunning && (_dgvDiagnostics == null || _dgvDiagnostics.Rows.Count == 0))
            {
                _lblDiagnosticsSummary.Text = L.T("diag.summary_idle");
            }
            if (_dgvDiagnostics != null)
            {
                if (_activeDiagGridMode == 0 && _dgvDiagnostics.Columns.Count >= 4)
                {
                    _dgvDiagnostics.Columns[0].HeaderText = L.T("diag.col.check");
                    _dgvDiagnostics.Columns[1].HeaderText = L.T("diag.col.status");
                    _dgvDiagnostics.Columns[2].HeaderText = L.T("diag.col.details");
                    _dgvDiagnostics.Columns[3].HeaderText = L.T("diag.col.rec");
                }
                else if (_activeDiagGridMode == 1 && _dgvDiagnostics.Columns.Count >= 6)
                {
                    _dgvDiagnostics.Columns[0].HeaderText = L.T("region.col.target");
                    _dgvDiagnostics.Columns[1].HeaderText = L.T("region.col.host");
                    _dgvDiagnostics.Columns[2].HeaderText = L.T("region.col.ip");
                    _dgvDiagnostics.Columns[3].HeaderText = L.T("region.col.ping");
                    _dgvDiagnostics.Columns[4].HeaderText = L.T("region.col.jitter");
                    _dgvDiagnostics.Columns[5].HeaderText = L.T("region.col.status");
                }
                else if (_activeDiagGridMode == 2 && _dgvDiagnostics.Columns.Count >= 6)
                {
                    _dgvDiagnostics.Columns[0].HeaderText = L.T("wizard.col.tier");
                    _dgvDiagnostics.Columns[1].HeaderText = L.T("wizard.col.impact");
                    _dgvDiagnostics.Columns[2].HeaderText = L.T("wizard.col.dns");
                    _dgvDiagnostics.Columns[3].HeaderText = L.T("wizard.col.pass");
                    _dgvDiagnostics.Columns[4].HeaderText = L.T("wizard.col.rtt");
                    _dgvDiagnostics.Columns[5].HeaderText = L.T("wizard.col.result");
                }
                else if (_activeDiagGridMode == 3 && _dgvDiagnostics.Columns.Count >= 5)
                {
                    _dgvDiagnostics.Columns[0].HeaderText = L.T("hist.col.time");
                    _dgvDiagnostics.Columns[1].HeaderText = L.T("hist.col.endpoint");
                    _dgvDiagnostics.Columns[2].HeaderText = L.T("hist.col.region");
                    _dgvDiagnostics.Columns[3].HeaderText = L.T("hist.col.ping");
                    _dgvDiagnostics.Columns[4].HeaderText = L.T("hist.col.status");
                }
            }

            // System Tray Menu
            if (_trayShowItem != null) _trayShowItem.Text = EscapeMenuText(L.T("tray.show"));
            if (_trayRestartItem != null) _trayRestartItem.Text = EscapeMenuText(L.T("tray.restart"));
            if (_trayWizardItem != null) _trayWizardItem.Text = EscapeMenuText(L.T("tray.wizard"));
            if (_trayOverlayItem != null) _trayOverlayItem.Text = EscapeMenuText(L.T("tray.overlay"));
            if (_trayProfileMenu != null) _trayProfileMenu.Text = EscapeMenuText(L.T("tray.profile_menu"));
            if (_trayDnsMenu != null) _trayDnsMenu.Text = EscapeMenuText(L.T("tray.dns_menu"));
            if (_trayFlushDnsItem != null) _trayFlushDnsItem.Text = EscapeMenuText(L.T("tray.flush_dns"));
            if (_trayUpdateItem != null) _trayUpdateItem.Text = EscapeMenuText(L.T("tray.check_update"));
            if (_trayExitItem != null) _trayExitItem.Text = EscapeMenuText(L.T("tray.exit"));
            RebuildTrayProfileSubmenu();
            RebuildTrayDnsSubmenu();
            SyncTraySelectionMenus();

            ApplyTooltips();
            UpdateProfileTooltip();
            UpdateSniSubtitleLabel();
            UpdateRunningVisualState(_visualRunning);
            RefreshTelemetryNow(false);
        }

        private void UpdateRunningVisualState(bool isRunning)
        {
            _visualRunning = isRunning;
            UpdateTrayStatusIcon(isRunning);

            if (_statusRing != null)
            {
                _statusRing.IsActive = isRunning;
            }

            if (isRunning)
            {
                _lblStatusBadge.Text = L.T("status.active_full", "●  AKTİF • Koruma Devrede");
                _lblStatusBadge.ForeColor = ThemeEmeraldBright;
                _statusBadgePanel.Invalidate();

                _btnStartStop.Text = L.T("btn.stop_connection", "BAĞLANTIYI DURDUR");
                _btnStartStop.BackColor = ThemeRed;
                _btnStartStop.Invalidate();

                if (_lblCompactStatus != null)
                {
                    _lblCompactStatus.Text = L.T("status.running_compact", "●  AKTİF");
                    _lblCompactStatus.ForeColor = ThemeEmeraldBright;
                }
                if (_compactBadgePanel != null)
                {
                    _compactBadgePanel.Invalidate();
                }
                if (_btnCompactStartStop != null)
                {
                    _btnCompactStartStop.Text = L.T("btn.stop", "MOTORU DURDUR");
                    _btnCompactStartStop.BackColor = ThemeRed;
                }

                if (_trayToggleItem != null)
                {
                    _trayToggleItem.Text = EscapeMenuText(L.T("tray.stop", "Motoru Durdur"));
                }
                if (_notifyIcon != null)
                {
                    _notifyIcon.Text = L.T("tray.notify_active", "VeloDPI — Aktif");
                }
            }
            else
            {
                _prevSnapshotUtc = DateTime.MinValue;
                _prevTotalBytes = 0;
                _prevTotalPackets = 0;
                _lastThroughputText = "0.0 KB/s • 0 pkt/s";

                _lblStatusBadge.Text = L.T("status.stopped", "●  KAPALI");
                _lblStatusBadge.ForeColor = ThemeRed;
                _statusBadgePanel.Invalidate();

                _btnStartStop.Text = L.T("btn.start", "MOTORU BAŞLAT");
                _btnStartStop.BackColor = ThemeEmerald;
                _btnStartStop.Invalidate();
                _lblUptime.Text = L.T("status.stopped_label", "Durum: Kapalı");

                if (_lblCompactStatus != null)
                {
                    _lblCompactStatus.Text = L.T("status.stopped", "●  KAPALI");
                    _lblCompactStatus.ForeColor = ThemeRed;
                }
                if (_compactBadgePanel != null)
                {
                    _compactBadgePanel.Invalidate();
                }
                if (_btnCompactStartStop != null)
                {
                    _btnCompactStartStop.Text = L.T("btn.start", "MOTORU BAŞLAT");
                    _btnCompactStartStop.BackColor = ThemeEmerald;
                }

                if (_trayToggleItem != null)
                {
                    _trayToggleItem.Text = EscapeMenuText(L.T("tray.start", "Motoru Başlat"));
                }
                if (_notifyIcon != null)
                {
                    _notifyIcon.Text = L.T("tray.notify_stopped", "VeloDPI — Kapalı");
                }
            }

            SyncCompactViewLabels();
            SyncMiniOverlay();
        }

        private void StatusBadge_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color bgColor = _visualRunning ? ThemeEmeraldBg : ThemeRedBg;
            Color borderColor = _visualRunning ? Color.FromArgb(40, 110, 86) : Color.FromArgb(110, 40, 48);
            RectangleF rect = new RectangleF(0.5f, 0.5f, _statusBadgePanel.Width - 1.5f, _statusBadgePanel.Height - 1.5f);
            float radius = (_statusBadgePanel.Height - 2) / 2.0f;
            using (GraphicsPath path = CreateRoundedRectPath(rect, radius))
            using (SolidBrush bg = new SolidBrush(bgColor))
            using (Pen p = new Pen(borderColor, 1))
            {
                e.Graphics.FillPath(bg, path);
                e.Graphics.DrawPath(p, path);
            }
        }

        private void Engine_OnLog(string message)
        {
            QueueLog(message);
        }

        private void Engine_OnSniDetected(string sniDomain)
        {
            // Snapshot polling updates the SNI card at 500ms without flooding UI thread
        }

        private void QueueLog(string message)
        {
            if (string.IsNullOrEmpty(message) || _logQueue.Count >= 800)
            {
                return;
            }

            string clean = SanitizeText(message);
            string formatted;
            if (clean.Length >= 10 && clean[0] == '[' && char.IsDigit(clean[1]))
            {
                formatted = clean;
            }
            else
            {
                formatted = string.Format("[{0:HH:mm:ss}] {1}", DateTime.Now, clean);
            }

            if (_logQueue.Count < 800)
            {
                _logQueue.Enqueue(formatted);
            }
        }

        private static Regex BuildBaseDirRegex()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                if (!string.IsNullOrEmpty(baseDir))
                {
                    string trimmedBase = baseDir.TrimEnd('\\', '/');
                    if (trimmedBase.Length > 3)
                    {
                        return new Regex(Regex.Escape(trimmedBase) + @"[\\/]?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        private static string SanitizeText(string input)
        {
            if (string.IsNullOrEmpty(input) || (input.IndexOf('\\') < 0 && input.IndexOf('/') < 0))
            {
                return input;
            }

            string result = input;
            if (BaseDirRegex != null)
            {
                result = BaseDirRegex.Replace(result, string.Empty);
            }

            result = UsersPathRegex.Replace(result, @"<yerel-dizini>");
            result = OneDrivePathRegex.Replace(result, string.Empty);
            return result;
        }

        private void SyncEnginePacketLogSuppression()
        {
            if (_engine == null)
            {
                return;
            }
            bool windowHidden = !this.Visible || this.WindowState == FormWindowState.Minimized;
            _engine.SuppressVerbosePacketLogs = windowHidden || IsSilentGameModeSuppressed();
        }

        private static void SetTextIfChanged(Control ctrl, string text)
        {
            if (ctrl != null && !string.Equals(ctrl.Text, text, StringComparison.Ordinal))
            {
                ctrl.Text = text;
            }
        }

        private void SetToolTipIfChanged(Control ctrl, string tip)
        {
            if (ctrl == null || _toolTip == null)
            {
                return;
            }
            string safeTip = tip ?? string.Empty;
            string prev;
            if (_lastToolTips.TryGetValue(ctrl, out prev) && string.Equals(prev, safeTip, StringComparison.Ordinal))
            {
                return;
            }
            _lastToolTips[ctrl] = safeTip;
            _toolTip.SetToolTip(ctrl, safeTip);
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            if (_isShuttingDown || this.IsDisposed)
            {
                return;
            }
            bool silentSuppressed = IsSilentGameModeSuppressed();
            bool windowHidden = !this.Visible || this.WindowState == FormWindowState.Minimized;
            _engine.SuppressVerbosePacketLogs = windowHidden || silentSuppressed;

            if (silentSuppressed)
            {
                _silentUiSkipCounter++;
                if ((_silentUiSkipCounter % 6) != 0)
                {
                    return;
                }
            }
            else
            {
                _silentUiSkipCounter = 0;
            }

            if (windowHidden)
            {
                string discard;
                while (_logQueue.Count > 500 && _logQueue.TryDequeue(out discard))
                {
                }
                if (_miniOverlay != null && !_miniOverlay.IsDisposed && _miniOverlay.Visible)
                {
                    RefreshTelemetryNow(false);
                }
                return;
            }

            FlushLogQueue();
            RefreshTelemetryNow(!silentSuppressed);
        }

        private void RefreshTelemetryNow(bool allowSparklinePush)
        {
            if (_isShuttingDown || this.IsDisposed)
            {
                return;
            }
            DpiStatsSnapshot snap = _engine.GetSnapshot();
            if (snap == null)
            {
                return;
            }

            bool engineRunning = snap.IsRunning;
            if (engineRunning != _visualRunning)
            {
                UpdateRunningVisualState(engineRunning);
            }

            _lastTcpRetransmissions = snap.TcpRetransmissions;

            if (engineRunning)
            {
                DateTime nowUtc = DateTime.UtcNow;
                if (_prevSnapshotUtc != DateTime.MinValue)
                {
                    double dt = (nowUtc - _prevSnapshotUtc).TotalSeconds;
                    if (dt >= 0.2)
                    {
                        long dBytes = Math.Max(0L, snap.TotalBytesProcessed - _prevTotalBytes);
                        long dPkts = Math.Max(0L, snap.TotalPacketsProcessed - _prevTotalPackets);
                        double kbps = (dBytes / 1024.0) / dt;
                        long pps = (long)Math.Round(dPkts / dt);
                        _lastThroughputText = string.Format("{0:F1} KB/s • {1:N0} pkt/s", kbps, pps);
                        _prevSnapshotUtc = nowUtc;
                        _prevTotalBytes = snap.TotalBytesProcessed;
                        _prevTotalPackets = snap.TotalPacketsProcessed;
                    }
                }
                else
                {
                    _prevSnapshotUtc = nowUtc;
                    _prevTotalBytes = snap.TotalBytesProcessed;
                    _prevTotalPackets = snap.TotalPacketsProcessed;
                }
            }
            else
            {
                _lastThroughputText = "0.0 KB/s • 0 pkt/s";
            }

            bool isEn = string.Equals(L.CurrentLanguage, "en", StringComparison.OrdinalIgnoreCase);

            SetTextIfChanged(_lblPingSub, string.Format(
                isEn ? "DNS: {0} • Loss: {1:0.0}% • Retrans: {2}" : "DNS: {0} • Kayıp: %{1:0.0} • Tekrar: {2}",
                GetSelectedDnsDisplayShort(),
                _lastCdnLossPercent,
                snap.TcpRetransmissions));

            bool wlOn = _chkEnableWhitelist == null || _chkEnableWhitelist.Checked;
            SetTextIfChanged(_lblTlsValue, wlOn
                ? (isEn ? "Banking & Anti-Cheat Exempt" : "Banka & Anti-Cheat Muaf")
                : (isEn ? "Protection Active" : "Koruma Aktif"));
            SetTextIfChanged(_lblTlsSub, string.Format(
                isEn ? "TLS: {0:N0} • DNS: {1:N0} • Exempt: {2:N0} • Blocked: {3:N0}" : "TLS: {0:N0} • DNS: {1:N0} • Muaf: {2:N0} • Engel: {3:N0}",
                snap.TlsHandshakesFragmented,
                snap.DnsQueriesRedirected,
                snap.WhitelistedBypassCount,
                snap.BlockedRemoteServerPackets));

            string sni = string.IsNullOrEmpty(snap.LastSniDomain) ? (isEn ? "Waiting..." : "Bekleniyor...") : snap.LastSniDomain;
            if (_lblSniValue.Text != sni)
            {
                _lblSniValue.Text = sni;
                SetToolTipIfChanged(_lblSniValue, sni);
            }
            UpdateSniSubtitleLabel();

            if (snap.IsRunning && snap.StartTimeUtc != DateTime.MinValue)
            {
                TimeSpan elapsed = DateTime.UtcNow - snap.StartTimeUtc;
                if (elapsed < TimeSpan.Zero)
                {
                    elapsed = TimeSpan.Zero;
                }
                SetTextIfChanged(_lblUptime, string.Format(
                    isEn ? "Uptime: {0:00}:{1:00}:{2:00}" : "Çalışma Süresi: {0:00}:{1:00}:{2:00}",
                    (int)elapsed.TotalHours,
                    elapsed.Minutes,
                    elapsed.Seconds));
            }
            else
            {
                SetTextIfChanged(_lblUptime, isEn ? "Status: Stopped" : "Durum: Kapalı");
            }

            SyncCompactViewLabels();
            SyncMiniOverlay();
        }

        private void UpdateSniSubtitleLabel()
        {
            bool isEn = string.Equals(L.CurrentLanguage, "en", StringComparison.OrdinalIgnoreCase);
            if (_lastRobloxServerInfo != null && _lastRobloxServerInfo.Found)
            {
                string gameText;
                Color targetColor;
                if (_lastRobloxServerInfo.IsHighPingWarning)
                {
                    gameText = _lastRobloxServerInfo.PingMs.HasValue
                        ? string.Format(isEn ? "⚠ Distant/High Ping: {0} ({1} ms)" : "⚠ Uzak/Yüksek Ping: {0} ({1} ms)", _lastRobloxServerInfo.RegionName, _lastRobloxServerInfo.PingMs.Value)
                        : string.Format(isEn ? "⚠ Distant Server: {0} ({1})" : "⚠ Uzak Sunucu: {0} ({1})", _lastRobloxServerInfo.RegionName, _lastRobloxServerInfo.ServerIp);
                    targetColor = ThemeAmber;
                }
                else
                {
                    gameText = _lastRobloxServerInfo.PingMs.HasValue
                        ? string.Format(isEn ? "Game Server: {0} ({1} ms)" : "Oyun Sunucusu: {0} ({1} ms)", _lastRobloxServerInfo.RegionName, _lastRobloxServerInfo.PingMs.Value)
                        : string.Format(isEn ? "Game Server: {0} ({1})" : "Oyun Sunucusu: {0} ({1})", _lastRobloxServerInfo.RegionName, _lastRobloxServerInfo.ServerIp);
                    targetColor = ThemeMuted;
                }
                if (_lblSniSub.ForeColor != targetColor)
                {
                    _lblSniSub.ForeColor = targetColor;
                }
                SetTextIfChanged(_lblSniSub, gameText);
                string tip = (isEn ? "Profile: " : "Profil: ") + GetSelectedModeShortLabel() + " | " + _lastRobloxServerInfo.StatusText;
                if (_lastRobloxServerInfo.IsHighPingWarning && !string.IsNullOrEmpty(_lastRobloxServerInfo.PingAdvice))
                {
                    tip += Environment.NewLine + _lastRobloxServerInfo.PingAdvice;
                }
                SetToolTipIfChanged(_lblSniSub, tip);
            }
            else
            {
                if (_lblSniSub.ForeColor != ThemeMuted)
                {
                    _lblSniSub.ForeColor = ThemeMuted;
                }
                string idleText = (isEn ? "Profile: " : "Profil: ") + GetSelectedModeShortLabel();
                SetTextIfChanged(_lblSniSub, idleText);
                SetToolTipIfChanged(_lblSniSub, idleText);
            }
        }

        private void HandleRobloxServerUpdate(RobloxServerInfo info)
        {
            _lastRobloxServerInfo = (info != null && info.Found) ? info : null;
            if (_lastRobloxServerInfo == null)
            {
                _lastWarnedRobloxServerIp = null;
            }
            else
            {
                RecordRobloxServerHistory(_lastRobloxServerInfo);
            }

            UpdateSniSubtitleLabel();
            UpdateTrayInfoItems();
            SyncCompactViewLabels();
            SyncMiniOverlay();

            if (_lastRobloxServerInfo != null && _lastRobloxServerInfo.IsHighPingWarning)
            {
                string ip = _lastRobloxServerInfo.ServerIp != null ? _lastRobloxServerInfo.ServerIp : string.Empty;
                if (!string.Equals(_lastWarnedRobloxServerIp, ip, StringComparison.OrdinalIgnoreCase))
                {
                    _lastWarnedRobloxServerIp = ip;
                    string advice = !string.IsNullOrEmpty(_lastRobloxServerInfo.PingAdvice)
                        ? _lastRobloxServerInfo.PingAdvice
                        : string.Format("Uzak veya yüksek pingli sunucu ({0}).", _lastRobloxServerInfo.RegionName);
                    QueueLog("[UYARI] " + advice);

                    if (_notifyIcon != null && (!this.Visible || this.WindowState == FormWindowState.Minimized))
                    {
                        _notifyIcon.ShowBalloonTip(
                            3500,
                            "VeloDPI — Yüksek Ping Uyarısı",
                            advice,
                            ToolTipIcon.Warning);
                    }
                }
            }
        }

        private void RecordRobloxServerHistory(RobloxServerInfo info)
        {
            if (info == null || !info.Found || string.IsNullOrEmpty(info.ServerIp) || info.ServerIp == "-")
            {
                return;
            }

            for (int i = _serverHistory.Count - 1; i >= 0; i--)
            {
                RobloxServerHistoryEntry existing = _serverHistory[i];
                if (existing != null &&
                    string.Equals(existing.ServerIp, info.ServerIp, StringComparison.OrdinalIgnoreCase) &&
                    existing.Port == info.Port)
                {
                    _serverHistory.RemoveAt(i);
                }
            }

            RobloxServerHistoryEntry entry = new RobloxServerHistoryEntry();
            entry.SeenAtLocal = DateTime.Now;
            entry.ServerIp = info.ServerIp;
            entry.Port = info.Port;
            entry.RegionName = string.IsNullOrEmpty(info.RegionName) ? "-" : info.RegionName;
            entry.PingMs = info.PingMs;
            entry.IsEuropeanRegion = info.IsEuropeanRegion;
            entry.IsHighPingWarning = info.IsHighPingWarning;
            _serverHistory.Insert(0, entry);

            while (_serverHistory.Count > MaxServerHistoryEntries)
            {
                _serverHistory.RemoveAt(_serverHistory.Count - 1);
            }
        }

        private void FlushLogQueue()
        {
            if (_rtbLog == null || _rtbLog.IsDisposed || _logQueue.IsEmpty)
            {
                return;
            }

            List<string> batch = new List<string>(64);
            string line;
            while (batch.Count < 80 && _logQueue.TryDequeue(out line))
            {
                batch.Add(line);
            }

            if (batch.Count == 0)
            {
                return;
            }

            _rtbLog.SuspendLayout();
            try
            {
                // Trim older lines if log buffer grows too large
                if (_rtbLog.Lines.Length > MaxLogLines)
                {
                    int charCut = 0;
                    string[] lines = _rtbLog.Lines;
                    int removeCount = Math.Min(LogTrimLines, lines.Length - 100);
                    if (removeCount > 0)
                    {
                        for (int i = 0; i < removeCount; i++)
                        {
                            charCut += lines[i].Length + 1;
                        }
                        if (charCut > 0 && charCut < _rtbLog.TextLength)
                        {
                            _rtbLog.ReadOnly = false;
                            _rtbLog.Select(0, charCut);
                            _rtbLog.SelectedText = string.Empty;
                            _rtbLog.ReadOnly = true;
                        }
                    }
                }

                for (int i = 0; i < batch.Count; i++)
                {
                    string item = batch[i];
                    Color color = ResolveLogColor(item);
                    _rtbLog.SelectionStart = _rtbLog.TextLength;
                    _rtbLog.SelectionLength = 0;
                    _rtbLog.SelectionColor = color;
                    _rtbLog.AppendText(item + Environment.NewLine);
                }

                _rtbLog.SelectionStart = _rtbLog.TextLength;
                _rtbLog.ScrollToCaret();
            }
            finally
            {
                _rtbLog.ResumeLayout();
            }
        }

        private static Color ResolveLogColor(string line)
        {
            string lower = line.ToLowerInvariant();
            if (lower.Contains("[hata]") || lower.Contains("başarısız") || lower.Contains("error") || lower.Contains("hata:"))
            {
                return ThemeRed;
            }
            if (lower.Contains("[aktif]") || lower.Contains("[ok]") || lower.Contains("başlatıldı") || lower.Contains("başarılı") || lower.Contains("tamamlandı"))
            {
                return ThemeEmerald;
            }
            if (lower.Contains("[uyarı]") || lower.Contains("durduruldu") || lower.Contains("warning") || lower.Contains("[oto-yükseltme]"))
            {
                return ThemeAmber;
            }
            if (lower.Contains("[dns") || lower.Contains("[sni") || lower.Contains("[test]") ||
                lower.Contains("[oto-") || lower.Contains("[oyun modu]") || lower.Contains("[kısayol]") ||
                lower.Contains("[discord-rtc]") || lower.Contains("[quic-drop]") || lower.Contains("[doh") ||
                lower.Contains("[strateji") || lower.Contains("[sihirbaz]") || lower.Contains("[tanı]") ||
                lower.Contains("[bölge]") || lower.Contains("[liste]") || lower.Contains("[sağlık]") ||
                lower.Contains("[ağ hafızası]"))
            {
                return Color.FromArgb(96, 165, 250);
            }
            return Color.FromArgb(226, 232, 240);
        }

        private void TriggerBackgroundCdnPing()
        {
            if (IsSilentGameModeSuppressed())
            {
                return;
            }

            if (Interlocked.CompareExchange(ref _pingInFlight, 1, 0) != 0)
            {
                return;
            }

            Task.Run(delegate
            {
                int? avgPingMs = null;
                int? jitterMs = null;
                double lossPercent = 100.0;
                bool pingOk = false;
                try
                {
                    pingOk = NetworkTools.MeasureHostPingStats("tr.rbxcdn.com", 3, 800, out avgPingMs, out jitterMs, out lossPercent);
                }
                catch
                {
                    pingOk = false;
                    avgPingMs = null;
                    jitterMs = null;
                    lossPercent = 100.0;
                }
                finally
                {
                    Interlocked.Exchange(ref _pingInFlight, 0);
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        _lastCdnLossPercent = lossPercent;
                        DpiStatsSnapshot snap = _engine.GetSnapshot();
                        long retrans = snap != null ? snap.TcpRetransmissions : _lastTcpRetransmissions;
                        _lastTcpRetransmissions = retrans;

                        if (pingOk && avgPingMs.HasValue)
                        {
                            int ms = avgPingMs.Value;
                            _lastPingDisplayText = string.Format("{0} ms", ms);
                            _lblPingValue.Text = _lastPingDisplayText;
                            _lblPingValue.ForeColor = ms < 65 ? ThemeEmerald : (ms < 120 ? ThemeAmber : ThemeRed);
                            if (_sparkPing != null && !IsSilentGameModeSuppressed())
                            {
                                _sparkPing.Push((float)ms);
                            }
                        }
                        else
                        {
                            _lastPingDisplayText = L.T("status.unreachable", "Erişim Yok");
                            _lblPingValue.Text = _lastPingDisplayText;
                            _lblPingValue.ForeColor = ThemeRed;
                        }

                        _lblPingSub.Text = L.F(
                            "telemetry.ping_sub_fmt",
                            GetSelectedDnsDisplayShort(),
                            _lastCdnLossPercent,
                            retrans);
                        if (jitterMs.HasValue)
                        {
                            _toolTip.SetToolTip(_lblPingSub, string.Format("{0} | Jitter: {1} ms", _lblPingSub.Text, jitterMs.Value));
                        }
                        else
                        {
                            _toolTip.SetToolTip(_lblPingSub, _lblPingSub.Text);
                        }

                        UpdateTrayInfoItems();
                        SyncCompactViewLabels();
                        SyncMiniOverlay();
                    }));
                }
                catch
                {
                }
            });
        }

        private void TriggerBackgroundRobloxServerCheck()
        {
            if (!IsRobloxProcessRunning())
            {
                if (_lastRobloxServerInfo != null || !string.IsNullOrEmpty(_lastWarnedRobloxServerIp))
                {
                    _lastRobloxServerInfo = null;
                    _lastWarnedRobloxServerIp = null;
                    UpdateSniSubtitleLabel();
                    UpdateTrayInfoItems();
                }
                return;
            }

            if (Interlocked.CompareExchange(ref _serverProbeInFlight, 1, 0) != 0)
            {
                return;
            }

            Task.Run(delegate
            {
                RobloxServerInfo info = null;
                try
                {
                    info = NetworkTools.GetLatestRobloxServer();
                }
                catch
                {
                    info = null;
                }
                finally
                {
                    Interlocked.Exchange(ref _serverProbeInFlight, 0);
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }
                        HandleRobloxServerUpdate(info);
                    }));
                }
                catch
                {
                }
            });
        }

        private void RunDnsFlushAndPrewarm()
        {
            if (_dnsActionRunning || _isShuttingDown)
            {
                return;
            }

            _dnsActionRunning = true;
            _btnFlushPrewarm.Enabled = false;
            _btnFlushPrewarm.Text = L.T("log.flushing_short", "Yenileniyor...");

            DnsOption dnsOpt = GetSelectedDnsOption();
            string dnsEndpoint = dnsOpt != null ? dnsOpt.EndpointString : "1.1.1.1";
            bool useDoh = dnsOpt != null && dnsOpt.UseDohProxy;
            string dnsDisplay = GetSelectedDnsDisplayShort();
            QueueLog(string.Format("[DNS] Önbellek temizleniyor ve Roblox CDN/API alan adları ısıtılıyor (DNS: {0})...", dnsDisplay));

            Task.Run(delegate
            {
                try
                {
                    _engine.ClearDohCache();
                    NetworkTools.FlushDnsCache(delegate(string msg) { QueueLog(msg); });
                    Task prewarmTask = NetworkTools.PrewarmRobloxDnsAsync(dnsEndpoint, useDoh, delegate(string msg) { QueueLog(msg); });
                    if (prewarmTask != null)
                    {
                        prewarmTask.Wait();
                    }
                    QueueLog("[OK] DNS önbelleği temizlendi ve Roblox alan adları ısıtıldı.");
                }
                catch (Exception ex)
                {
                    QueueLog("[HATA] DNS temizleme/ısıtma hatası: " + ex.Message);
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }
                        _dnsActionRunning = false;
                        _btnFlushPrewarm.Enabled = true;
                        _btnFlushPrewarm.Text = L.T("log.flush_short", "Önbelleği Yenile");
                        FlushLogQueue();
                        TriggerBackgroundCdnPing();
                    }));
                }
                catch
                {
                }
            });
        }

        private void RunBenchmarkAsync()
        {
            if (_benchmarkRunning || _autoTuneRunning || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            _benchmarkRunning = true;
            _btnRunBenchmark.Enabled = false;
            _btnAutoTune.Enabled = false;
            ResizeActionButtonText(_btnRunBenchmark, L.T("bench.running_btn", "Test Ediliyor..."), 154);
            LayoutBenchmarkToolbar();
            _lblBenchmarkSummary.Text = L.T("bench.summary_running", "Tüm DNS sağlayıcıları paralel olarak test ediliyor, lütfen bekleyin...");
            _lblBenchmarkSummary.ForeColor = ThemeBlue;
            _dgvBenchmark.Rows.Clear();

            QueueLog("[TEST] DNS & CDN Hız Testi başlatıldı...");

            Task.Run(delegate
            {
                List<DnsBenchmarkRow> results = null;
                string errorText = null;
                try
                {
                    results = NetworkTools.RunFullBenchmark(delegate(string msg) { QueueLog(msg); });
                }
                catch (Exception ex)
                {
                    errorText = ex.Message;
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        _benchmarkRunning = false;
                        _btnRunBenchmark.Enabled = !_strategyRunning;
                        _btnAutoTune.Enabled = !_strategyRunning;
                        ResizeActionButtonText(_btnRunBenchmark, L.T("bench.start_btn", "Hız Testini Başlat"), 154);
                        LayoutBenchmarkToolbar();

                        if (!string.IsNullOrEmpty(errorText))
                        {
                            _lblBenchmarkSummary.Text = L.F("bench.summary_err_fmt", SanitizeText(errorText));
                            _lblBenchmarkSummary.ForeColor = ThemeRed;
                            QueueLog("[HATA] Hız testi başarısız: " + errorText);
                            return;
                        }

                        PopulateBenchmarkGrid(results);
                    }));
                }
                catch
                {
                }
            });
        }

        private void PopulateBenchmarkGrid(List<DnsBenchmarkRow> results)
        {
            _dgvBenchmark.Rows.Clear();
            if (results == null || results.Count == 0)
            {
                _lblBenchmarkSummary.Text = L.T("bench.summary_empty", "Test sonucu alınamadı.");
                _lblBenchmarkSummary.ForeColor = ThemeAmber;
                return;
            }

            DnsBenchmarkRow bestCdn = null;

            for (int i = 0; i < results.Count; i++)
            {
                DnsBenchmarkRow row = results[i];
                string dnsMsText = row.DnsMs.HasValue ? string.Format("{0} ms", row.DnsMs.Value) : "-";
                string pingMsText = row.PingMs.HasValue ? string.Format("{0} ms", row.PingMs.Value) : "-";
                string jitterMsText = row.JitterMs.HasValue ? string.Format("{0} ms", row.JitterMs.Value) : "-";
                string resolvedIp = string.IsNullOrEmpty(row.ResolvedIp) ? "-" : row.ResolvedIp;
                string statusText = string.IsNullOrEmpty(row.StatusText) ? (row.Success ? L.T("common.ok", "Başarılı") : L.T("common.failed", "Başarısız")) : row.StatusText;

                int rowIdx = _dgvBenchmark.Rows.Add(
                    row.ProviderName,
                    row.DnsIp,
                    row.Domain,
                    resolvedIp,
                    dnsMsText,
                    pingMsText,
                    jitterMsText,
                    statusText);

                DataGridViewRow gridRow = _dgvBenchmark.Rows[rowIdx];
                Color stColor = row.Success ? ThemeEmerald : ThemeRed;
                gridRow.Cells[7].Style.ForeColor = stColor;
                gridRow.Cells[7].Style.SelectionForeColor = stColor;

                if (row.PingMs.HasValue)
                {
                    int p = row.PingMs.Value;
                    Color pCol = p < 65 ? ThemeEmerald : (p < 120 ? ThemeAmber : ThemeRed);
                    gridRow.Cells[5].Style.ForeColor = pCol;
                    gridRow.Cells[5].Style.SelectionForeColor = pCol;
                }

                if (row.JitterMs.HasValue)
                {
                    int j = row.JitterMs.Value;
                    Color jCol = j < 15 ? ThemeEmerald : (j < 35 ? ThemeAmber : ThemeRed);
                    gridRow.Cells[6].Style.ForeColor = jCol;
                    gridRow.Cells[6].Style.SelectionForeColor = jCol;
                }

                if (row.Success && string.Equals(row.Domain, "tr.rbxcdn.com", StringComparison.OrdinalIgnoreCase))
                {
                    int score = (row.PingMs.HasValue ? row.PingMs.Value : 9999)
                        + (row.DnsMs.HasValue ? row.DnsMs.Value : 999)
                        + (row.JitterMs.HasValue ? row.JitterMs.Value : 0);
                    int bestScore = bestCdn == null
                        ? int.MaxValue
                        : (bestCdn.PingMs.HasValue ? bestCdn.PingMs.Value : 9999)
                            + (bestCdn.DnsMs.HasValue ? bestCdn.DnsMs.Value : 999)
                            + (bestCdn.JitterMs.HasValue ? bestCdn.JitterMs.Value : 0);

                    if (score < bestScore)
                    {
                        bestCdn = row;
                    }
                }
            }

            _dgvBenchmark.ClearSelection();

            if (bestCdn != null)
            {
                string bestPing = bestCdn.PingMs.HasValue ? string.Format("{0} ms ping", bestCdn.PingMs.Value) : L.T("bench.summary_reachable", "erişim var");
                string bestDns = bestCdn.DnsMs.HasValue ? string.Format("{0} ms DNS", bestCdn.DnsMs.Value) : "";
                string bestJitter = bestCdn.JitterMs.HasValue ? string.Format(", {0} ms jitter", bestCdn.JitterMs.Value) : "";
                _lblBenchmarkSummary.Text = L.F(
                    "bench.summary_best_fmt",
                    bestCdn.ProviderName,
                    bestCdn.DnsIp,
                    bestPing,
                    bestDns,
                    bestJitter);
                _lblBenchmarkSummary.ForeColor = ThemeEmerald;
                _toolTip.SetToolTip(_lblBenchmarkSummary, _lblBenchmarkSummary.Text);
                QueueLog(string.Format("[OK] Hız testi tamamlandı. Önerilen: {0} ({1})", bestCdn.ProviderName, bestCdn.DnsIp));
            }
            else
            {
                _lblBenchmarkSummary.Text = L.T("bench.summary_done", "Test tamamlandı; ayrıntılar tabloda listelendi.");
                _lblBenchmarkSummary.ForeColor = ThemeMuted;
                _toolTip.SetToolTip(_lblBenchmarkSummary, _lblBenchmarkSummary.Text);
            }
        }

        private void RunAutoTuneAsync()
        {
            if (_benchmarkRunning || _autoTuneRunning || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            _autoTuneRunning = true;
            _btnRunBenchmark.Enabled = false;
            _btnAutoTune.Enabled = false;
            ResizeActionButtonText(_btnAutoTune, L.T("bench.autotune_running_btn", "Optimize Ediliyor..."), 162);
            LayoutBenchmarkToolbar();
            _lblBenchmarkSummary.Text = L.T("bench.summary_autotune_running", "En düşük ping + jitter sunan DNS otomatik seçiliyor...");
            _lblBenchmarkSummary.ForeColor = ThemeBlue;

            QueueLog("[OTO-OPTİMİZE] En uygun DNS sunucusu belirleniyor...");

            Task.Run(delegate
            {
                AutoTuneResult result = null;
                string errorText = null;
                try
                {
                    result = NetworkTools.RunAutoTune(delegate(string msg) { QueueLog(msg); });
                }
                catch (Exception ex)
                {
                    errorText = ex.Message;
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        _autoTuneRunning = false;
                        _btnRunBenchmark.Enabled = !_strategyRunning;
                        _btnAutoTune.Enabled = !_strategyRunning;
                        ResizeActionButtonText(_btnAutoTune, L.T("bench.autotune_btn", "⚡ En Hızlı DNS'i Seç"), 162);
                        LayoutBenchmarkToolbar();

                        if (!string.IsNullOrEmpty(errorText))
                        {
                            _lblBenchmarkSummary.Text = L.F("bench.autotune_err_fmt", SanitizeText(errorText));
                            _lblBenchmarkSummary.ForeColor = ThemeRed;
                            QueueLog("[HATA] Oto-Optimize başarısız: " + errorText);
                            return;
                        }

                        ApplyAutoTuneResult(result);
                    }));
                }
                catch
                {
                }
            });
        }

        private void ApplyAutoTuneResult(AutoTuneResult result)
        {
            if (result == null || !result.Success)
            {
                string failMsg = result != null && !string.IsNullOrEmpty(result.Summary)
                    ? result.Summary
                    : L.T("bench.autotune_none", "Uygun DNS sunucusu bulunamadı.");
                _lblBenchmarkSummary.Text = failMsg;
                _lblBenchmarkSummary.ForeColor = ThemeAmber;
                _toolTip.SetToolTip(_lblBenchmarkSummary, failMsg);
                QueueLog("[UYARI] Oto-Optimize: " + failMsg);
                return;
            }

            int matchedIndex = FindDnsComboIndex(result.BestDnsEndpoint, false);
            if (matchedIndex >= 0)
            {
                if (_cboDns.SelectedIndex != matchedIndex)
                {
                    _cboDns.SelectedIndex = matchedIndex;
                }
                else
                {
                    SavePreferences();
                    SyncTraySelectionMenus();
                    TriggerBackgroundCdnPing();
                }
            }

            string summary = !string.IsNullOrEmpty(result.Summary)
                ? result.Summary
                : L.F("bench.autotune_done_fmt", result.BestDnsName, result.BestDnsEndpoint);
            _lblBenchmarkSummary.Text = summary;
            _lblBenchmarkSummary.ForeColor = ThemeEmerald;
            _toolTip.SetToolTip(_lblBenchmarkSummary, summary);
            QueueLog("[OK] " + summary);
        }

        private int FindDnsComboIndex(string endpointSpec, bool preferDoh)
        {
            if (string.IsNullOrEmpty(endpointSpec))
            {
                return -1;
            }

            string normalized = endpointSpec.Trim();
            if (normalized.EndsWith(":53", StringComparison.Ordinal))
            {
                normalized = normalized.Substring(0, normalized.Length - 3);
            }

            for (int i = 0; i < _cboDns.Items.Count; i++)
            {
                DnsOption opt = _cboDns.Items[i] as DnsOption;
                if (opt != null &&
                    opt.UseDohProxy == preferDoh &&
                    !opt.IsCustomSlot &&
                    string.Equals(opt.EndpointString, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        private void RunDiagnosticsAsync()
        {
            if (_diagRunning || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            _diagRunning = true;
            SetDiagnosticsButtonsEnabled(false);
            ResizeActionButtonText(_btnRunDiagnostics, L.T("diag.btn.check_running", "Tanı Çalışıyor..."), 148);
            _lblDiagnosticsSummary.Text = L.T("diag.summary_checking", "WinDivert sürücüsü, çakışan servisler, TLS ve DoH erişimi kontrol ediliyor...");
            _lblDiagnosticsSummary.ForeColor = ThemeBlue;
            SetupDiagnosticsGridColumns();
            _dgvDiagnostics.Rows.Clear();

            QueueLog("[TANI] Bağlantı tanısı başlatıldı...");

            Task.Run(delegate
            {
                List<DiagnosticCheckRow> rows = null;
                string errorText = null;
                try
                {
                    rows = NetworkTools.RunDiagnostics(delegate(string msg) { QueueLog(msg); });
                }
                catch (Exception ex)
                {
                    errorText = ex.Message;
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        _diagRunning = false;
                        SetDiagnosticsButtonsEnabled(true);
                        ResizeActionButtonText(_btnRunDiagnostics, L.T("diag.btn.check", "🔍 Bağlantı Kontrolü"), 148);

                        if (!string.IsNullOrEmpty(errorText))
                        {
                            _lblDiagnosticsSummary.Text = L.F("diag.summary_err_fmt", SanitizeText(errorText));
                            _lblDiagnosticsSummary.ForeColor = ThemeRed;
                            QueueLog("[HATA] Bağlantı tanısı başarısız: " + errorText);
                            return;
                        }

                        _lastDiagRows = rows;
                        PopulateDiagnosticsGrid(rows);
                    }));
                }
                catch
                {
                }
            });
        }

        private void PopulateDiagnosticsGrid(List<DiagnosticCheckRow> rows)
        {
            _dgvDiagnostics.Rows.Clear();
            if (rows == null || rows.Count == 0)
            {
                _lblDiagnosticsSummary.Text = L.T("diag.summary_empty", "Tanı sonucu alınamadı.");
                _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                return;
            }

            int passedCount = 0;
            for (int i = 0; i < rows.Count; i++)
            {
                DiagnosticCheckRow r = rows[i];
                if (r.Passed)
                {
                    passedCount++;
                }

                int rowIdx = _dgvDiagnostics.Rows.Add(
                    r.CheckName,
                    r.Passed ? L.T("diag.cell.passed", "BAŞARILI") : L.T("diag.cell.warn", "SORUN / UYARI"),
                    string.IsNullOrEmpty(r.Details) ? "-" : r.Details,
                    string.IsNullOrEmpty(r.Recommendation) ? "-" : r.Recommendation);

                DataGridViewRow gridRow = _dgvDiagnostics.Rows[rowIdx];
                Color cellCol = r.Passed ? ThemeEmerald : ThemeAmber;
                gridRow.Cells[1].Style.ForeColor = cellCol;
                gridRow.Cells[1].Style.SelectionForeColor = cellCol;
            }

            _dgvDiagnostics.ClearSelection();

            _lblDiagnosticsSummary.Text = L.F("diag.summary_done_fmt", passedCount, rows.Count);
            _lblDiagnosticsSummary.ForeColor = passedCount == rows.Count ? ThemeEmerald : ThemeAmber;
            QueueLog(string.Format("[OK] Bağlantı tanısı tamamlandı ({0}/{1} geçti).", passedCount, rows.Count));
        }

        private void RunRegionPingAsync()
        {
            if (_diagRunning || _strategyRunning || _isShuttingDown)
            {
                return;
            }

            _diagRunning = true;
            SetDiagnosticsButtonsEnabled(false);
            ResizeActionButtonText(_btnRunRegionPing, L.T("diag.btn.region_running", "Ölçülüyor..."), 142);
            _lblDiagnosticsSummary.Text = L.T("region.summary_running", "İstanbul Roblox CDN, Frankfurt, Amsterdam, Londra ve Discord Gateway gecikmeleri ölçülüyor...");
            _lblDiagnosticsSummary.ForeColor = ThemeBlue;
            SetupRegionPingGridColumns();
            _dgvDiagnostics.Rows.Clear();

            string dnsEndpoint = GetSelectedDnsEndpointString();
            QueueLog(string.Format("[BÖLGE] Bölge Ping & Jitter ölçümü başlatıldı (DNS: {0})...", dnsEndpoint));

            Task.Run(delegate
            {
                List<RegionPingRow> rows = null;
                RobloxServerInfo srvInfo = null;
                string errorText = null;
                try
                {
                    rows = NetworkTools.RunRegionPingTest(dnsEndpoint, delegate(string msg) { QueueLog(msg); });
                    srvInfo = NetworkTools.GetLatestRobloxServer();
                }
                catch (Exception ex)
                {
                    errorText = ex.Message;
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        _diagRunning = false;
                        SetDiagnosticsButtonsEnabled(true);
                        ResizeActionButtonText(_btnRunRegionPing, L.T("diag.btn.region_ping", "🌍 Sunucu Ping Ölç"), 142);

                        if (!string.IsNullOrEmpty(errorText))
                        {
                            _lblDiagnosticsSummary.Text = L.F("region.summary_err_fmt", SanitizeText(errorText));
                            _lblDiagnosticsSummary.ForeColor = ThemeRed;
                            QueueLog("[HATA] Bölge ping başarısız: " + errorText);
                            return;
                        }

                        _lastRegionRows = rows;
                        if (srvInfo != null && srvInfo.Found)
                        {
                            HandleRobloxServerUpdate(srvInfo);
                        }
                        PopulateRegionPingGrid(rows, srvInfo);
                    }));
                }
                catch
                {
                }
            });
        }

        private void PopulateRegionPingGrid(List<RegionPingRow> rows, RobloxServerInfo srvInfo)
        {
            _dgvDiagnostics.Rows.Clear();
            if (rows == null || rows.Count == 0)
            {
                _lblDiagnosticsSummary.Text = L.T("region.summary_empty", "Bölge ping sonucu alınamadı.");
                _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                return;
            }

            RegionPingRow fastest = null;
            for (int i = 0; i < rows.Count; i++)
            {
                RegionPingRow r = rows[i];
                string pingText = r.PingMs.HasValue ? string.Format("{0} ms", r.PingMs.Value) : "-";
                string jitterText = r.JitterMs.HasValue ? string.Format("{0} ms", r.JitterMs.Value) : "-";
                string ipText = string.IsNullOrEmpty(r.ResolvedIp) ? "-" : r.ResolvedIp;
                string statusText = string.IsNullOrEmpty(r.StatusText) ? (r.Success ? L.T("common.ok", "Başarılı") : L.T("common.failed", "Başarısız")) : r.StatusText;

                int rowIdx = _dgvDiagnostics.Rows.Add(
                    r.RegionName,
                    r.TargetHost,
                    ipText,
                    pingText,
                    jitterText,
                    statusText);

                DataGridViewRow gridRow = _dgvDiagnostics.Rows[rowIdx];
                Color stCol = r.Success ? ThemeEmerald : ThemeRed;
                gridRow.Cells[5].Style.ForeColor = stCol;
                gridRow.Cells[5].Style.SelectionForeColor = stCol;

                if (r.PingMs.HasValue)
                {
                    int p = r.PingMs.Value;
                    Color pCol = p < 65 ? ThemeEmerald : (p < 120 ? ThemeAmber : ThemeRed);
                    gridRow.Cells[3].Style.ForeColor = pCol;
                    gridRow.Cells[3].Style.SelectionForeColor = pCol;
                }

                if (r.JitterMs.HasValue)
                {
                    int j = r.JitterMs.Value;
                    Color jCol = j < 15 ? ThemeEmerald : (j < 35 ? ThemeAmber : ThemeRed);
                    gridRow.Cells[4].Style.ForeColor = jCol;
                    gridRow.Cells[4].Style.SelectionForeColor = jCol;
                }

                if (r.Success && r.PingMs.HasValue)
                {
                    if (fastest == null || r.PingMs.Value < fastest.PingMs.Value)
                    {
                        fastest = r;
                    }
                }
            }

            _dgvDiagnostics.ClearSelection();

            string srvSuffix = string.Empty;
            if (srvInfo != null && srvInfo.Found)
            {
                srvSuffix = srvInfo.PingMs.HasValue
                    ? L.F("region.summary_server_ping_fmt", srvInfo.RegionName, srvInfo.PingMs.Value)
                    : L.F("region.summary_server_fmt", srvInfo.RegionName);
            }

            if (fastest != null)
            {
                string jTxt = fastest.JitterMs.HasValue ? string.Format(", {0} ms jitter", fastest.JitterMs.Value) : "";
                _lblDiagnosticsSummary.Text = L.F(
                    "region.summary_fastest_fmt",
                    fastest.RegionName,
                    fastest.PingMs.Value,
                    jTxt,
                    srvSuffix);
                _lblDiagnosticsSummary.ForeColor = ThemeEmerald;
            }
            else
            {
                _lblDiagnosticsSummary.Text = L.T("region.summary_done", "Bölge ping ölçümü tamamlandı.") + srvSuffix;
                _lblDiagnosticsSummary.ForeColor = ThemeMuted;
            }

            QueueLog("[OK] Bölge Ping & Jitter ölçümü tamamlandı.");
        }

        private void RunStrategyFinderAsync()
        {
            if (_strategyRunning)
            {
                if (!_strategyCancelRequested)
                {
                    _strategyCancelRequested = true;
                    _btnStrategyFinder.Text = L.T("diag.btn.wizard_stopping", "⏹️ Durduruluyor...");
                    _btnStrategyFinder.Enabled = false;
                    if (_btnQuickWizard != null)
                    {
                        _btnQuickWizard.Text = L.T("diag.btn.wizard_stopping_short", "⏹️ Durdur...");
                        _btnQuickWizard.Enabled = false;
                    }
                    if (_btnCompactWizard != null)
                    {
                        _btnCompactWizard.Text = L.T("diag.btn.wizard_stopping_short", "⏹️ Durdur...");
                        _btnCompactWizard.Enabled = false;
                    }
                    _lblDiagnosticsSummary.Text = L.T("wizard.summary_stopping", "Tarama kullanıcı isteğiyle durduruluyor...");
                    _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                    QueueLog("[STRATEJİ] Kademeli tarama durdurma isteği gönderildi...");
                }
                return;
            }

            if (_diagRunning || _isShuttingDown)
            {
                return;
            }

            bool wasEngineRunning = _engine.IsRunning;
            if (wasEngineRunning)
            {
                QueueLog("[STRATEJİ] Kademeli tarama için mevcut motor geçici olarak durduruluyor...");
                Interlocked.Increment(ref _reconnectProbeToken);
                TryExportWarmDohCache();
                _engine.Stop();
                UpdateRunningVisualState(false);
            }

            _strategyRunning = true;
            _strategyCancelRequested = false;
            SetDiagnosticsButtonsEnabled(false);
            SetHeaderConfigControlsEnabled(false);
            _btnStartStop.Enabled = false;
            if (_btnCompactStartStop != null)
            {
                _btnCompactStartStop.Enabled = false;
            }
            _chkStopOnFirstPass.Enabled = false;

            _btnStrategyFinder.Enabled = true;
            _btnStrategyFinder.Text = L.T("diag.btn.wizard_stop", "⏹️ Taramayı Durdur");
            _btnStrategyFinder.BackColor = ThemeRedDark;
            if (_btnQuickWizard != null)
            {
                _btnQuickWizard.Enabled = true;
                _btnQuickWizard.Text = L.T("diag.btn.wizard_stop_short", "⏹️ Durdur");
                _btnQuickWizard.BackColor = ThemeRedDark;
            }
            if (_btnCompactWizard != null)
            {
                _btnCompactWizard.Enabled = true;
                _btnCompactWizard.Text = L.T("diag.btn.wizard_stop", "⏹️ Taramayı Durdur");
                _btnCompactWizard.BackColor = ThemeRedDark;
            }

            _lblDiagnosticsSummary.Text = L.T("wizard.summary_start", "⏳ Test ediliyor (1/6): En hafif (%0 hız etkili) yöntemden başlanıyor...");
            _lblDiagnosticsSummary.ForeColor = ThemeBlue;
            SetupStrategyFinderGridColumns();
            _dgvDiagnostics.Rows.Clear();
            _lastStrategyRows = new List<StrategyTestRow>();

            string dnsEndpoint = GetSelectedDnsEndpointString();
            string blacklistPath = _blacklistPath;
            bool stopOnFirstPass = _chkStopOnFirstPass.Checked;
            QueueLog(string.Format(
                "[STRATEJİ] Kademeli En Hafif Ayar Bulucu başlatıldı (İlk geçende dur: {0})...",
                stopOnFirstPass ? "Açık" : "Kapalı"));

            Task.Run(delegate
            {
                StrategyFinderResult res = null;
                string errText = null;
                try
                {
                    res = NetworkTools.RunProgressiveStrategyFinder(
                        dnsEndpoint,
                        blacklistPath,
                        stopOnFirstPass,
                        delegate { return _strategyCancelRequested; },
                        delegate(StrategyTestRow tierRow, int currentStep, int totalSteps)
                        {
                            if (this.IsDisposed || !this.IsHandleCreated || tierRow == null)
                            {
                                return;
                            }
                            try
                            {
                                this.BeginInvoke(new Action(delegate
                                {
                                    if (_isShuttingDown || this.IsDisposed || !_strategyRunning)
                                    {
                                        return;
                                    }

                                    _lastStrategyRows.Add(tierRow);
                                    AppendStrategyRow(tierRow);

                                    if (_strategyCancelRequested)
                                    {
                                        _lblDiagnosticsSummary.Text = L.F("wizard.summary_stopping_step_fmt", currentStep, totalSteps, tierRow.ProfileName);
                                        _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                                    }
                                    else if (stopOnFirstPass && tierRow.Success)
                                    {
                                        _lblDiagnosticsSummary.Text = L.F("wizard.summary_found_step_fmt", currentStep, totalSteps, tierRow.ProfileName);
                                        _lblDiagnosticsSummary.ForeColor = ThemeEmerald;
                                    }
                                    else if (currentStep < totalSteps)
                                    {
                                        _lblDiagnosticsSummary.Text = L.F("wizard.summary_next_step_fmt", currentStep + 1, totalSteps, tierRow.ProfileName);
                                        _lblDiagnosticsSummary.ForeColor = ThemeBlue;
                                    }
                                    else
                                    {
                                        _lblDiagnosticsSummary.Text = L.F("wizard.summary_eval_fmt", currentStep, totalSteps);
                                        _lblDiagnosticsSummary.ForeColor = ThemeBlue;
                                    }
                                }));
                            }
                            catch
                            {
                            }
                        },
                        delegate(string msg) { QueueLog(msg); });
                }
                catch (Exception ex)
                {
                    errText = ex.Message;
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        _strategyRunning = false;
                        _strategyCancelRequested = false;
                        SetDiagnosticsButtonsEnabled(true);
                        SetHeaderConfigControlsEnabled(true);
                        _btnStartStop.Enabled = true;
                        if (_btnCompactStartStop != null)
                        {
                            _btnCompactStartStop.Enabled = true;
                        }
                        _chkStopOnFirstPass.Enabled = true;

                        _btnStrategyFinder.Enabled = true;
                        ResizeActionButtonText(_btnStrategyFinder, L.T("diag.btn.wizard", "✨ En Hafif Ayarı Bul"), 162);
                        _btnStrategyFinder.BackColor = ThemeBlueDark;
                        if (_btnQuickWizard != null)
                        {
                            _btnQuickWizard.Enabled = true;
                            _btnQuickWizard.Text = L.T("btn.wizard_compact", "✨ En Hafif Ayarı Bul");
                            _btnQuickWizard.BackColor = ThemeHover;
                        }
                        if (_btnCompactWizard != null)
                        {
                            _btnCompactWizard.Enabled = true;
                            _btnCompactWizard.Text = L.T("btn.wizard_compact", "✨ En Hafif Ayarı Bul");
                            _btnCompactWizard.BackColor = ThemeHover;
                        }

                        if (!string.IsNullOrEmpty(errText) || res == null)
                        {
                            string msg = SanitizeText(string.IsNullOrEmpty(errText) ? L.T("wizard.summary_none") : errText);
                            _lblDiagnosticsSummary.Text = L.F("wizard.summary_err_fmt", msg);
                            _lblDiagnosticsSummary.ForeColor = ThemeRed;
                            QueueLog("[HATA] Kademeli Strateji Bulucu: " + msg);
                            if (wasEngineRunning)
                            {
                                StartEngineInternal(true);
                            }
                            return;
                        }

                        _lastStrategyRows = res.Rows;
                        PopulateStrategyFinderGrid(res);

                        if (res.Cancelled)
                        {
                            QueueLog("[STRATEJİ] Kademeli tarama kullanıcı tarafından durduruldu.");
                            if (wasEngineRunning)
                            {
                                StartEngineInternal(true);
                            }
                            return;
                        }

                        if (res.Success)
                        {
                            _isInitializing = true;

                            int profIdx = FindProfileComboIndex(res.RecommendedMode);
                            if (profIdx >= 0 && _cboProfile.SelectedIndex != profIdx)
                            {
                                _cboProfile.SelectedIndex = profIdx;
                            }
                            if (res.RecommendedMode == DpiMode.FilteredRobloxDiscord)
                            {
                                SelectScopeById("roblox_discord");
                            }

                            int dnsIdx = SelectDnsOptionFromStrategy(
                                res.RecommendedDnsEndpoint,
                                res.RecommendedUseDohProxy,
                                res.RecommendedDohEndpointUrl);
                            if (dnsIdx >= 0 && _cboDns.SelectedIndex != dnsIdx)
                            {
                                _cboDns.SelectedIndex = dnsIdx;
                            }

                            _chkBlockQuic.Checked = res.RecommendedBlockQuicInitial;
                            _isInitializing = false;

                            SavePreferences();
                            SyncTraySelectionMenus();
                            UpdateSniSubtitleLabel();
                            SyncCompactViewLabels();

                            QueueLog(string.Format(
                                "[STRATEJİ] Kazanan ayar uygulandı: {0} | Hız Etkisi: {1} | DNS: {2} | QUIC Drop: {3}",
                                res.RecommendedProfileName,
                                string.IsNullOrEmpty(res.RecommendedSpeedImpact) ? "-" : res.RecommendedSpeedImpact,
                                GetSelectedDnsDisplayShort(),
                                _chkBlockQuic.Checked ? "Açık" : "Kapalı"));
                            StartEngineInternal(false);
                        }
                        else if (wasEngineRunning)
                        {
                            StartEngineInternal(true);
                        }
                    }));
                }
                catch
                {
                }
            });
        }

        private void ShowServerHistoryInGrid()
        {
            if (_diagRunning || _strategyRunning)
            {
                return;
            }

            SetupServerHistoryGridColumns();
            _dgvDiagnostics.Rows.Clear();

            if (_serverHistory.Count == 0)
            {
                _lblDiagnosticsSummary.Text = L.T("hist.summary_empty", "Henüz kaydedilmiş Roblox oyun sunucusu geçmişi yok (Roblox'a bağlanıldığında otomatik kaydedilir).");
                _lblDiagnosticsSummary.ForeColor = ThemeMuted;
                return;
            }

            for (int i = 0; i < _serverHistory.Count; i++)
            {
                RobloxServerHistoryEntry e = _serverHistory[i];
                if (e == null)
                {
                    continue;
                }

                string timeText = e.SeenAtLocal.ToString("HH:mm:ss");
                string endpointText = e.Port > 0 ? string.Format("{0}:{1}", e.ServerIp, e.Port) : e.ServerIp;
                string regionText = string.IsNullOrEmpty(e.RegionName) ? "-" : e.RegionName;
                string pingText = e.PingMs.HasValue ? string.Format("{0} ms", e.PingMs.Value) : "-";
                string statusText = e.IsHighPingWarning
                    ? L.T("hist.cell.high_ping", "⚠ Uzak / Yüksek Ping")
                    : (e.IsEuropeanRegion ? L.T("hist.cell.eu_low", "Avrupa (Düşük Ping)") : L.T("hist.cell.normal", "Normal"));

                int rowIdx = _dgvDiagnostics.Rows.Add(timeText, endpointText, regionText, pingText, statusText);
                DataGridViewRow gridRow = _dgvDiagnostics.Rows[rowIdx];

                if (e.PingMs.HasValue)
                {
                    int p = e.PingMs.Value;
                    Color pCol = p < 65 ? ThemeEmerald : (p < 120 ? ThemeAmber : ThemeRed);
                    gridRow.Cells[3].Style.ForeColor = pCol;
                    gridRow.Cells[3].Style.SelectionForeColor = pCol;
                }
                Color stCol = e.IsHighPingWarning
                    ? ThemeAmber
                    : (e.IsEuropeanRegion ? ThemeEmerald : ThemeText);
                gridRow.Cells[4].Style.ForeColor = stCol;
                gridRow.Cells[4].Style.SelectionForeColor = stCol;
            }

            _dgvDiagnostics.ClearSelection();
            _lblDiagnosticsSummary.Text = L.F("hist.summary_count_fmt", _serverHistory.Count);
            _lblDiagnosticsSummary.ForeColor = ThemeEmerald;
        }

        private void AppendStrategyRow(StrategyTestRow row)
        {
            if (row == null)
            {
                return;
            }

            string profileText = row.SelectedAsWinner ? ("★ " + row.ProfileName) : row.ProfileName;
            string impactText = string.IsNullOrEmpty(row.SpeedImpact) ? "-" : row.SpeedImpact;
            string dnsText = !string.IsNullOrEmpty(row.DnsSummary)
                ? row.DnsSummary
                : (row.UseDohProxy ? "DoH HTTPS" : (string.IsNullOrEmpty(row.DnsEndpoint) ? "-" : row.DnsEndpoint));
            string passedTxt = string.Format("{0}/{1}", row.PassedCount, row.TotalCount);
            string rttTxt = row.AvgHandshakeMs > 0 ? string.Format("{0} ms", row.AvgHandshakeMs) : "-";
            string statusBadge = row.SelectedAsWinner
                ? L.T("wizard.cell.selected", "★ SEÇİLDİ")
                : (row.Success ? L.T("wizard.cell.passed", "BAŞARILI") : (row.PassedCount > 0 ? L.T("wizard.cell.partial", "KISMİ") : L.T("wizard.cell.failed", "BAŞARISIZ")));
            string detailText = string.IsNullOrEmpty(row.Summary)
                ? statusBadge
                : string.Format("{0} — {1}", statusBadge, SanitizeText(row.Summary));

            int rowIdx = _dgvDiagnostics.Rows.Add(
                profileText,
                impactText,
                dnsText,
                passedTxt,
                rttTxt,
                detailText);

            DataGridViewRow gridRow = _dgvDiagnostics.Rows[rowIdx];
            Color statusColor = row.Success ? ThemeEmerald : (row.PassedCount > 0 ? ThemeAmber : ThemeRed);
            gridRow.Cells[3].Style.ForeColor = statusColor;
            gridRow.Cells[3].Style.SelectionForeColor = statusColor;
            gridRow.Cells[5].Style.ForeColor = statusColor;
            gridRow.Cells[5].Style.SelectionForeColor = statusColor;

            if (row.SelectedAsWinner)
            {
                gridRow.DefaultCellStyle.BackColor = ThemeEmeraldBg;
                gridRow.DefaultCellStyle.ForeColor = ThemeText;
                gridRow.DefaultCellStyle.SelectionBackColor = ThemeEmeraldDark;
                gridRow.Cells[0].Style.Font = _dgvDiagnostics.ColumnHeadersDefaultCellStyle.Font;
                gridRow.Cells[5].Style.Font = _dgvDiagnostics.ColumnHeadersDefaultCellStyle.Font;
                gridRow.Cells[5].Style.ForeColor = ThemeEmerald;
                gridRow.Cells[5].Style.SelectionForeColor = Color.White;
                gridRow.Selected = true;
            }
        }

        private void PopulateStrategyFinderGrid(StrategyFinderResult res)
        {
            _dgvDiagnostics.Rows.Clear();
            if (res.Rows != null)
            {
                for (int i = 0; i < res.Rows.Count; i++)
                {
                    AppendStrategyRow(res.Rows[i]);
                }
            }

            if (res.Cancelled)
            {
                _lblDiagnosticsSummary.Text = string.IsNullOrEmpty(res.Details)
                    ? L.T("wizard.summary_cancelled", "Tarama kullanıcı tarafından durduruldu.")
                    : res.Details;
                _lblDiagnosticsSummary.ForeColor = ThemeAmber;
            }
            else if (res.Success)
            {
                _lblDiagnosticsSummary.Text = string.IsNullOrEmpty(res.Details)
                    ? L.T("wizard.summary_applied", "En uygun hafif ayar bulundu ve uygulandı.")
                    : res.Details;
                _lblDiagnosticsSummary.ForeColor = ThemeEmerald;
            }
            else
            {
                string baseFail = string.IsNullOrEmpty(res.Details)
                    ? L.T("wizard.summary_none", "Çalışan bir bypass kademesi bulunamadı.")
                    : res.Details;
                _lblDiagnosticsSummary.Text = baseFail + L.T("wizard.summary_none_hint", " (Antivirüs/Defender veya ağ bağlantısını kontrol edin.)");
                _lblDiagnosticsSummary.ForeColor = ThemeAmber;
            }
            _toolTip.SetToolTip(_lblDiagnosticsSummary, _lblDiagnosticsSummary.Text);
        }

        private int SelectDnsOptionFromStrategy(string dnsEndpoint, bool useDohProxy, string dohEndpointUrl)
        {
            if (useDohProxy)
            {
                string normDohUrl = DpiEngine.NormalizeDohEndpointUrl(dohEndpointUrl);
                if (!string.IsNullOrEmpty(normDohUrl))
                {
                    for (int i = 0; i < _cboDns.Items.Count; i++)
                    {
                        DnsOption opt = _cboDns.Items[i] as DnsOption;
                        if (opt != null &&
                            opt.UseDohProxy &&
                            !string.IsNullOrEmpty(opt.DohEndpointUrl) &&
                            string.Equals(opt.DohEndpointUrl, normDohUrl, StringComparison.OrdinalIgnoreCase))
                        {
                            return i;
                        }
                    }
                }

                string normDohIp = string.IsNullOrEmpty(dnsEndpoint) ? string.Empty : dnsEndpoint.Trim();
                if (normDohIp.EndsWith(":53", StringComparison.Ordinal))
                {
                    normDohIp = normDohIp.Substring(0, normDohIp.Length - 3);
                }
                if (!string.IsNullOrEmpty(normDohIp))
                {
                    for (int i = 0; i < _cboDns.Items.Count; i++)
                    {
                        DnsOption opt = _cboDns.Items[i] as DnsOption;
                        if (opt != null &&
                            opt.UseDohProxy &&
                            string.Equals(opt.Ip, normDohIp, StringComparison.OrdinalIgnoreCase))
                        {
                            return i;
                        }
                    }
                }

                for (int i = 0; i < _cboDns.Items.Count; i++)
                {
                    DnsOption opt = _cboDns.Items[i] as DnsOption;
                    if (opt != null && opt.UseDohProxy)
                    {
                        return i;
                    }
                }
                return -1;
            }

            string normalized = string.IsNullOrEmpty(dnsEndpoint) ? "1.1.1.1" : dnsEndpoint.Trim();
            if (normalized.EndsWith(":53", StringComparison.Ordinal))
            {
                normalized = normalized.Substring(0, normalized.Length - 3);
            }

            int presetIdx = FindDnsComboIndex(normalized, false);
            if (presetIdx >= 0)
            {
                return presetIdx;
            }

            for (int i = 0; i < _cboDns.Items.Count; i++)
            {
                DnsOption opt = _cboDns.Items[i] as DnsOption;
                if (opt != null &&
                    !opt.UseDohProxy &&
                    string.Equals(opt.EndpointString, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            IPAddress addr;
            int port;
            if (NetworkTools.ParseDnsEndpoint(normalized, out addr, out port))
            {
                string canonical = port == 53 ? addr.ToString() : string.Format("{0}:{1}", addr, port);
                _customDnsSpec = canonical;
                int customIdx = UpsertCustomDnsOption(addr.ToString(), (ushort)port, canonical);
                RebuildTrayDnsSubmenu();
                return customIdx;
            }

            return -1;
        }

        private void SetHeaderConfigControlsEnabled(bool enabled)
        {
            if (_cboProfile != null)
            {
                _cboProfile.Enabled = enabled;
            }
            if (_cboDns != null)
            {
                _cboDns.Enabled = enabled;
            }
            if (_btnCustomDns != null)
            {
                _btnCustomDns.Enabled = enabled;
            }
            if (_cboIspPreset != null)
            {
                _cboIspPreset.Enabled = enabled;
            }
            if (_btnApplyIspPreset != null)
            {
                _btnApplyIspPreset.Enabled = enabled;
            }
            if (_ispQuickButtons != null)
            {
                for (int i = 0; i < _ispQuickButtons.Count; i++)
                {
                    if (_ispQuickButtons[i] != null)
                    {
                        _ispQuickButtons[i].Enabled = enabled;
                    }
                }
            }
            if (_chkBlockQuic != null)
            {
                _chkBlockQuic.Enabled = enabled;
            }
            if (_chkEnableWhitelist != null)
            {
                _chkEnableWhitelist.Enabled = enabled;
            }
            if (_chkBlockNonEuRoblox != null)
            {
                _chkBlockNonEuRoblox.Enabled = enabled;
            }
            if (_cboScope != null)
            {
                _cboScope.Enabled = enabled;
            }
            CheckBox[] customChecks = GetAllCustomBypassCheckBoxes();
            for (int i = 0; i < customChecks.Length; i++)
            {
                if (customChecks[i] != null)
                {
                    customChecks[i].Enabled = enabled;
                }
            }
            if (_btnCopyPure != null) _btnCopyPure.Enabled = enabled;
            if (_btnCopyBalanced != null) _btnCopyBalanced.Enabled = enabled;
            if (_btnCopyClassic != null) _btnCopyClassic.Enabled = enabled;
            if (_btnCopyBadSeq != null) _btnCopyBadSeq.Enabled = enabled;
            if (_btnActivateCustom != null) _btnActivateCustom.Enabled = enabled;
            if (_btnAutoTune != null && !_benchmarkRunning && !_autoTuneRunning)
            {
                _btnAutoTune.Enabled = enabled;
            }
            if (_btnRunBenchmark != null && !_benchmarkRunning && !_autoTuneRunning)
            {
                _btnRunBenchmark.Enabled = enabled;
            }
            if (_trayToggleItem != null)
            {
                _trayToggleItem.Enabled = enabled;
            }
            if (_trayRestartItem != null)
            {
                _trayRestartItem.Enabled = enabled;
            }
            if (_trayProfileMenu != null)
            {
                _trayProfileMenu.Enabled = enabled;
            }
            if (_trayDnsMenu != null)
            {
                _trayDnsMenu.Enabled = enabled;
            }
        }

        private int FindProfileComboIndex(DpiMode mode)
        {
            DpiMode target = (mode == DpiMode.FilteredRobloxDiscord) ? DpiMode.ZeroStutterAutoTtl : mode;
            for (int i = 0; i < _cboProfile.Items.Count; i++)
            {
                ProfileOption opt = _cboProfile.Items[i] as ProfileOption;
                if (opt != null && opt.Mode == target)
                {
                    return i;
                }
            }
            return -1;
        }

        private void ExportSupportReport()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = L.T("dlg.report.title", "Tanı ve Destek Raporunu Dışa Aktar");
                sfd.Filter = L.T("dlg.report.filter", "Metin Raporu (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*");
                sfd.FileName = string.Format("VeloDPI-Rapor-{0:yyyyMMdd-HHmm}.txt", DateTime.Now);

                if (sfd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    FlushLogQueue();
                    DpiStatsSnapshot snap = _engine.GetSnapshot();
                    RobloxServerInfo srv = _lastRobloxServerInfo;
                    if (srv == null)
                    {
                        try { srv = NetworkTools.GetLatestRobloxServer(); } catch { srv = null; }
                    }

                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("=== VeloDPI v" + AppVersion + " Destek & Tanı Raporu ===");
                    sb.AppendLine("Oluşturulma: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    sb.AppendLine("Çalışma Profili: " + _cboProfile.Text);
                    sb.AppendLine("DNS Ayarı: " + _cboDns.Text);
                    sb.AppendLine("Ayarlar: IPv6Koruma=True, DiscordRTC=True, DinamikSNI=True, DinamikSahteTLS=True, SessizOyunModu=True" +
                        ", QuicDrop=" + _chkBlockQuic.Checked +
                        ", Whitelist=" + _chkEnableWhitelist.Checked +
                        ", OtoOnarim=" + _chkAutoHeal.Checked +
                        ", OyunModu=" + _chkGameMode.Checked +
                        ", OyunOtoDurdur=" + _chkGameModeAutoStop.Checked +
                        ", IlkGecendeDur=" + _chkStopOnFirstPass.Checked);

                    if (snap != null)
                    {
                        sb.AppendLine(string.Format(
                            "Motor Telemetri: Çalışıyor={0}, TLS={1}, HTTP={2}, Sahte={3}, Muaf={4}, Tekrar={5}, Kayıp=%{6:0.0}, DNS={7}, IPv6={8}, RTC={9}, QUIC={10}, DoHYedek={11}, AktifDoH={12}, Paket={13}, Bayt={14}, SonSNI={15}",
                            snap.IsRunning,
                            snap.TlsHandshakesFragmented,
                            snap.HttpRequestsFragmented,
                            snap.FakePacketsSent,
                            snap.WhitelistedBypassCount,
                            snap.TcpRetransmissions,
                            _lastCdnLossPercent,
                            snap.DnsQueriesRedirected,
                            snap.Ipv6DnsBlocked,
                            snap.DiscordVoiceDesyncs,
                            snap.QuicInitialsBlocked,
                            snap.DohFailoverSwitches,
                            string.IsNullOrEmpty(snap.ActiveDohEndpoint) ? "-" : snap.ActiveDohEndpoint,
                            snap.TotalPacketsProcessed,
                            snap.TotalBytesProcessed,
                            string.IsNullOrEmpty(snap.LastSniDomain) ? "-" : snap.LastSniDomain));
                    }

                    if (srv != null)
                    {
                        sb.AppendLine("Roblox Sunucu: " + SanitizeText(srv.StatusText));
                    }

                    if (_lastDiagRows != null && _lastDiagRows.Count > 0)
                    {
                        sb.AppendLine();
                        sb.AppendLine("--- Bağlantı Tanısı Sonuçları ---");
                        for (int i = 0; i < _lastDiagRows.Count; i++)
                        {
                            DiagnosticCheckRow d = _lastDiagRows[i];
                            sb.AppendLine(string.Format("[{0}] {1}: {2} | Öneri: {3}",
                                d.Passed ? "OK" : "UYARI",
                                d.CheckName,
                                SanitizeText(d.Details),
                                SanitizeText(d.Recommendation)));
                        }
                    }

                    if (_lastRegionRows != null && _lastRegionRows.Count > 0)
                    {
                        sb.AppendLine();
                        sb.AppendLine("--- Bölge Ping & Jitter ---");
                        for (int i = 0; i < _lastRegionRows.Count; i++)
                        {
                            RegionPingRow r = _lastRegionRows[i];
                            sb.AppendLine(string.Format("{0} ({1} -> {2}): Ping={3} ms, Jitter={4} ms, {5}",
                                r.RegionName,
                                r.TargetHost,
                                r.ResolvedIp,
                                r.PingMs.HasValue ? r.PingMs.Value.ToString() : "-",
                                r.JitterMs.HasValue ? r.JitterMs.Value.ToString() : "-",
                                r.StatusText));
                        }
                    }

                    if (_lastStrategyRows != null && _lastStrategyRows.Count > 0)
                    {
                        sb.AppendLine();
                        sb.AppendLine("--- Kademeli En Hafif Bypass Tarama Sonuçları ---");
                        for (int i = 0; i < _lastStrategyRows.Count; i++)
                        {
                            StrategyTestRow s = _lastStrategyRows[i];
                            sb.AppendLine(string.Format("{0}{1} [{2} | {3}]: {4}/{5}, {6} ms — {7}",
                                s.SelectedAsWinner ? "[SEÇİLDİ] " : string.Empty,
                                s.ProfileName,
                                string.IsNullOrEmpty(s.SpeedImpact) ? "-" : s.SpeedImpact,
                                string.IsNullOrEmpty(s.DnsSummary) ? "-" : s.DnsSummary,
                                s.PassedCount,
                                s.TotalCount,
                                s.AvgHandshakeMs,
                                SanitizeText(s.Summary)));
                        }
                    }

                    sb.AppendLine();
                    sb.AppendLine("--- Temizlenmiş Motor Günlüğü ---");
                    sb.AppendLine(SanitizeText(_rtbLog.Text));

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(false));
                    QueueLog("[OK] Destek & tanı raporu dışa aktarıldı.");
                    MessageBox.Show(L.T("dlg.report.saved", "Destek ve tanı raporu başarıyla dışa aktarıldı."), "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    string msg = SanitizeText(ex.Message);
                    QueueLog("[HATA] Rapor dışa aktarılamadı: " + msg);
                    MessageBox.Show(L.F("dlg.report.err_fmt", msg), L.T("dlg.error_title", "Hata"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SetDiagnosticsButtonsEnabled(bool enabled)
        {
            _btnRunDiagnostics.Enabled = enabled;
            _btnRunRegionPing.Enabled = enabled;
            _btnStrategyFinder.Enabled = enabled;
            if (_btnServerHistory != null)
            {
                _btnServerHistory.Enabled = enabled;
            }
            if (_btnQuickWizard != null)
            {
                _btnQuickWizard.Enabled = enabled;
            }
            if (_btnCompactWizard != null)
            {
                _btnCompactWizard.Enabled = enabled;
            }
            _btnExportReport.Enabled = enabled;
            if (!_updateCheckRunning)
            {
                _btnCheckUpdate.Enabled = enabled;
            }
        }

        private void RunUpdateCheckAsync(bool showDialogOnResult)
        {
            if (_updateCheckRunning || _isShuttingDown)
            {
                return;
            }

            _updateCheckRunning = true;
            _btnCheckUpdate.Enabled = false;
            ResizeActionButtonText(_btnCheckUpdate, L.T("update.checking_btn", "Kontrol Ediliyor..."), 158);
            if (_trayUpdateItem != null)
            {
                _trayUpdateItem.Enabled = false;
            }

            QueueLog("[GÜNCELLEME] GitHub üzerinden en son sürüm kontrol ediliyor...");

            Task.Run(delegate
            {
                UpdateCheckResult res = null;
                string err = null;
                try
                {
                    res = NetworkTools.CheckGitHubUpdate();
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        _updateCheckRunning = false;
                        _btnCheckUpdate.Enabled = !_diagRunning && !_strategyRunning;
                        ResizeActionButtonText(_btnCheckUpdate, "🔄 " + L.T("update.check_btn", "Güncelleme Kontrolü"), 158);
                        if (_trayUpdateItem != null)
                        {
                            _trayUpdateItem.Enabled = true;
                        }

                        if (!string.IsNullOrEmpty(err) || res == null)
                        {
                            string msg = SanitizeText(string.IsNullOrEmpty(err) ? L.T("nt.update.failed", "Güncelleme bilgisi alınamadı.") : err);
                            _lblDiagnosticsSummary.Text = L.F("update.summary_err_fmt", msg);
                            _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                            QueueLog("[UYARI] Güncelleme kontrolü başarısız: " + msg);
                            if (showDialogOnResult)
                            {
                                MessageBox.Show(L.F("update.err_dialog_fmt", msg), "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            return;
                        }

                        if (!string.IsNullOrEmpty(res.ErrorMessage))
                        {
                            _lblDiagnosticsSummary.Text = L.F("update.summary_err_fmt", res.ErrorMessage);
                            _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                            QueueLog("[UYARI] Güncelleme kontrolü: " + res.ErrorMessage);
                            if (showDialogOnResult)
                            {
                                MessageBox.Show(L.F("update.err_dialog_fmt", res.ErrorMessage), "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            return;
                        }

                        if (res.HasUpdate)
                        {
                            string updateText = L.F("update.summary_available_fmt", res.LatestVersion, res.CurrentVersion);
                            _lblDiagnosticsSummary.Text = updateText;
                            _lblDiagnosticsSummary.ForeColor = ThemeEmerald;
                            QueueLog("[OK] " + updateText);

                            if (showDialogOnResult)
                            {
                                bool hasZipAsset = !string.IsNullOrEmpty(res.DownloadUrl) &&
                                                   res.DownloadUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
                                                   res.DownloadUrl.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);

                                if (hasZipAsset)
                                {
                                    DialogResult dr = MessageBox.Show(
                                        string.Format(
                                            "VeloDPI v{1} ({0} -> {1})\n\n{2}",
                                            res.CurrentVersion,
                                            res.LatestVersion,
                                            L.T("update.install_prompt", "Yeni sürüm indirilsin ve otomatik kurulsun mu?")),
                                        "VeloDPI",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Information);

                                    if (dr == DialogResult.Yes)
                                    {
                                        DownloadAndApplyUpdateAsync(res.DownloadUrl, res.LatestVersion);
                                    }
                                }
                                else
                                {
                                    DialogResult dr = MessageBox.Show(
                                        L.F("update.browser_prompt_fmt", res.CurrentVersion, res.LatestVersion),
                                        L.T("update.available_title", "Güncelleme Mevcut"),
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Information);

                                    if (dr == DialogResult.Yes)
                                    {
                                        string targetUrl = !string.IsNullOrEmpty(res.ReleaseUrl) ? res.ReleaseUrl : res.DownloadUrl;
                                        if (!string.IsNullOrEmpty(targetUrl) && targetUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                                        {
                                            try
                                            {
                                                Process.Start(new ProcessStartInfo(targetUrl) { UseShellExecute = true });
                                            }
                                            catch
                                            {
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            string upToDateText = string.Format("{0} (v{1})", L.T("update.up_to_date", "Güncel sürümü kullanıyorsunuz."), res.CurrentVersion);
                            _lblDiagnosticsSummary.Text = upToDateText;
                            _lblDiagnosticsSummary.ForeColor = ThemeEmerald;
                            QueueLog("[OK] " + upToDateText);

                            if (showDialogOnResult)
                            {
                                MessageBox.Show(upToDateText, L.T("update.check_btn", "Güncelleme Kontrolü"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }));
                }
                catch
                {
                }
            });
        }

        private void DownloadAndApplyUpdateAsync(string downloadUrl, string latestVersion)
        {
            if (_updateCheckRunning || string.IsNullOrEmpty(downloadUrl))
            {
                return;
            }

            _updateCheckRunning = true;
            _btnCheckUpdate.Enabled = false;
            _btnCheckUpdate.Text = L.T("update.downloading", "Güncelleme indiriliyor...");
            if (_trayUpdateItem != null)
            {
                _trayUpdateItem.Enabled = false;
            }

            _lblDiagnosticsSummary.Text = L.T("update.downloading", "Güncelleme indiriliyor...") + " (0%)";
            _lblDiagnosticsSummary.ForeColor = ThemeBlue;
            QueueLog(string.Format("[GÜNCELLEME] v{0} indiriliyor: {1}", latestVersion ?? "?", downloadUrl));

            Action<int> onProgress = delegate(int pct)
            {
                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }
                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }
                        _btnCheckUpdate.Text = string.Format("{0} ({1}%)", L.T("update.downloading_short", "İndiriliyor..."), pct);
                        _lblDiagnosticsSummary.Text = string.Format("{0} ({1}%)", L.T("update.downloading", "Güncelleme indiriliyor..."), pct);
                    }));
                }
                catch
                {
                }
            };

            Task.Run(delegate
            {
                UpdateDownloadResult dlRes = null;
                string err = null;
                try
                {
                    Task<UpdateDownloadResult> dlTask = AutoUpdater.DownloadAndStageUpdateAsync(downloadUrl, null, onProgress);
                    dlRes = dlTask.GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }

                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return;
                }

                try
                {
                    this.BeginInvoke(new Action(delegate
                    {
                        if (_isShuttingDown || this.IsDisposed)
                        {
                            return;
                        }

                        if (!string.IsNullOrEmpty(err) || dlRes == null || !dlRes.Success)
                        {
                            _updateCheckRunning = false;
                            _btnCheckUpdate.Enabled = !_diagRunning && !_strategyRunning;
                            ResizeActionButtonText(_btnCheckUpdate, "🔄 " + L.T("update.check_btn", "Güncelleme Kontrolü"), 158);
                            if (_trayUpdateItem != null)
                            {
                                _trayUpdateItem.Enabled = true;
                            }

                            string failMsg = SanitizeText(
                                !string.IsNullOrEmpty(err)
                                    ? err
                                    : (dlRes != null && !string.IsNullOrEmpty(dlRes.Message) ? dlRes.Message : L.T("update.download_failed", "Güncelleme indirilemedi.")));
                            _lblDiagnosticsSummary.Text = failMsg;
                            _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                            QueueLog("[UYARI] Otomatik güncelleme başarısız: " + failMsg);
                            MessageBox.Show(failMsg, "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        QueueLog("[GÜNCELLEME] Paket hazırlandı; motor durduruluyor ve güncelleme uygulanıyor...");
                        if (_engine != null && _engine.IsRunning)
                        {
                            TryExportWarmDohCache();
                            _engine.Stop();
                        }

                        string launchErr;
                        bool launched = AutoUpdater.LaunchSelfReplaceAndRestart(dlRes.StagingDir, Application.ExecutablePath, out launchErr);
                        if (!launched)
                        {
                            _updateCheckRunning = false;
                            _btnCheckUpdate.Enabled = !_diagRunning && !_strategyRunning;
                            ResizeActionButtonText(_btnCheckUpdate, "🔄 " + L.T("update.check_btn", "Güncelleme Kontrolü"), 158);
                            if (_trayUpdateItem != null)
                            {
                                _trayUpdateItem.Enabled = true;
                            }

                            string launchMsg = SanitizeText(string.IsNullOrEmpty(launchErr) ? L.T("update.launch_failed", "Güncelleyici başlatılamadı.") : launchErr);
                            _lblDiagnosticsSummary.Text = launchMsg;
                            _lblDiagnosticsSummary.ForeColor = ThemeAmber;
                            QueueLog("[HATA] " + launchMsg);
                            MessageBox.Show(launchMsg, "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (_notifyIcon != null)
                        {
                            _notifyIcon.Visible = false;
                        }
                        Application.Exit();
                    }));
                }
                catch
                {
                }
            });
        }

        private void RefreshLatencyTweaksButton()
        {
            if (_btnLatencyTweaks == null)
            {
                return;
            }

            try
            {
                LatencyTweaksStatus st = NetworkTools.GetWindowsLatencyTweaksStatus();
                if (st != null && st.IsApplied)
                {
                    ResizeActionButtonText(_btnLatencyTweaks, L.T("settings.btn.tweaks_active", "⚡ Windows Ağ Hızlandırma: Aktif (Geri Al)"), 220);
                    _btnLatencyTweaks.BackColor = ThemeEmeraldDark;
                }
                else
                {
                    ResizeActionButtonText(_btnLatencyTweaks, L.T("settings.btn.tweaks_apply", "⚡ Windows Ağ Hızlandırma: Uygula"), 220);
                    _btnLatencyTweaks.BackColor = ThemeBlueDark;
                }
            }
            catch
            {
                ResizeActionButtonText(_btnLatencyTweaks, L.T("settings.btn.tweaks_short", "⚡ Windows Ağ Hızlandırma"), 190);
                _btnLatencyTweaks.BackColor = ThemeBlueDark;
            }
        }

        private void ToggleWindowsLatencyTweaks()
        {
            LatencyTweaksStatus st = NetworkTools.GetWindowsLatencyTweaksStatus();
            bool wantEnable = st == null || !st.IsApplied;

            string confirmMsg = wantEnable
                ? L.T("dlg.tweaks.confirm_enable")
                : L.T("dlg.tweaks.confirm_restore");

            if (MessageBox.Show(confirmMsg, L.T("dlg.tweaks.title", "Windows Ağ İnce Ayarı"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            string msg;
            bool ok = NetworkTools.ApplyWindowsLatencyTweaks(wantEnable, out msg);
            RefreshLatencyTweaksButton();

            string safeMsg = SanitizeText(string.IsNullOrEmpty(msg) ? (ok ? L.T("dlg.tweaks.done", "İşlem tamamlandı.") : L.T("dlg.tweaks.failed", "İşlem başarısız.")) : msg);
            QueueLog((ok ? "[OK] " : "[HATA] ") + safeMsg);
            MessageBox.Show(safeMsg, L.T("dlg.tweaks.title", "Windows Ağ İnce Ayarı"), MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void ShowDefenderGuideDialog()
        {
            using (Font dlgFont = new Font("Segoe UI", 9.0F, FontStyle.Regular))
            using (Form dlg = new Form())
            {
                dlg.Text = L.T("dlg.defender.title", "Windows Güvenliği (Defender) İstisna Rehberi");
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ClientSize = new Size(Dpi(500), Dpi(230));
                dlg.BackColor = ThemeSurface;
                dlg.ForeColor = ThemeText;
                dlg.Font = dlgFont;
                dlg.HandleCreated += delegate(object sender, EventArgs e)
                {
                    ApplyDarkTitleBar(dlg.Handle);
                };

                Label lblGuide = new Label();
                lblGuide.UseMnemonic = false;
                lblGuide.Text = L.T("dlg.defender.body", NetworkTools.GetWindowsDefenderGuideText());
                lblGuide.ForeColor = ThemeText;
                lblGuide.Location = new Point(Dpi(16), Dpi(16));
                lblGuide.Size = new Size(Dpi(468), Dpi(142));
                lblGuide.BackColor = Color.Transparent;

                Button btnClose = CreateActionButton(L.T("dlg.defender.close_btn", "Kapat"), ThemeHover, 96, 32);
                btnClose.Location = new Point(Dpi(484) - btnClose.Width, Dpi(176));
                btnClose.DialogResult = DialogResult.Cancel;

                Button btnOpenSec = CreateActionButton(L.T("dlg.defender.open_btn", "🛡️ Windows Güvenliği'ni Aç"), ThemeBlue, 200, 32);
                btnOpenSec.Location = new Point(btnClose.Left - Dpi(10) - btnOpenSec.Width, Dpi(176));
                btnOpenSec.Click += delegate(object sender, EventArgs e)
                {
                    string err;
                    if (!NetworkTools.OpenWindowsDefenderSettings(out err))
                    {
                        MessageBox.Show(L.F("dlg.defender.open_err_fmt", SanitizeText(err)), L.T("dlg.info_title", "Bilgi"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                dlg.CancelButton = btnClose;
                dlg.Controls.Add(lblGuide);
                dlg.Controls.Add(btnOpenSec);
                dlg.Controls.Add(btnClose);
                dlg.ShowDialog(this);
            }
        }

        private void ExportProfileToFile()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = L.T("dlg.profile.export_title", "Profil ve Alan Adı Listesini Dışa Aktar");
                sfd.Filter = L.T("dlg.profile.filter", "VeloDPI Profil (*.json)|*.json|Tüm Dosyalar (*.*)|*.*");
                sfd.FileName = "VeloDPI-Profil.json";

                if (sfd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    List<string> domains = _editingWhitelist ? ReadBlacklistLinesForExport() : ParseDomainLinesFromEditor();
                    string json = BuildSettingsJsonText(domains);
                    File.WriteAllText(sfd.FileName, json, new UTF8Encoding(false));
                    QueueLog(string.Format("[OK] Profil dışa aktarıldı ({0} alan adı).", domains.Count));
                    MessageBox.Show(L.T("dlg.profile.exported", "Profil ve alan adı listesi başarıyla dışa aktarıldı."), "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    string msg = SanitizeText(ex.Message);
                    QueueLog("[HATA] Profil dışa aktarılamadı: " + msg);
                    MessageBox.Show(L.F("dlg.profile.export_err_fmt", msg), L.T("dlg.error_title", "Hata"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private List<string> ReadBlacklistLinesForExport()
        {
            List<string> result = new List<string>();
            try
            {
                if (!File.Exists(_blacklistPath))
                {
                    return result;
                }
                string[] lines = File.ReadAllLines(_blacklistPath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string trimmed = lines[i] != null ? lines[i].Trim() : string.Empty;
                    if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("#"))
                    {
                        result.Add(trimmed);
                    }
                }
            }
            catch
            {
            }
            return result;
        }

        private void ImportProfileFromFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = L.T("dlg.profile.import_title", "Profil Dosyası İçe Aktar");
                ofd.Filter = L.T("dlg.profile.filter", "VeloDPI Profil (*.json)|*.json|Tüm Dosyalar (*.*)|*.*");

                if (ofd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    string json = File.ReadAllText(ofd.FileName, Encoding.UTF8);
                    _isInitializing = true;
                    _pendingCompactMode = _isCompactMode;
                    ApplyJsonSettings(json);

                    List<string> importedDomains;
                    bool savedImportedDomains = false;
                    if (TryParseJsonStringArray(json, "Domains", out importedDomains) && importedDomains.Count > 0)
                    {
                        if (_editingWhitelist)
                        {
                            _editingWhitelist = false;
                            UpdateEditorModeButtons();
                        }
                        string normalizedDomains = string.Join(Environment.NewLine, importedDomains.ToArray()) + Environment.NewLine;
                        _txtDomainList.Text = normalizedDomains;
                        UpdateDomainCountLabel();

                        try
                        {
                            string listDir = Path.GetDirectoryName(_blacklistPath);
                            if (!string.IsNullOrEmpty(listDir) && !Directory.Exists(listDir))
                            {
                                Directory.CreateDirectory(listDir);
                            }
                            File.WriteAllText(_blacklistPath, normalizedDomains, new UTF8Encoding(false));
                            savedImportedDomains = true;
                        }
                        catch
                        {
                        }
                    }
                    _isInitializing = false;

                    if (_pendingCompactMode != _isCompactMode)
                    {
                        ApplyCompactMode(_pendingCompactMode);
                    }
                    SetMiniOverlayVisible(_chkMiniOverlay != null && _chkMiniOverlay.Checked);

                    SavePreferences();
                    if (_chkBlockNonEuRoblox != null && _engine != null)
                    {
                        _engine.BlockNonEuRobloxServers = _chkBlockNonEuRoblox.Checked;
                    }
                    SyncCustomCheckboxesFromOptions();
                    ApplyLocalization();
                    RebuildTrayDnsSubmenu();
                    SyncTraySelectionMenus();
                    UpdateSniSubtitleLabel();
                    SyncCompactViewLabels();

                    _gameAbsentTicks = 0;
                    if (_chkGameMode.Checked)
                    {
                        _gameDetectTimer.Start();
                    }
                    else
                    {
                        _startedByGameMode = false;
                        _gameDetectTimer.Stop();
                    }

                    QueueLog("[OK] Profil ayarları içe aktarıldı.");
                    if (_engine.IsRunning)
                    {
                        TryExportWarmDohCache();
                        _engine.Stop();
                        StartEngineInternal(false);
                    }
                    else
                    {
                        TriggerBackgroundCdnPing();
                    }

                    string doneMsg = savedImportedDomains
                        ? L.T("dlg.profile.imported_with_domains", "Profil ve alan adı listesi başarıyla içe aktarıldı ve kaydedildi.")
                        : L.T("dlg.profile.imported", "Profil başarıyla içe aktarıldı.");
                    MessageBox.Show(doneMsg, "VeloDPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    _isInitializing = false;
                    string msg = SanitizeText(ex.Message);
                    QueueLog("[HATA] Profil içe aktarılamadı: " + msg);
                    MessageBox.Show(L.F("dlg.profile.import_err_fmt", msg), L.T("dlg.error_title", "Hata"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshCountryPacksDropdown()
        {
            if (_cboCountryPack == null)
            {
                return;
            }

            string prevId = null;
            CountryPack current = _cboCountryPack.SelectedItem as CountryPack;
            if (current != null)
            {
                prevId = current.Id;
            }

            List<CountryPack> packs = CountryPacks.DiscoverAll(AppDomain.CurrentDomain.BaseDirectory);
            _cboCountryPack.BeginUpdate();
            try
            {
                _cboCountryPack.Items.Clear();
                if (packs.Count == 0)
                {
                    _cboCountryPack.Items.Add(L.T("country.empty", "(lists\\countries\\*.txt bulunamadı)"));
                    _cboCountryPack.SelectedIndex = 0;
                    if (_btnLoadCountryPack != null) _btnLoadCountryPack.Enabled = false;
                }
                else
                {
                    int restoreIdx = 0;
                    for (int i = 0; i < packs.Count; i++)
                    {
                        _cboCountryPack.Items.Add(packs[i]);
                        if (!string.IsNullOrEmpty(prevId) && string.Equals(packs[i].Id, prevId, StringComparison.OrdinalIgnoreCase))
                        {
                            restoreIdx = i;
                        }
                    }
                    _cboCountryPack.SelectedIndex = restoreIdx;
                    if (_btnLoadCountryPack != null) _btnLoadCountryPack.Enabled = true;
                }
            }
            finally
            {
                _cboCountryPack.EndUpdate();
            }
        }

        private void LoadSelectedCountryPack()
        {
            if (_cboCountryPack == null)
            {
                return;
            }

            CountryPack pack = _cboCountryPack.SelectedItem as CountryPack;
            if (pack == null || string.IsNullOrEmpty(pack.FilePath) || !File.Exists(pack.FilePath))
            {
                RefreshCountryPacksDropdown();
                return;
            }

            try
            {
                if (_editingWhitelist)
                {
                    _editingWhitelist = false;
                    UpdateEditorModeButtons();
                }

                string raw = File.ReadAllText(pack.FilePath, Encoding.UTF8);
                _txtDomainList.Text = NormalizeLineEndings(raw);
                UpdateDomainCountLabel();
                QueueLog(L.F("country.loaded_log_fmt", pack.GetDisplayName(L.CurrentLanguage), pack.DomainCount));
            }
            catch (Exception ex)
            {
                QueueLog("[HATA] Ülke paketi okunamadı: " + ex.Message);
            }
        }

        private void ApplyDomainPreset(int presetKind)
        {
            if (_editingWhitelist)
            {
                _editingWhitelist = false;
                UpdateEditorModeButtons();
            }

            string presetName;
            string content;

            if (presetKind == 1)
            {
                presetName = "Sadece Roblox";
                content = string.Join(Environment.NewLine, DefaultRobloxDomains) + Environment.NewLine;
            }
            else if (presetKind == 3)
            {
                presetName = "Sadece Discord";
                content = string.Join(Environment.NewLine, DefaultDiscordDomains) + Environment.NewLine;
            }
            else if (presetKind == 2)
            {
                presetName = "Türkiye Genel";
                if (File.Exists(_turkeyBlacklistPath))
                {
                    try
                    {
                        content = File.ReadAllText(_turkeyBlacklistPath, Encoding.UTF8);
                    }
                    catch
                    {
                        content = BuildCombinedDomainsText(true);
                    }
                }
                else
                {
                    content = BuildCombinedDomainsText(true);
                }
            }
            else
            {
                presetName = "Roblox+Discord";
                content = BuildCombinedDomainsText(false);
            }

            _txtDomainList.Text = NormalizeLineEndings(content);
            UpdateDomainCountLabel();
            QueueLog(string.Format("[BİLGİ] \"{0}\" hazır paketi editöre yüklendi. Uygulamak için 'Listeyi Kaydet' butonuna tıklayın.", presetName));
        }

        private static string NormalizeLineEndings(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            return text.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", Environment.NewLine);
        }

        private static string BuildCombinedDomainsText(bool includeTurkeyExtras)
        {
            List<string> list = new List<string>(DefaultRobloxDomains.Length + DefaultDiscordDomains.Length + DefaultTurkeyExtraDomains.Length);
            list.AddRange(DefaultRobloxDomains);
            list.AddRange(DefaultDiscordDomains);
            if (includeTurkeyExtras)
            {
                list.AddRange(DefaultTurkeyExtraDomains);
            }
            return string.Join(Environment.NewLine, list.ToArray()) + Environment.NewLine;
        }

        private List<string> ParseDomainLinesFromEditor()
        {
            string[] rawLines = _txtDomainList.Text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
            List<string> cleanLines = new List<string>(rawLines.Length);
            for (int i = 0; i < rawLines.Length; i++)
            {
                string trimmed = rawLines[i].Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    cleanLines.Add(trimmed);
                }
            }
            return cleanLines;
        }

        private void UpdateEditorModeButtons()
        {
            if (_btnEditBlacklist != null)
            {
                _btnEditBlacklist.BackColor = _editingWhitelist ? ThemeHover : ThemeBlue;
            }
            if (_btnEditWhitelist != null)
            {
                _btnEditWhitelist.BackColor = _editingWhitelist ? ThemeEmeraldDark : ThemeHover;
            }

            bool showPresets = !_editingWhitelist;
            if (_lblPresets != null) _lblPresets.Visible = showPresets;
            if (_btnPresetRobloxDiscord != null) _btnPresetRobloxDiscord.Visible = showPresets;
            if (_btnPresetRobloxOnly != null) _btnPresetRobloxOnly.Visible = showPresets;
            if (_btnPresetDiscordOnly != null) _btnPresetDiscordOnly.Visible = showPresets;
            if (_btnPresetTurkiyeGenel != null) _btnPresetTurkiyeGenel.Visible = showPresets;
            if (_lblPresetHint != null) _lblPresetHint.Visible = showPresets;
            if (_panelCountryPackBar != null) _panelCountryPackBar.Visible = showPresets;
            if (_lblWhitelistInfo != null) _lblWhitelistInfo.Visible = _editingWhitelist;
        }

        private void LoadDomainList(bool logAction)
        {
            string targetPath = _editingWhitelist ? _whitelistPath : _blacklistPath;
            string relDisplay = _editingWhitelist ? RelativeWhitelistDisplay : RelativeBlacklistDisplay;
            string listKindName = _editingWhitelist
                ? L.T("domains.kind_whitelist", "Hariç tutma (Whitelist) listesi")
                : L.T("domains.kind_blacklist", "Alan adı listesi");

            try
            {
                if (!File.Exists(targetPath))
                {
                    _txtDomainList.Text = string.Empty;
                    _lblDomainCount.Text = L.F("domains.missing_fmt", relDisplay);
                    if (logAction)
                    {
                        QueueLog("[UYARI] " + listKindName + " dosyası bulunamadı: " + relDisplay);
                    }
                    return;
                }

                string content = File.ReadAllText(targetPath, Encoding.UTF8);
                _txtDomainList.Text = NormalizeLineEndings(content);
                UpdateDomainCountLabel();

                if (logAction)
                {
                    QueueLog("[OK] " + listKindName + " diskten yenilendi.");
                }
            }
            catch (Exception ex)
            {
                if (logAction)
                {
                    QueueLog("[HATA] " + listKindName + " okunamadı: " + ex.Message);
                }
                MessageBox.Show(L.F("dlg.domains.read_err_fmt", listKindName, SanitizeText(ex.Message)), L.T("dlg.error_title", "Hata"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveDomainList()
        {
            string targetPath = _editingWhitelist ? _whitelistPath : _blacklistPath;
            string listKindName = _editingWhitelist
                ? L.T("domains.kind_whitelist", "Hariç tutma (Whitelist) listesi")
                : L.T("domains.kind_blacklist", "Alan adı listesi");

            try
            {
                string dir = Path.GetDirectoryName(targetPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                List<string> cleanLines = ParseDomainLinesFromEditor();
                string normalized = string.Join(Environment.NewLine, cleanLines.ToArray());
                if (cleanLines.Count > 0)
                {
                    normalized += Environment.NewLine;
                }

                File.WriteAllText(targetPath, normalized, new UTF8Encoding(false));
                _txtDomainList.Text = normalized;
                UpdateDomainCountLabel();

                QueueLog(string.Format("[OK] {0} kaydedildi ({1} satır).", listKindName, cleanLines.Count));

                if (_editingWhitelist)
                {
                    if (_engine.IsRunning)
                    {
                        _engine.ReloadExcludeList(_whitelistPath);
                    }
                    MessageBox.Show(
                        L.F("dlg.domains.saved_whitelist_fmt", cleanLines.Count, _engine.IsRunning ? L.T("dlg.domains.saved_whitelist_live_suffix", " ve canlı motora uygulandı") : string.Empty),
                        "VeloDPI",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else if (_engine.IsRunning && GetSelectedMode() == DpiMode.FilteredRobloxDiscord)
                {
                    _engine.ReloadBlacklist(_blacklistPath);
                    MessageBox.Show(
                        L.F("dlg.domains.saved_live_fmt", cleanLines.Count),
                        "VeloDPI",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        L.F("dlg.domains.saved_fmt", cleanLines.Count),
                        "VeloDPI",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                QueueLog("[HATA] " + listKindName + " kaydedilemedi: " + ex.Message);
                MessageBox.Show(L.F("dlg.domains.save_err_fmt", SanitizeText(ex.Message)), L.T("dlg.error_title", "Hata"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformQuickAddDomain()
        {
            if (_txtQuickAddDomain == null || _txtDomainList == null)
            {
                return;
            }

            string raw = _txtQuickAddDomain.Text;
            string cleanDomain = NetworkTools.ExtractCleanDomainFromInput(raw);
            if (string.IsNullOrEmpty(cleanDomain))
            {
                QueueLog("[LİSTE] Geçersiz URL veya alan adı girildi; ekleme yapılmadı.");
                _txtQuickAddDomain.Focus();
                _txtQuickAddDomain.SelectAll();
                return;
            }

            List<string> existing = ParseDomainLinesFromEditor();
            for (int i = 0; i < existing.Count; i++)
            {
                string line = existing[i];
                if (!line.StartsWith("#") && string.Equals(line, cleanDomain, StringComparison.OrdinalIgnoreCase))
                {
                    QueueLog(string.Format("[LİSTE] Alan adı zaten listede mevcut: {0}", cleanDomain));
                    _txtQuickAddDomain.Text = string.Empty;
                    SelectDomainMatchInEditor(cleanDomain, true);
                    return;
                }
            }

            string curText = _txtDomainList.Text ?? string.Empty;
            if (curText.Length == 0)
            {
                _txtDomainList.Text = cleanDomain + Environment.NewLine;
            }
            else if (curText.EndsWith("\n"))
            {
                _txtDomainList.AppendText(cleanDomain + Environment.NewLine);
            }
            else
            {
                _txtDomainList.AppendText(Environment.NewLine + cleanDomain + Environment.NewLine);
            }

            _txtQuickAddDomain.Text = string.Empty;
            UpdateDomainCountLabel();
            UpdateDomainSearchMatches(false);
            QueueLog(string.Format("[LİSTE] Alan adı editöre eklendi: {0} (Kalıcı yapmak için 'Listeyi Kaydet'e basın.)", cleanDomain));
        }

        private void UpdateDomainSearchMatches(bool scrollToFirst)
        {
            if (_txtSearchDomain == null || _lblSearchMatch == null || _txtDomainList == null)
            {
                return;
            }

            string query = (_txtSearchDomain.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(query))
            {
                _lblSearchMatch.Text = L.F("domains.search_matches_fmt", 0);
                _lblSearchMatch.ForeColor = ThemeMuted;
                return;
            }

            int matchCount = SelectDomainMatchInEditor(query, scrollToFirst);
            _lblSearchMatch.Text = L.F("domains.search_matches_fmt", matchCount);
            _lblSearchMatch.ForeColor = matchCount > 0 ? ThemeEmerald : ThemeAmber;
        }

        private int SelectDomainMatchInEditor(string query, bool scrollToFirst)
        {
            if (_txtDomainList == null || string.IsNullOrEmpty(query))
            {
                return 0;
            }

            string text = _txtDomainList.Text ?? string.Empty;
            int matchCount = 0;
            int firstMatchStart = -1;
            int firstMatchLen = 0;

            int idx = 0;
            while (idx <= text.Length)
            {
                int nl = text.IndexOf('\n', idx);
                int rawEnd = (nl >= 0) ? nl : text.Length;
                int lineLen = rawEnd - idx;
                if (lineLen > 0 && text[idx + lineLen - 1] == '\r')
                {
                    lineLen--;
                }

                if (lineLen > 0)
                {
                    string line = text.Substring(idx, lineLen);
                    string trimmed = line.Trim();
                    if (trimmed.Length > 0 && trimmed.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        matchCount++;
                        if (firstMatchStart < 0)
                        {
                            int hitInLine = line.IndexOf(query, StringComparison.OrdinalIgnoreCase);
                            firstMatchStart = idx + (hitInLine >= 0 ? hitInLine : 0);
                            firstMatchLen = query.Length;
                        }
                    }
                }

                if (nl < 0)
                {
                    break;
                }
                idx = nl + 1;
            }

            if (scrollToFirst && firstMatchStart >= 0 && firstMatchLen > 0 && firstMatchStart + firstMatchLen <= _txtDomainList.TextLength)
            {
                _txtDomainList.SelectionStart = firstMatchStart;
                _txtDomainList.SelectionLength = firstMatchLen;
                _txtDomainList.ScrollToCaret();
            }

            return matchCount;
        }

        private void UpdateDomainCountLabel()
        {
            string[] lines = _txtDomainList.Text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            int count = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                string t = lines[i].Trim();
                if (!string.IsNullOrEmpty(t) && !t.StartsWith("#"))
                {
                    count++;
                }
            }
            string relDisplay = _editingWhitelist ? RelativeWhitelistDisplay : RelativeBlacklistDisplay;
            _lblDomainCount.Text = L.F("domains.count_fmt", relDisplay, count);
        }

        private void OnAutoStartCheckedChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            bool wantEnable = _chkAutoStart.Checked;
            string error;
            bool ok = NetworkTools.SetAutoStart(wantEnable, Application.ExecutablePath, out error);
            if (!ok)
            {
                _isInitializing = true;
                _chkAutoStart.Checked = !wantEnable;
                _isInitializing = false;

                string errMsg = SanitizeText(string.IsNullOrEmpty(error) ? L.T("dlg.autostart.task_err", "Görev Zamanlayıcı güncellenemedi.") : error);
                QueueLog("[HATA] Otomatik başlatma ayarı değiştirilemedi: " + errMsg);
                MessageBox.Show(
                    L.F("dlg.autostart.err_fmt", errMsg),
                    L.T("dlg.engine_error_title", "VeloDPI — Hata"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            QueueLog(wantEnable
                ? "[OK] Windows açılışında otomatik başlatma (Yönetici Görevi) etkinleştirildi."
                : "[BİLGİ] Windows açılışında otomatik başlatma devre dışı bırakıldı.");
        }

        private void LoadPreferences()
        {
            _pendingCompactMode = false;

            try
            {
                _chkAutoStart.Checked = NetworkTools.IsAutoStartEnabled();
            }
            catch
            {
                _chkAutoStart.Checked = false;
            }

            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(SettingsRegPath, false))
                {
                    if (key != null)
                    {
                        object customDnsObj = key.GetValue("CustomDns");
                        if (customDnsObj is string)
                        {
                            TryRestoreCustomDnsOption((string)customDnsObj);
                        }

                        object modeVal = key.GetValue("ProfileIndex");
                        if (modeVal is int)
                        {
                            int idx = (int)modeVal;
                            if (idx >= 0 && idx < _cboProfile.Items.Count)
                            {
                                _cboProfile.SelectedIndex = idx;
                            }
                        }

                        object dnsVal = key.GetValue("DnsIndex");
                        if (dnsVal is int)
                        {
                            int idx = (int)dnsVal;
                            if (idx >= 0 && idx < _cboDns.Items.Count)
                            {
                                _cboDns.SelectedIndex = idx;
                            }
                        }

                        object quicVal = key.GetValue("BlockQuicInitial");
                        if (quicVal is int)
                        {
                            _chkBlockQuic.Checked = ((int)quicVal) != 0;
                        }

                        object autoHealVal = key.GetValue("AutoHealNetwork");
                        if (autoHealVal is int)
                        {
                            _chkAutoHeal.Checked = ((int)autoHealVal) != 0;
                        }

                        object gameVal = key.GetValue("GameModeAutoStart");
                        if (gameVal is int)
                        {
                            _chkGameMode.Checked = ((int)gameVal) != 0;
                        }

                        object gameAutoStopVal = key.GetValue("GameModeAutoStop");
                        if (gameAutoStopVal is int)
                        {
                            _chkGameModeAutoStop.Checked = ((int)gameAutoStopVal) != 0;
                        }

                        object stopFirstVal = key.GetValue("StopOnFirstPass");
                        if (stopFirstVal is int)
                        {
                            _chkStopOnFirstPass.Checked = ((int)stopFirstVal) != 0;
                        }

                        object whitelistVal = key.GetValue("EnableWhitelist");
                        if (whitelistVal is int)
                        {
                            _chkEnableWhitelist.Checked = ((int)whitelistVal) != 0;
                        }

                        object miniOverlayVal = key.GetValue("MiniOverlay");
                        if (miniOverlayVal is int)
                        {
                            _chkMiniOverlay.Checked = ((int)miniOverlayVal) != 0;
                        }

                        object soundVal = key.GetValue("SoundFeedback");
                        if (soundVal is int)
                        {
                            _chkSoundFeedback.Checked = ((int)soundVal) != 0;
                        }

                        object compactVal = key.GetValue("CompactMode");
                        if (compactVal is int)
                        {
                            _pendingCompactMode = ((int)compactVal) != 0;
                        }

                        object blockNonEuVal = key.GetValue("BlockNonEuRobloxServers");
                        if (blockNonEuVal is int && _chkBlockNonEuRoblox != null)
                        {
                            _chkBlockNonEuRoblox.Checked = ((int)blockNonEuVal) != 0;
                        }

                        object scopeVal = key.GetValue("TargetScope");
                        if (scopeVal is string && !string.IsNullOrEmpty((string)scopeVal))
                        {
                            SelectScopeById((string)scopeVal);
                        }
                        else
                        {
                            object onlyListedVal = key.GetValue("OnlyListedDomains");
                            if (onlyListedVal is int && ((int)onlyListedVal) != 0)
                            {
                                SelectScopeById("custom_list");
                            }
                        }

                        object customMaskVal = key.GetValue("CustomBypassMask");
                        if (customMaskVal is int)
                        {
                            ApplyCustomBypassMask((int)customMaskVal);
                        }

                        object langVal = key.GetValue("Language");
                        if (langVal is string)
                        {
                            L.SetLanguage((string)langVal);
                        }
                    }
                }
            }
            catch
            {
                // Ignore registry preference read errors
            }

            // Portable settings.json overrides/falls back cleanly
            LoadSettingsJson();
            if (_chkGameModeAutoStop != null)
            {
                _chkGameModeAutoStop.Enabled = _chkGameMode.Checked;
            }
        }

        private void TryRestoreCustomDnsOption(string rawSpec)
        {
            if (string.IsNullOrEmpty(rawSpec))
            {
                return;
            }

            IPAddress addr;
            int port;
            if (NetworkTools.ParseDnsEndpoint(rawSpec, out addr, out port))
            {
                string canonical = port == 53 ? addr.ToString() : string.Format("{0}:{1}", addr, port);
                _customDnsSpec = canonical;
                UpsertCustomDnsOption(addr.ToString(), (ushort)port, canonical);
            }
        }

        private void SavePreferences()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(SettingsRegPath))
                {
                    if (key != null)
                    {
                        key.SetValue("ProfileIndex", _cboProfile.SelectedIndex, RegistryValueKind.DWord);
                        key.SetValue("DnsIndex", _cboDns.SelectedIndex, RegistryValueKind.DWord);
                        key.SetValue("CustomDns", _customDnsSpec != null ? _customDnsSpec : string.Empty, RegistryValueKind.String);
                        key.SetValue("BlockQuicInitial", _chkBlockQuic.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("AutoHealNetwork", _chkAutoHeal.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("GameModeAutoStart", _chkGameMode.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("GameModeAutoStop", _chkGameModeAutoStop.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("StopOnFirstPass", _chkStopOnFirstPass.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("EnableWhitelist", _chkEnableWhitelist.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("MiniOverlay", _chkMiniOverlay.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("SoundFeedback", _chkSoundFeedback.Checked ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("CompactMode", _isCompactMode ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("BlockNonEuRobloxServers", (_chkBlockNonEuRoblox != null && _chkBlockNonEuRoblox.Checked) ? 1 : 0, RegistryValueKind.DWord);
                        key.SetValue("TargetScope", GetSelectedScopeId(), RegistryValueKind.String);
                        key.SetValue("CustomBypassMask", EncodeCustomBypassMask(), RegistryValueKind.DWord);
                        key.SetValue("Language", L.CurrentLanguage ?? "tr", RegistryValueKind.String);
                    }
                }
            }
            catch
            {
                // Non-critical
            }

            SaveSettingsJson();
        }

        private void LoadSettingsJson()
        {
            try
            {
                if (!File.Exists(_settingsJsonPath))
                {
                    return;
                }

                string json = File.ReadAllText(_settingsJsonPath, Encoding.UTF8);
                if (string.IsNullOrEmpty(json))
                {
                    return;
                }

                ApplyJsonSettings(json);
            }
            catch
            {
                // Non-critical portable settings fallback
            }
        }

        private void ApplyJsonSettings(string json)
        {
            ParseNetworkProfilesFromJson(json);

            string topJson = StripNestedJsonBlocks(json);

            string customDns;
            if (TryParseJsonString(topJson, "CustomDns", out customDns))
            {
                TryRestoreCustomDnsOption(customDns);
            }

            int intVal;
            if (TryParseJsonInt(topJson, "ProfileIndex", out intVal) && intVal >= 0 && intVal < _cboProfile.Items.Count)
            {
                _cboProfile.SelectedIndex = intVal;
            }
            if (TryParseJsonInt(topJson, "DnsIndex", out intVal) && intVal >= 0 && intVal < _cboDns.Items.Count)
            {
                _cboDns.SelectedIndex = intVal;
            }

            bool boolVal;
            if (TryParseJsonBool(topJson, "BlockQuicInitial", out boolVal))
            {
                _chkBlockQuic.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "AutoHealNetwork", out boolVal))
            {
                _chkAutoHeal.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "GameModeAutoStart", out boolVal))
            {
                _chkGameMode.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "GameModeAutoStop", out boolVal))
            {
                _chkGameModeAutoStop.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "StopOnFirstPass", out boolVal))
            {
                _chkStopOnFirstPass.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "EnableWhitelist", out boolVal))
            {
                _chkEnableWhitelist.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "MiniOverlay", out boolVal))
            {
                _chkMiniOverlay.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "SoundFeedback", out boolVal))
            {
                _chkSoundFeedback.Checked = boolVal;
            }
            if (TryParseJsonBool(topJson, "CompactMode", out boolVal))
            {
                _pendingCompactMode = boolVal;
            }
            if (TryParseJsonBool(topJson, "BlockNonEuRobloxServers", out boolVal) && _chkBlockNonEuRoblox != null)
            {
                _chkBlockNonEuRoblox.Checked = boolVal;
            }
            string scopeStr;
            if (TryParseJsonString(topJson, "TargetScope", out scopeStr) && !string.IsNullOrEmpty(scopeStr))
            {
                SelectScopeById(scopeStr);
            }
            else if (TryParseJsonBool(topJson, "OnlyListedDomains", out boolVal) && boolVal)
            {
                SelectScopeById("custom_list");
            }
            if (TryParseJsonInt(topJson, "CustomBypassMask", out intVal))
            {
                ApplyCustomBypassMask(intVal);
            }
            string langStr;
            if (TryParseJsonString(topJson, "Language", out langStr) && !string.IsNullOrEmpty(langStr))
            {
                L.SetLanguage(langStr);
            }
            if (_chkGameModeAutoStop != null)
            {
                _chkGameModeAutoStop.Enabled = _chkGameMode.Checked;
            }
        }

        private void ParseNetworkProfilesFromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return;
            }

            string objBlock;
            if (!TryExtractJsonObjectBlock(json, "NetworkProfiles", out objBlock))
            {
                return;
            }

            _networkProfiles.Clear();
            MatchCollection entryMatches = Regex.Matches(
                objBlock,
                "\"([A-Za-z0-9_-]+)\"\\s*:\\s*\\{([^}]*)\\}",
                RegexOptions.Singleline);

            for (int i = 0; i < entryMatches.Count && _networkProfiles.Count < MaxNetworkProfiles; i++)
            {
                string fpKey = entryMatches[i].Groups[1].Value.Trim();
                string entryBody = entryMatches[i].Groups[2].Value;
                if (string.IsNullOrEmpty(fpKey) || string.IsNullOrEmpty(entryBody))
                {
                    continue;
                }

                NetworkProfileEntry entry = new NetworkProfileEntry();
                int modeInt;
                if (TryParseJsonInt(entryBody, "Mode", out modeInt) && Enum.IsDefined(typeof(DpiMode), modeInt))
                {
                    entry.Mode = (DpiMode)modeInt;
                }
                else
                {
                    entry.Mode = DpiMode.ZeroStutterAutoTtl;
                }

                string dnsEp;
                entry.DnsEndpoint = TryParseJsonString(entryBody, "DnsEndpoint", out dnsEp) && !string.IsNullOrEmpty(dnsEp)
                    ? dnsEp
                    : "1.1.1.1";

                bool useDoh;
                entry.UseDohProxy = TryParseJsonBool(entryBody, "UseDohProxy", out useDoh) && useDoh;

                string dohUrl;
                entry.DohUrl = TryParseJsonString(entryBody, "DohUrl", out dohUrl) && !string.IsNullOrEmpty(dohUrl)
                    ? DpiEngine.NormalizeDohEndpointUrl(dohUrl)
                    : string.Empty;

                bool blockQuic;
                entry.BlockQuicInitial = !TryParseJsonBool(entryBody, "BlockQuicInitial", out blockQuic) || blockQuic;
                entry.UpdatedUtc = DateTime.UtcNow;

                _networkProfiles[fpKey] = entry;
            }
        }

        private static string StripNestedJsonBlocks(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder(json.Length);
            int depth = 0;
            bool inString = false;
            bool escape = false;

            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];
                if (inString)
                {
                    if (depth <= 1)
                    {
                        sb.Append(c);
                    }
                    if (escape)
                    {
                        escape = false;
                    }
                    else if (c == '\\')
                    {
                        escape = true;
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }
                    continue;
                }

                if (c == '"')
                {
                    inString = true;
                    if (depth <= 1)
                    {
                        sb.Append(c);
                    }
                    continue;
                }

                if (c == '{' || c == '[')
                {
                    depth++;
                    if (depth <= 1)
                    {
                        sb.Append(c);
                    }
                    continue;
                }

                if (c == '}' || c == ']')
                {
                    if (depth <= 1)
                    {
                        sb.Append(c);
                    }
                    if (depth > 0)
                    {
                        depth--;
                    }
                    continue;
                }

                if (depth <= 1)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private static bool TryExtractJsonObjectBlock(string json, string key, out string innerBlock)
        {
            innerBlock = string.Empty;
            Match m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*\\{", RegexOptions.IgnoreCase);
            if (!m.Success)
            {
                return false;
            }

            int startIdx = m.Index + m.Length;
            int depth = 1;
            bool inString = false;
            bool escape = false;

            for (int i = startIdx; i < json.Length; i++)
            {
                char c = json[i];
                if (inString)
                {
                    if (escape)
                    {
                        escape = false;
                    }
                    else if (c == '\\')
                    {
                        escape = true;
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }
                    continue;
                }

                if (c == '"')
                {
                    inString = true;
                }
                else if (c == '{')
                {
                    depth++;
                }
                else if (c == '}')
                {
                    depth--;
                    if (depth == 0)
                    {
                        innerBlock = json.Substring(startIdx, i - startIdx);
                        return true;
                    }
                }
            }

            return false;
        }

        private void SaveSettingsJson()
        {
            try
            {
                string json = BuildSettingsJsonText(null);
                File.WriteAllText(_settingsJsonPath, json, new UTF8Encoding(false));
            }
            catch
            {
                // Ignore if directory is read-only
            }
        }

        private string BuildSettingsJsonText(List<string> optionalDomains)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine(string.Format("  \"ProfileIndex\": {0},", _cboProfile.SelectedIndex));
            sb.AppendLine(string.Format("  \"DnsIndex\": {0},", _cboDns.SelectedIndex));
            sb.AppendLine(string.Format("  \"CustomDns\": \"{0}\",", EscapeJsonString(_customDnsSpec != null ? _customDnsSpec : string.Empty)));
            sb.AppendLine(string.Format("  \"BlockQuicInitial\": {0},", _chkBlockQuic.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"AutoHealNetwork\": {0},", _chkAutoHeal.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"GameModeAutoStart\": {0},", _chkGameMode.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"GameModeAutoStop\": {0},", _chkGameModeAutoStop.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"StopOnFirstPass\": {0},", _chkStopOnFirstPass.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"EnableWhitelist\": {0},", _chkEnableWhitelist.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"MiniOverlay\": {0},", _chkMiniOverlay.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"SoundFeedback\": {0},", _chkSoundFeedback.Checked ? "true" : "false"));
            sb.AppendLine(string.Format("  \"CompactMode\": {0},", _isCompactMode ? "true" : "false"));
            sb.AppendLine(string.Format("  \"BlockNonEuRobloxServers\": {0},", (_chkBlockNonEuRoblox != null && _chkBlockNonEuRoblox.Checked) ? "true" : "false"));
            sb.AppendLine(string.Format("  \"TargetScope\": \"{0}\",", EscapeJsonString(GetSelectedScopeId())));
            sb.AppendLine(string.Format("  \"CustomBypassMask\": {0},", EncodeCustomBypassMask()));
            sb.AppendLine(string.Format("  \"Language\": \"{0}\",", EscapeJsonString(L.CurrentLanguage ?? "tr")));

            string npComma = (optionalDomains != null) ? "," : string.Empty;
            List<KeyValuePair<string, NetworkProfileEntry>> validProfiles = new List<KeyValuePair<string, NetworkProfileEntry>>(_networkProfiles.Count);
            foreach (KeyValuePair<string, NetworkProfileEntry> kv in _networkProfiles)
            {
                if (kv.Value != null && !string.IsNullOrEmpty(kv.Key))
                {
                    validProfiles.Add(kv);
                }
            }

            sb.AppendLine("  \"NetworkProfiles\": {");
            for (int npIdx = 0; npIdx < validProfiles.Count; npIdx++)
            {
                KeyValuePair<string, NetworkProfileEntry> kv = validProfiles[npIdx];
                string entryComma = (npIdx + 1 < validProfiles.Count) ? "," : string.Empty;
                sb.AppendLine(string.Format("    \"{0}\": {{", EscapeJsonString(kv.Key)));
                sb.AppendLine(string.Format("      \"Mode\": {0},", (int)kv.Value.Mode));
                sb.AppendLine(string.Format("      \"DnsEndpoint\": \"{0}\",", EscapeJsonString(kv.Value.DnsEndpoint ?? "1.1.1.1")));
                sb.AppendLine(string.Format("      \"UseDohProxy\": {0},", kv.Value.UseDohProxy ? "true" : "false"));
                sb.AppendLine(string.Format("      \"DohUrl\": \"{0}\",", EscapeJsonString(kv.Value.DohUrl ?? string.Empty)));
                sb.AppendLine(string.Format("      \"BlockQuicInitial\": {0}", kv.Value.BlockQuicInitial ? "true" : "false"));
                sb.AppendLine(string.Format("    }}{0}", entryComma));
            }
            sb.AppendLine("  }" + npComma);

            if (optionalDomains != null)
            {
                sb.AppendLine("  \"Domains\": [");
                for (int i = 0; i < optionalDomains.Count; i++)
                {
                    string comma = (i + 1 < optionalDomains.Count) ? "," : string.Empty;
                    sb.AppendLine(string.Format("    \"{0}\"{1}", EscapeJsonString(optionalDomains[i]), comma));
                }
                sb.AppendLine("  ]");
            }
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string EscapeJsonString(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            return s
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
        }

        private static string UnescapeJsonString(string raw)
        {
            if (string.IsNullOrEmpty(raw) || raw.IndexOf('\\') < 0)
            {
                return raw ?? string.Empty;
            }

            StringBuilder sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c == '\\' && i + 1 < raw.Length)
                {
                    char next = raw[++i];
                    switch (next)
                    {
                        case '"':
                            sb.Append('"');
                            break;
                        case '\\':
                            sb.Append('\\');
                            break;
                        case '/':
                            sb.Append('/');
                            break;
                        case 'b':
                            sb.Append('\b');
                            break;
                        case 'f':
                            sb.Append('\f');
                            break;
                        case 'n':
                            sb.Append('\n');
                            break;
                        case 'r':
                            sb.Append('\r');
                            break;
                        case 't':
                            sb.Append('\t');
                            break;
                        case 'u':
                            if (i + 4 < raw.Length)
                            {
                                string hex = raw.Substring(i + 1, 4);
                                int codePoint;
                                if (int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out codePoint))
                                {
                                    sb.Append((char)codePoint);
                                    i += 4;
                                    break;
                                }
                            }
                            sb.Append("\\u");
                            break;
                        default:
                            sb.Append(next);
                            break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static bool TryParseJsonInt(string json, string key, out int value)
        {
            value = 0;
            Match m = Regex.Match(
                json,
                "\"" + Regex.Escape(key) + "\"\\s*:\\s*(-?\\d+)",
                RegexOptions.IgnoreCase);
            if (!m.Success)
            {
                return false;
            }
            return int.TryParse(m.Groups[1].Value, out value);
        }

        private static bool TryParseJsonBool(string json, string key, out bool value)
        {
            value = false;
            Match m = Regex.Match(
                json,
                "\"" + Regex.Escape(key) + "\"\\s*:\\s*(true|false)",
                RegexOptions.IgnoreCase);
            if (!m.Success)
            {
                return false;
            }
            value = string.Equals(m.Groups[1].Value, "true", StringComparison.OrdinalIgnoreCase);
            return true;
        }

        private static bool TryParseJsonString(string json, string key, out string value)
        {
            value = string.Empty;
            if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(key))
            {
                return false;
            }
            Match m = Regex.Match(
                json,
                "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"",
                RegexOptions.IgnoreCase);
            if (!m.Success)
            {
                return false;
            }
            value = UnescapeJsonString(m.Groups[1].Value);
            return true;
        }

        private static bool TryParseJsonStringArray(string json, string key, out List<string> items)
        {
            items = new List<string>();
            if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(key))
            {
                return false;
            }

            Match m = Regex.Match(
                json,
                "\"" + Regex.Escape(key) + "\"\\s*:\\s*\\[",
                RegexOptions.IgnoreCase);
            if (!m.Success)
            {
                return false;
            }

            int startIdx = m.Index + m.Length;
            int endIdx = -1;
            int depth = 1;
            bool inString = false;
            bool escape = false;

            for (int i = startIdx; i < json.Length; i++)
            {
                char c = json[i];
                if (inString)
                {
                    if (escape)
                    {
                        escape = false;
                    }
                    else if (c == '\\')
                    {
                        escape = true;
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }
                    continue;
                }

                if (c == '"')
                {
                    inString = true;
                }
                else if (c == '[')
                {
                    depth++;
                }
                else if (c == ']')
                {
                    depth--;
                    if (depth == 0)
                    {
                        endIdx = i;
                        break;
                    }
                }
            }

            if (endIdx < 0)
            {
                return false;
            }

            string arrayBody = json.Substring(startIdx, endIdx - startIdx);
            MatchCollection elemMatches = Regex.Matches(arrayBody, "\"((?:\\\\.|[^\"\\\\])*)\"");
            for (int i = 0; i < elemMatches.Count; i++)
            {
                string item = UnescapeJsonString(elemMatches[i].Groups[1].Value).Trim();
                if (!string.IsNullOrEmpty(item))
                {
                    items.Add(item);
                }
            }
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ShutdownAndCleanup();
                if (_toolTip != null)
                {
                    _toolTip.Dispose();
                }
                if (_trayMenu != null)
                {
                    _trayMenu.Dispose();
                }
                if (_uiTimer != null)
                {
                    _uiTimer.Dispose();
                }
                if (_pingTimer != null)
                {
                    _pingTimer.Dispose();
                }
                if (_gameDetectTimer != null)
                {
                    _gameDetectTimer.Dispose();
                }
                if (_compactLogo != null)
                {
                    _compactLogo.Dispose();
                }
                if (_headerLogo != null)
                {
                    _headerLogo.Dispose();
                }
                if (_navFontActive != null)
                {
                    _navFontActive.Dispose();
                    _navFontActive = null;
                }
                if (_navFontNormal != null)
                {
                    _navFontNormal.Dispose();
                    _navFontNormal = null;
                }
                if (_actionBtnFont != null)
                {
                    _actionBtnFont.Dispose();
                    _actionBtnFont = null;
                }
                if (_toolbarFlowFont != null)
                {
                    _toolbarFlowFont.Dispose();
                    _toolbarFlowFont = null;
                }
                if (_appIcon != null)
                {
                    _appIcon.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private sealed class NetworkProfileEntry
        {
            public DpiMode Mode { get; set; }
            public string DnsEndpoint { get; set; }
            public bool UseDohProxy { get; set; }
            public string DohUrl { get; set; }
            public bool BlockQuicInitial { get; set; }
            public DateTime UpdatedUtc { get; set; }
        }

        private sealed class MiniOverlayForm : Form
        {
            private const int WsExTransparent = 0x00000020;
            private const int WsExToolwindow = 0x00000080;
            private const int WsExLayered = 0x00080000;
            private const int WsExNoActivate = 0x08000000;

            private readonly float _scale;
            private bool _isRunning;
            private string _bodyText = "VeloDPI • Kapalı";
            private readonly Font _font;
            private readonly Pen _borderPen;
            private readonly SolidBrush _dotGreenBrush;
            private readonly SolidBrush _dotRedBrush;

            public MiniOverlayForm(float dpiScale)
            {
                _scale = dpiScale >= 1.0f ? dpiScale : 1.0f;
                _font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                _borderPen = new Pen(Color.FromArgb(71, 85, 105), 1.0F);
                _dotGreenBrush = new SolidBrush(ThemeEmerald);
                _dotRedBrush = new SolidBrush(ThemeRed);

                this.FormBorderStyle = FormBorderStyle.None;
                this.ShowInTaskbar = false;
                this.TopMost = true;
                this.StartPosition = FormStartPosition.Manual;
                this.Size = new Size(ScalePx(268), ScalePx(30));
                this.BackColor = ThemeBg;
                this.ForeColor = ThemeText;
                this.Opacity = 0.88;
                _bodyText = L.T("overlay.stopped", "VeloDPI • Kapalı");
                this.Text = "● " + _bodyText;
                this.DoubleBuffered = true;
                this.SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint,
                    true);

                UpdateRoundedRegion();
                PositionTopRight();
            }

            private int ScalePx(int px)
            {
                return (int)Math.Round(px * _scale);
            }

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams cp = base.CreateParams;
                    cp.ExStyle |= WsExTransparent | WsExLayered | WsExToolwindow | WsExNoActivate;
                    return cp;
                }
            }

            protected override bool ShowWithoutActivation
            {
                get { return true; }
            }

            public void PositionTopRight()
            {
                try
                {
                    Rectangle wa = Screen.PrimaryScreen != null
                        ? Screen.PrimaryScreen.WorkingArea
                        : new Rectangle(0, 0, 1280, 800);
                    this.Location = new Point(wa.Right - this.Width - ScalePx(18), wa.Top + ScalePx(14));
                }
                catch
                {
                }
            }

            public void UpdateStatus(bool isRunning, string pingText, string regionText)
            {
                string nextBody;
                if (!isRunning)
                {
                    nextBody = L.T("overlay.stopped", "VeloDPI • Kapalı");
                }
                else
                {
                    string safePing = string.IsNullOrEmpty(pingText) ? "-" : pingText;
                    string safeRegion = string.IsNullOrEmpty(regionText) ? L.T("overlay.ready", "Hazır") : regionText;
                    nextBody = string.Format("VeloDPI • {0} • {1}", safePing, safeRegion);
                }

                if (_isRunning == isRunning && string.Equals(_bodyText, nextBody, StringComparison.Ordinal))
                {
                    return;
                }

                _isRunning = isRunning;
                _bodyText = nextBody;
                this.Text = "● " + nextBody;

                Size measured = TextRenderer.MeasureText(
                    nextBody,
                    _font,
                    new Size(int.MaxValue, this.Height),
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                int nextW = Math.Max(ScalePx(190), Math.Min(ScalePx(380), measured.Width + ScalePx(38)));
                if (this.Width != nextW)
                {
                    this.Width = nextW;
                    PositionTopRight();
                }

                this.Invalidate();
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);
                UpdateRoundedRegion();
            }

            private void UpdateRoundedRegion()
            {
                try
                {
                    if (this.Width < 12 || this.Height < 12)
                    {
                        return;
                    }
                    using (GraphicsPath path = CreateRoundedRectPath(0, 0, this.Width, this.Height, Math.Min(this.Height - 2, ScalePx(26))))
                    {
                        Region nextRegion = new Region(path);
                        Region oldRegion = this.Region;
                        this.Region = nextRegion;
                        if (oldRegion != null)
                        {
                            oldRegion.Dispose();
                        }
                    }
                }
                catch
                {
                }
            }

            private static GraphicsPath CreateRoundedRectPath(int x, int y, int w, int h, int diameter)
            {
                GraphicsPath gp = new GraphicsPath();
                int d = Math.Max(2, Math.Min(diameter, Math.Min(w, h) - 1));
                gp.AddArc(x, y, d, d, 180, 90);
                gp.AddArc(x + w - d, y, d, d, 270, 90);
                gp.AddArc(x + w - d, y + h - d, d, d, 0, 90);
                gp.AddArc(x, y + h - d, d, d, 90, 90);
                gp.CloseFigure();
                return gp;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath borderPath = CreateRoundedRectPath(0, 0, this.Width - 1, this.Height - 1, Math.Min(this.Height - 2, ScalePx(26))))
                {
                    e.Graphics.DrawPath(_borderPen, borderPath);
                }

                SolidBrush dotBrush = _isRunning ? _dotGreenBrush : _dotRedBrush;
                int dotSize = Math.Max(6, ScalePx(8));
                int dotX = ScalePx(12);
                int dotY = (this.Height - dotSize) / 2;
                e.Graphics.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);

                int textLeft = dotX + dotSize + ScalePx(6);
                Rectangle textRect = new Rectangle(textLeft, 0, Math.Max(10, this.Width - textLeft - ScalePx(8)), this.Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    _bodyText,
                    _font,
                    textRect,
                    ThemeText,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    if (_font != null) _font.Dispose();
                    if (_borderPen != null) _borderPen.Dispose();
                    if (_dotGreenBrush != null) _dotGreenBrush.Dispose();
                    if (_dotRedBrush != null) _dotRedBrush.Dispose();
                    if (this.Region != null)
                    {
                        this.Region.Dispose();
                        this.Region = null;
                    }
                }
                base.Dispose(disposing);
            }
        }

        private sealed class ProfileOption
        {
            public readonly DpiMode Mode;
            private readonly string _fallbackShort;
            private readonly string _fallbackDisplay;
            private readonly string _fallbackTooltip;

            public ProfileOption(DpiMode mode, string shortName, string displayName, string tooltipText)
            {
                Mode = mode;
                _fallbackShort = shortName;
                _fallbackDisplay = displayName;
                _fallbackTooltip = tooltipText;
            }

            public string ShortName
            {
                get
                {
                    string s = L.ProfileShortName(Mode);
                    return !string.IsNullOrEmpty(s) ? s : _fallbackShort;
                }
            }

            public string DisplayName
            {
                get
                {
                    string s = L.ProfileDisplayName(Mode);
                    return !string.IsNullOrEmpty(s) ? s : _fallbackDisplay;
                }
            }

            public string TooltipText
            {
                get
                {
                    string s = L.ProfileTooltip(Mode);
                    return !string.IsNullOrEmpty(s) ? s : _fallbackTooltip;
                }
            }

            public override string ToString()
            {
                return DisplayName;
            }
        }

        private sealed class ScopeOption
        {
            public readonly string Id;
            public readonly string LocKey;
            public readonly string FallbackText;
            public readonly CountryPack Pack;

            public ScopeOption(string id, string locKey, string fallbackText, CountryPack pack)
            {
                Id = id;
                LocKey = locKey;
                FallbackText = fallbackText;
                Pack = pack;
            }

            public string DisplayName
            {
                get
                {
                    if (Pack != null)
                    {
                        return Pack.GetDisplayName(L.CurrentLanguage);
                    }
                    if (!string.IsNullOrEmpty(LocKey))
                    {
                        return L.T(LocKey, FallbackText);
                    }
                    return FallbackText;
                }
            }

            public override string ToString()
            {
                return DisplayName;
            }
        }

        private int EncodeCustomBypassMask()
        {
            SyncOptionsFromCustomCheckboxes();
            CustomBypassOptions c = _customBypassOptions ?? new CustomBypassOptions();
            int m = 0;
            if (c.TlsFragmentation) m |= (1 << 0);
            if (c.TlsThreeWaySplit) m |= (1 << 1);
            if (c.ReverseOrderSplit) m |= (1 << 2);
            if (c.MidSniSplit) m |= (1 << 3);
            if (c.RandomizeSniSplit) m |= (1 << 4);
            if (c.FakeAutoTtl) m |= (1 << 5);
            if (c.FakeFixedTtl5) m |= (1 << 6);
            if (c.FakeBadSeq) m |= (1 << 7);
            if (c.FakeWrongChecksum) m |= (1 << 8);
            if (c.FakeDynamicTls) m |= (1 << 9);
            if (c.FakeBurst2x) m |= (1 << 10);
            if (c.HttpHostTamper) m |= (1 << 11);
            if (c.HttpFragmentation) m |= (1 << 12);
            if (c.BlockPassiveDpi) m |= (1 << 13);
            if (c.BlockQuic) m |= (1 << 14);
            if (c.DiscordRtcDesync) m |= (1 << 15);
            if (c.DiscordMultiDesync) m |= (1 << 16);
            if (c.BlockIpv6Dns) m |= (1 << 17);
            return m;
        }

        private void ApplyCustomBypassMask(int m)
        {
            CustomBypassOptions c = new CustomBypassOptions();
            c.TlsFragmentation = (m & (1 << 0)) != 0;
            c.TlsThreeWaySplit = (m & (1 << 1)) != 0;
            c.ReverseOrderSplit = (m & (1 << 2)) != 0;
            c.MidSniSplit = (m & (1 << 3)) != 0;
            c.RandomizeSniSplit = (m & (1 << 4)) != 0;
            c.FakeAutoTtl = (m & (1 << 5)) != 0;
            c.FakeFixedTtl5 = (m & (1 << 6)) != 0;
            c.FakeBadSeq = (m & (1 << 7)) != 0;
            c.FakeWrongChecksum = (m & (1 << 8)) != 0;
            c.FakeDynamicTls = (m & (1 << 9)) != 0;
            c.FakeBurst2x = (m & (1 << 10)) != 0;
            c.HttpHostTamper = (m & (1 << 11)) != 0;
            c.HttpFragmentation = (m & (1 << 12)) != 0;
            c.BlockPassiveDpi = (m & (1 << 13)) != 0;
            c.BlockQuic = (m & (1 << 14)) != 0;
            c.DiscordRtcDesync = (m & (1 << 15)) != 0;
            c.DiscordMultiDesync = (m & (1 << 16)) != 0;
            c.BlockIpv6Dns = (m & (1 << 17)) != 0;
            _customBypassOptions = c;
            SyncCustomCheckboxesFromOptions();
        }

        private sealed class DnsOption
        {
            public readonly string LocKey;
            private readonly string _fallbackDisplayName;
            public readonly string Ip;
            public readonly ushort Port;
            public readonly bool UseDohProxy;
            public readonly string DohEndpointUrl;
            public readonly bool IsCustomSlot;

            public DnsOption(string displayName, string ip, ushort port, bool useDohProxy, string dohEndpointUrl, bool isCustomSlot)
                : this(null, displayName, ip, port, useDohProxy, dohEndpointUrl, isCustomSlot)
            {
            }

            public DnsOption(string locKey, string displayName, string ip, ushort port, bool useDohProxy, string dohEndpointUrl, bool isCustomSlot)
            {
                LocKey = locKey;
                _fallbackDisplayName = displayName;
                Ip = ip;
                Port = port;
                UseDohProxy = useDohProxy;
                DohEndpointUrl = dohEndpointUrl;
                IsCustomSlot = isCustomSlot;
            }

            public string DisplayName
            {
                get
                {
                    if (IsCustomSlot)
                    {
                        return L.F("dns.custom_fmt", EndpointString);
                    }
                    if (!string.IsNullOrEmpty(LocKey))
                    {
                        return L.T(LocKey, _fallbackDisplayName);
                    }
                    return _fallbackDisplayName;
                }
            }

            public string EndpointString
            {
                get { return Port == 53 ? Ip : string.Format("{0}:{1}", Ip, Port); }
            }

            public override string ToString()
            {
                return DisplayName;
            }
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            float d = Math.Min(radius * 2.0f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed class CardPanel : Panel
        {
            public Color BorderColor { get; set; }
            public Color AccentTopColor { get; set; }
            public Color CardBackColor { get; set; }
            public int CornerRadius { get; set; }

            public CardPanel()
            {
                BorderColor = ThemeBorder;
                AccentTopColor = Color.Empty;
                CardBackColor = ThemeSurface;
                CornerRadius = 12;
                this.BackColor = Color.Transparent;
                this.DoubleBuffered = true;
                this.SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Color parentBg = (this.Parent != null && this.Parent.BackColor != Color.Transparent)
                    ? this.Parent.BackColor
                    : ThemeBg;
                Color fill = (CardBackColor != Color.Empty && CardBackColor != Color.Transparent)
                    ? CardBackColor
                    : ((this.BackColor != Color.Transparent) ? this.BackColor : ThemeSurface);

                e.Graphics.Clear(parentBg);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                RectangleF rect = new RectangleF(0.5f, 0.5f, this.Width - 1.5f, this.Height - 1.5f);
                if (rect.Width < 2 || rect.Height < 2)
                {
                    return;
                }

                using (GraphicsPath path = CreateRoundedRectPath(rect, CornerRadius))
                using (SolidBrush bgBrush = new SolidBrush(fill))
                using (Pen borderPen = new Pen(BorderColor, 1))
                {
                    e.Graphics.FillPath(bgBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }
            }
        }

        private sealed class RoundedButton : Button
        {
            private bool _hovered;
            private bool _pressed;

            public int CornerRadius { get; set; }
            public Color BorderColor { get; set; }
            public int BorderWidth { get; set; }
            public bool IsNavButton { get; set; }
            public bool IsActiveNav { get; set; }

            public RoundedButton()
            {
                CornerRadius = 8;
                BorderColor = Color.Transparent;
                BorderWidth = 0;
                this.FlatStyle = FlatStyle.Flat;
                this.FlatAppearance.BorderSize = 0;
                this.DoubleBuffered = true;
                this.SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.ResizeRedraw,
                    true);
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                _hovered = true;
                this.Invalidate();
                base.OnMouseEnter(e);
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                _hovered = false;
                _pressed = false;
                this.Invalidate();
                base.OnMouseLeave(e);
            }

            protected override void OnMouseDown(MouseEventArgs mevent)
            {
                _pressed = true;
                this.Invalidate();
                base.OnMouseDown(mevent);
            }

            protected override void OnMouseUp(MouseEventArgs mevent)
            {
                _pressed = false;
                this.Invalidate();
                base.OnMouseUp(mevent);
            }

            private static Color ShiftBrightness(Color c, int delta)
            {
                int r = Math.Max(0, Math.Min(255, c.R + delta));
                int g = Math.Max(0, Math.Min(255, c.G + delta));
                int b = Math.Max(0, Math.Min(255, c.B + delta));
                return Color.FromArgb(c.A, r, g, b);
            }

            private Color ResolveAncestorBackColor()
            {
                Control cur = this.Parent;
                while (cur != null)
                {
                    CardPanel cp = cur as CardPanel;
                    if (cp != null && cp.CardBackColor != Color.Empty && cp.CardBackColor != Color.Transparent)
                    {
                        return cp.CardBackColor;
                    }
                    if (cur.BackColor != Color.Empty && cur.BackColor != Color.Transparent)
                    {
                        return cur.BackColor;
                    }
                    cur = cur.Parent;
                }
                return ThemeBg;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Color parentBg = ResolveAncestorBackColor();

                e.Graphics.Clear(parentBg);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Color fill = this.BackColor;
                if (!this.Enabled)
                {
                    fill = Color.FromArgb(24, 28, 38);
                }
                else if (IsNavButton)
                {
                    if (IsActiveNav)
                    {
                        fill = _pressed ? ShiftBrightness(ThemeNavActiveBg, -6) : ThemeNavActiveBg;
                    }
                    else
                    {
                        fill = _hovered ? ThemeHover : parentBg;
                    }
                }
                else if (_pressed)
                {
                    fill = ShiftBrightness(fill, -14);
                }
                else if (_hovered)
                {
                    fill = ShiftBrightness(fill, 14);
                }

                RectangleF rect = new RectangleF(0.5f, 0.5f, this.Width - 1.5f, this.Height - 1.5f);
                using (GraphicsPath path = CreateRoundedRectPath(rect, CornerRadius))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                    if (BorderWidth > 0 && BorderColor != Color.Transparent)
                    {
                        using (Pen pen = new Pen(BorderColor, BorderWidth))
                        {
                            e.Graphics.DrawPath(pen, path);
                        }
                    }
                }

                if (IsNavButton && IsActiveNav)
                {
                    int pillH = Math.Max(14, this.Height - 16);
                    int pillY = (this.Height - pillH) / 2;
                    using (GraphicsPath pillPath = CreateRoundedRectPath(new RectangleF(2.0f, pillY, 3.5f, pillH), 2.0f))
                    using (SolidBrush accent = new SolidBrush(ThemeEmerald))
                    {
                        e.Graphics.FillPath(accent, pillPath);
                    }
                }

                Color fg = this.Enabled ? this.ForeColor : ThemeMuted;
                TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                Rectangle textRect = this.ClientRectangle;
                if (IsNavButton || this.TextAlign == ContentAlignment.MiddleLeft)
                {
                    int leftInset = Math.Max(10, (int)Math.Round(this.Height * 0.35f));
                    flags |= TextFormatFlags.Left;
                    textRect = new Rectangle(leftInset, 0, Math.Max(1, this.Width - leftInset - 4), this.Height);
                }
                else
                {
                    flags |= TextFormatFlags.HorizontalCenter;
                }
                TextRenderer.DrawText(e.Graphics, this.Text, this.Font, textRect, fg, flags);
            }
        }

        private static Color ResolveControlAncestorBackColor(Control ctrl)
        {
            Control cur = ctrl != null ? ctrl.Parent : null;
            while (cur != null)
            {
                CardPanel cp = cur as CardPanel;
                if (cp != null && cp.CardBackColor != Color.Empty && cp.CardBackColor != Color.Transparent)
                {
                    return cp.CardBackColor;
                }
                if (cur.BackColor != Color.Empty && cur.BackColor != Color.Transparent)
                {
                    return cur.BackColor;
                }
                cur = cur.Parent;
            }
            return ThemeBg;
        }

        private sealed class DarkCheckBox : CheckBox
        {
            private bool _hovered;

            public DarkCheckBox()
            {
                this.DoubleBuffered = true;
                this.SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);
                this.BackColor = Color.Transparent;
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                _hovered = true;
                this.Invalidate();
                base.OnMouseEnter(e);
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                _hovered = false;
                this.Invalidate();
                base.OnMouseLeave(e);
            }

            public override Size GetPreferredSize(Size proposedSize)
            {
                int fontH = this.Font != null ? this.Font.Height : 15;
                int boxSize = Math.Max(14, (int)Math.Round(fontH * 0.92f));
                int gap = Math.Max(6, (int)Math.Round(boxSize * 0.48f));
                Size textSz = TextRenderer.MeasureText(
                    this.Text ?? string.Empty,
                    this.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                int w = boxSize + gap + textSz.Width + 6;
                int h = Math.Max(boxSize + 4, textSz.Height + 4);
                return new Size(w, h);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Color bg = ResolveControlAncestorBackColor(this);
                e.Graphics.Clear(bg);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int fontH = this.Font != null ? this.Font.Height : 15;
                int boxSize = Math.Max(14, (int)Math.Round(fontH * 0.92f));
                int boxY = Math.Max(1, (this.Height - boxSize) / 2);
                RectangleF boxRect = new RectangleF(1.0f, boxY, boxSize, boxSize);

                Color boxFill;
                Color boxBorder;
                if (!this.Enabled)
                {
                    boxFill = this.Checked ? Color.FromArgb(14, 78, 56) : Color.FromArgb(17, 21, 30);
                    boxBorder = this.Checked ? Color.FromArgb(20, 100, 72) : Color.FromArgb(36, 43, 58);
                }
                else if (this.Checked)
                {
                    boxFill = _hovered ? ThemeEmeraldBright : ThemeEmerald;
                    boxBorder = boxFill;
                }
                else
                {
                    boxFill = ThemeInputBg;
                    boxBorder = _hovered ? Color.FromArgb(64, 78, 104) : ThemeBorder;
                }

                using (GraphicsPath boxPath = CreateRoundedRectPath(boxRect, 4.0f))
                using (SolidBrush fillBrush = new SolidBrush(boxFill))
                using (Pen borderPen = new Pen(boxBorder, 1.0f))
                {
                    e.Graphics.FillPath(fillBrush, boxPath);
                    e.Graphics.DrawPath(borderPen, boxPath);
                }

                if (this.Checked)
                {
                    Color checkColor = this.Enabled ? Color.White : Color.FromArgb(165, 180, 175);
                    float penW = Math.Max(1.6f, boxSize * 0.12f);
                    using (Pen checkPen = new Pen(checkColor, penW))
                    {
                        checkPen.StartCap = LineCap.Round;
                        checkPen.EndCap = LineCap.Round;
                        checkPen.LineJoin = LineJoin.Round;
                        PointF p1 = new PointF(boxRect.X + boxSize * 0.23f, boxRect.Y + boxSize * 0.52f);
                        PointF p2 = new PointF(boxRect.X + boxSize * 0.43f, boxRect.Y + boxSize * 0.72f);
                        PointF p3 = new PointF(boxRect.X + boxSize * 0.78f, boxRect.Y + boxSize * 0.30f);
                        e.Graphics.DrawLines(checkPen, new PointF[] { p1, p2, p3 });
                    }
                }

                int gap = Math.Max(6, (int)Math.Round(boxSize * 0.48f));
                int textX = (int)Math.Ceiling(boxRect.Right) + gap;
                Rectangle textRect = new Rectangle(textX, 0, Math.Max(1, this.Width - textX), this.Height);
                Color textColor = this.Enabled ? ThemeText : Color.FromArgb(104, 112, 128);
                TextRenderer.DrawText(
                    e.Graphics,
                    this.Text,
                    this.Font,
                    textRect,
                    textColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        private sealed class DarkComboBox : ComboBox
        {
            private const int WmPaint = 0x000F;

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == WmPaint && this.IsHandleCreated && this.Width > 4 && this.Height > 4)
                {
                    try
                    {
                        using (Graphics g = Graphics.FromHwnd(this.Handle))
                        {
                            int w = this.Width;
                            int h = this.Height;
                            int btnW = Math.Max(18, SystemInformation.VerticalScrollBarWidth + 2);
                            Color borderCol = this.DroppedDown ? ThemeEmerald : ThemeBorder;
                            Color innerMask = ThemeInputBg;
                            Color arrowBg = this.Enabled ? ThemeHover : Color.FromArgb(20, 24, 34);
                            Color chevronCol = this.Enabled ? ThemeText : ThemeMuted;

                            using (Pen innerPen = new Pen(innerMask, 1))
                            {
                                g.DrawRectangle(innerPen, 1, 1, w - 3, h - 3);
                            }

                            Rectangle arrowRect = new Rectangle(Math.Max(2, w - btnW - 1), 1, btnW, h - 2);
                            using (SolidBrush arrowBrush = new SolidBrush(arrowBg))
                            {
                                g.FillRectangle(arrowBrush, arrowRect);
                            }

                            using (Pen divPen = new Pen(ThemeBorder, 1))
                            {
                                g.DrawLine(divPen, arrowRect.Left, 1, arrowRect.Left, h - 2);
                            }

                            g.SmoothingMode = SmoothingMode.AntiAlias;
                            float cx = arrowRect.Left + (arrowRect.Width / 2.0f);
                            float cy = h / 2.0f;
                            float halfW = Math.Max(3.5f, arrowRect.Width * 0.19f);
                            float halfH = halfW * 0.58f;
                            using (Pen chevPen = new Pen(chevronCol, 1.6f))
                            {
                                chevPen.StartCap = LineCap.Round;
                                chevPen.EndCap = LineCap.Round;
                                chevPen.LineJoin = LineJoin.Round;
                                g.DrawLines(chevPen, new PointF[]
                                {
                                    new PointF(cx - halfW, cy - halfH * 0.5f),
                                    new PointF(cx, cy + halfH * 0.7f),
                                    new PointF(cx + halfW, cy - halfH * 0.5f)
                                });
                            }

                            g.SmoothingMode = SmoothingMode.None;
                            using (Pen outerPen = new Pen(borderCol, 1))
                            {
                                g.DrawRectangle(outerPen, 0, 0, w - 1, h - 1);
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            }
        }

        private sealed class StatusRingControl : Control
        {
            private bool _isActive;

            public bool IsActive
            {
                get { return _isActive; }
                set
                {
                    if (_isActive != value)
                    {
                        _isActive = value;
                        this.Invalidate();
                    }
                }
            }

            public StatusRingControl()
            {
                this.DoubleBuffered = true;
                this.SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);
                this.BackColor = Color.Transparent;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int size = Math.Min(this.Width, this.Height);
                if (size < 16)
                {
                    return;
                }

                float cx = this.Width / 2.0f;
                float cy = this.Height / 2.0f;
                float ringRadius = size * 0.29f;
                Color glowColor = _isActive ? ThemeEmerald : Color.FromArgb(120, 72, 82);
                Color ringColor = _isActive ? ThemeEmeraldBright : Color.FromArgb(148, 86, 94);

                float scale = Math.Max(0.75f, size / 82.0f);
                // Layered soft ambient glow
                int[] glowAlphas = _isActive
                    ? new int[] { 14, 24, 38, 56 }
                    : new int[] { 8, 14, 20, 28 };
                float[] glowWidths = new float[] { 20.0f * scale, 14.0f * scale, 9.0f * scale, 6.0f * scale };

                for (int i = 0; i < glowAlphas.Length; i++)
                {
                    using (Pen glowPen = new Pen(Color.FromArgb(glowAlphas[i], glowColor), glowWidths[i]))
                    {
                        e.Graphics.DrawEllipse(
                            glowPen,
                            cx - ringRadius,
                            cy - ringRadius,
                            ringRadius * 2.0f,
                            ringRadius * 2.0f);
                    }
                }

                // Crisp main ring
                float penW = (_isActive ? 5.0f : 4.2f) * scale;
                using (Pen mainPen = new Pen(ringColor, penW))
                {
                    e.Graphics.DrawEllipse(
                        mainPen,
                        cx - ringRadius,
                        cy - ringRadius,
                        ringRadius * 2.0f,
                        ringRadius * 2.0f);
                }
            }
        }

        private sealed class MiniSparklineControl : Control
        {
            private const int Capacity = 40;
            private readonly float[] _samples = new float[Capacity];
            private readonly PointF[] _linePoints = new PointF[Capacity];
            private readonly GraphicsPath _linePath = new GraphicsPath();
            private readonly GraphicsPath _fillPath = new GraphicsPath();
            private int _head;
            private int _count;
            private Color _lineColor = ThemeBlue;
            private Pen _baselinePen;
            private Pen _linePen;
            private SolidBrush _fillBrush;
            private SolidBrush _dotBrush;

            public MiniSparklineControl()
            {
                this.DoubleBuffered = true;
                this.SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);
                this.BackColor = Color.Transparent;
                RebuildGdiResources();
            }

            public Color LineColor
            {
                get { return _lineColor; }
                set
                {
                    if (_lineColor != value)
                    {
                        _lineColor = value;
                        RebuildGdiResources();
                        this.Invalidate();
                    }
                }
            }

            public void Push(float value)
            {
                if (float.IsNaN(value) || float.IsInfinity(value) || value < 0.0f)
                {
                    value = 0.0f;
                }
                _samples[_head] = value;
                _head = (_head + 1) % Capacity;
                if (_count < Capacity)
                {
                    _count++;
                }
                this.Invalidate();
            }

            public void Reset()
            {
                _head = 0;
                _count = 0;
                this.Invalidate();
            }

            private void RebuildGdiResources()
            {
                DisposeGdiResources();
                _baselinePen = new Pen(Color.FromArgb(48, 148, 163, 184), 1.0f);
                _linePen = new Pen(_lineColor, 1.5f);
                _linePen.LineJoin = LineJoin.Round;
                _linePen.StartCap = LineCap.Round;
                _linePen.EndCap = LineCap.Round;
                _fillBrush = new SolidBrush(Color.FromArgb(42, _lineColor.R, _lineColor.G, _lineColor.B));
                _dotBrush = new SolidBrush(_lineColor);
            }

            private void DisposeGdiResources()
            {
                if (_baselinePen != null) { _baselinePen.Dispose(); _baselinePen = null; }
                if (_linePen != null) { _linePen.Dispose(); _linePen = null; }
                if (_fillBrush != null) { _fillBrush.Dispose(); _fillBrush = null; }
                if (_dotBrush != null) { _dotBrush.Dispose(); _dotBrush = null; }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                int w = this.ClientSize.Width;
                int h = this.ClientSize.Height;
                if (w < 4 || h < 4)
                {
                    return;
                }

                float bottomY = h - 2.0f;
                float topY = 2.0f;
                float drawH = bottomY - topY;

                if (_baselinePen != null)
                {
                    e.Graphics.DrawLine(_baselinePen, 0.0f, bottomY, w - 1.0f, bottomY);
                }

                if (_count <= 0)
                {
                    return;
                }

                int startIdx = (_count < Capacity) ? 0 : _head;
                float minVal = float.MaxValue;
                float maxVal = float.MinValue;
                for (int i = 0; i < _count; i++)
                {
                    float v = _samples[(startIdx + i) % Capacity];
                    if (v < minVal) minVal = v;
                    if (v > maxVal) maxVal = v;
                }

                float range = maxVal - minVal;
                float lo = minVal - (range > 1.0f ? range * 0.20f : 1.0f);
                if (lo < 0.0f) lo = 0.0f;
                float hi = maxVal + (range > 1.0f ? range * 0.15f : 2.0f);
                if (hi <= lo + 1.0f) hi = lo + 4.0f;
                float span = hi - lo;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                if (_count == 1)
                {
                    float norm = (_samples[startIdx] - lo) / span;
                    if (norm < 0.0f) norm = 0.0f;
                    if (norm > 1.0f) norm = 1.0f;
                    float y = bottomY - (norm * drawH);
                    if (_linePen != null)
                    {
                        e.Graphics.DrawLine(_linePen, 0.0f, y, w - 1.0f, y);
                    }
                    if (_dotBrush != null)
                    {
                        e.Graphics.FillEllipse(_dotBrush, w - 5.0f, y - 2.0f, 4.0f, 4.0f);
                    }
                    return;
                }

                float stepX = (w - 3.0f) / (_count - 1);
                _linePath.Reset();
                _fillPath.Reset();

                for (int i = 0; i < _count; i++)
                {
                    float v = _samples[(startIdx + i) % Capacity];
                    float norm = (v - lo) / span;
                    if (norm < 0.0f) norm = 0.0f;
                    if (norm > 1.0f) norm = 1.0f;
                    float x = 1.0f + (i * stepX);
                    float y = bottomY - (norm * drawH);
                    _linePoints[i] = new PointF(x, y);
                }

                for (int i = 0; i < _count - 1; i++)
                {
                    _linePath.AddLine(_linePoints[i], _linePoints[i + 1]);
                }

                _fillPath.AddLine(_linePoints[0].X, bottomY, _linePoints[0].X, _linePoints[0].Y);
                for (int i = 0; i < _count - 1; i++)
                {
                    _fillPath.AddLine(_linePoints[i], _linePoints[i + 1]);
                }
                _fillPath.AddLine(_linePoints[_count - 1].X, _linePoints[_count - 1].Y, _linePoints[_count - 1].X, bottomY);
                _fillPath.CloseFigure();

                if (_fillBrush != null)
                {
                    using (LinearGradientBrush grad = new LinearGradientBrush(
                        new RectangleF(0, topY, w, Math.Max(1.0f, bottomY - topY)),
                        Color.FromArgb(78, _lineColor.R, _lineColor.G, _lineColor.B),
                        Color.FromArgb(0, _lineColor.R, _lineColor.G, _lineColor.B),
                        LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillPath(grad, _fillPath);
                    }
                }
                if (_linePen != null)
                {
                    e.Graphics.DrawPath(_linePen, _linePath);
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    DisposeGdiResources();
                    _linePath.Dispose();
                    _fillPath.Dispose();
                }
                base.Dispose(disposing);
            }
        }

        private sealed class DarkDataGridView : DataGridView
        {
            public DarkDataGridView()
            {
                this.DoubleBuffered = true;
            }
        }

        private sealed class DarkToolStripRenderer : ToolStripProfessionalRenderer
        {
            public DarkToolStripRenderer()
                : base(new DarkColorTable())
            {
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (e.Item is ToolStripMenuItem && !e.Item.Enabled)
                {
                    e.TextColor = ThemeMuted;
                }
                else if (e.Item is ToolStripMenuItem && (e.Item.ForeColor == ThemeRed || e.Item.ForeColor == ThemeAmber))
                {
                    e.TextColor = e.Item.ForeColor;
                }
                else
                {
                    e.TextColor = ThemeText;
                }
                base.OnRenderItemText(e);
            }

            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                Rectangle box = new Rectangle(e.ImageRectangle.X + 2, e.ImageRectangle.Y + 2, e.ImageRectangle.Width - 4, e.ImageRectangle.Height - 4);
                using (SolidBrush bg = new SolidBrush(ThemeEmeraldBg))
                using (Pen border = new Pen(ThemeEmerald, 1))
                {
                    e.Graphics.FillRectangle(bg, box);
                    e.Graphics.DrawRectangle(border, box);
                }

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen checkPen = new Pen(ThemeEmerald, 2.0F))
                {
                    Point p1 = new Point(box.Left + 3, box.Top + (box.Height / 2));
                    Point p2 = new Point(box.Left + (box.Width / 2) - 1, box.Bottom - 4);
                    Point p3 = new Point(box.Right - 3, box.Top + 4);
                    e.Graphics.DrawLines(checkPen, new Point[] { p1, p2, p3 });
                }
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = ThemeText;
                base.OnRenderArrow(e);
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                int y = e.Item.Height / 2;
                using (Pen pen = new Pen(ThemeBorder))
                {
                    e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
                }
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (Pen pen = new Pen(ThemeBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
                }
            }
        }

        private sealed class DarkColorTable : ProfessionalColorTable
        {
            public override Color MenuItemSelected
            {
                get { return Color.FromArgb(51, 65, 85); }
            }

            public override Color MenuItemSelectedGradientBegin
            {
                get { return Color.FromArgb(51, 65, 85); }
            }

            public override Color MenuItemSelectedGradientEnd
            {
                get { return Color.FromArgb(51, 65, 85); }
            }

            public override Color MenuItemBorder
            {
                get { return ThemeBorder; }
            }

            public override Color MenuBorder
            {
                get { return ThemeBorder; }
            }

            public override Color ToolStripDropDownBackground
            {
                get { return ThemeSurface; }
            }

            public override Color ImageMarginGradientBegin
            {
                get { return ThemeSurface; }
            }

            public override Color ImageMarginGradientMiddle
            {
                get { return ThemeSurface; }
            }

            public override Color ImageMarginGradientEnd
            {
                get { return ThemeSurface; }
            }

            public override Color CheckBackground
            {
                get { return ThemeSurface; }
            }

            public override Color CheckSelectedBackground
            {
                get { return Color.FromArgb(51, 65, 85); }
            }

            public override Color CheckPressedBackground
            {
                get { return Color.FromArgb(51, 65, 85); }
            }
        }
    }
}
