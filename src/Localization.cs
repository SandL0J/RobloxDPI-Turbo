using System;
using System.Collections.Generic;
using System.Globalization;

namespace RobloxDPITurbo
{
    public static class L
    {
        private static string _currentLanguage = "tr";

        private static readonly Dictionary<string, string> TrStrings = CreateTrStrings();
        private static readonly Dictionary<string, string> EnStrings = CreateEnStrings();

        public static string CurrentLanguage
        {
            get { return _currentLanguage; }
        }

        public static bool IsEnglish
        {
            get { return string.Equals(_currentLanguage, "en", StringComparison.OrdinalIgnoreCase); }
        }

        public static void SetLanguage(string lang)
        {
            if (!string.IsNullOrWhiteSpace(lang) &&
                lang.Trim().StartsWith("en", StringComparison.OrdinalIgnoreCase))
            {
                _currentLanguage = "en";
            }
            else
            {
                _currentLanguage = "tr";
            }
        }

        public static string T(string key, string trFallback)
        {
            if (string.IsNullOrEmpty(key))
            {
                return trFallback ?? string.Empty;
            }

            string value;
            if (IsEnglish)
            {
                if (EnStrings.TryGetValue(key, out value))
                {
                    return value;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(trFallback))
                {
                    return trFallback;
                }
                if (TrStrings.TryGetValue(key, out value))
                {
                    return value;
                }
            }

            if (!string.IsNullOrEmpty(trFallback))
            {
                return trFallback;
            }

            if (TrStrings.TryGetValue(key, out value))
            {
                return value;
            }

            return key;
        }

        public static string T(string key)
        {
            return T(key, null);
        }

        public static string F(string key, params object[] args)
        {
            string fmt = T(key, null);
            if (args == null || args.Length == 0)
            {
                return fmt;
            }
            try
            {
                return string.Format(CultureInfo.CurrentCulture, fmt, args);
            }
            catch (FormatException)
            {
                return fmt;
            }
        }

        public static string FWithFallback(string key, string trFallbackFormat, params object[] args)
        {
            string fmt = T(key, trFallbackFormat);
            if (args == null || args.Length == 0)
            {
                return fmt;
            }
            try
            {
                return string.Format(CultureInfo.CurrentCulture, fmt, args);
            }
            catch (FormatException)
            {
                return fmt;
            }
        }

        public static string ProfileShortName(DpiMode mode)
        {
            switch (mode)
            {
                case DpiMode.ZeroStutterAutoTtl:
                    return T("profile.autottl.short");
                case DpiMode.PureFragmentation:
                    return T("profile.purefrag.short");
                case DpiMode.ClassicFixedTtl5:
                    return T("profile.ttl5.short");
                case DpiMode.FilteredRobloxDiscord:
                    return T("profile.filtered.short");
                case DpiMode.SuperonlineBadSeq:
                    return T("profile.badseq.short");
                case DpiMode.Custom:
                    return T("profile.custom.short");
                default:
                    return T("profile.autottl.short");
            }
        }

        public static string ProfileDisplayName(DpiMode mode)
        {
            switch (mode)
            {
                case DpiMode.ZeroStutterAutoTtl:
                    return T("profile.autottl.display");
                case DpiMode.PureFragmentation:
                    return T("profile.purefrag.display");
                case DpiMode.ClassicFixedTtl5:
                    return T("profile.ttl5.display");
                case DpiMode.FilteredRobloxDiscord:
                    return T("profile.filtered.display");
                case DpiMode.SuperonlineBadSeq:
                    return T("profile.badseq.display");
                case DpiMode.Custom:
                    return T("profile.custom.display");
                default:
                    return T("profile.autottl.display");
            }
        }

        public static string ProfileTooltip(DpiMode mode)
        {
            switch (mode)
            {
                case DpiMode.ZeroStutterAutoTtl:
                    return T("profile.autottl.tip");
                case DpiMode.PureFragmentation:
                    return T("profile.purefrag.tip");
                case DpiMode.ClassicFixedTtl5:
                    return T("profile.ttl5.tip");
                case DpiMode.FilteredRobloxDiscord:
                    return T("profile.filtered.tip");
                case DpiMode.SuperonlineBadSeq:
                    return T("profile.badseq.tip");
                case DpiMode.Custom:
                    return T("profile.custom.tip");
                default:
                    return T("profile.autottl.tip");
            }
        }

        private static Dictionary<string, string> CreateTrStrings()
        {
            Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Window & Sidebar Navigation
            d["app.window_title_fmt"] = "VeloDPI v{0} — Akıllı Engel Aşma & Oyun Ağı Hızlandırıcı";
            d["nav.overview"] = "⌂   Genel Bakış";
            d["nav.speedtest"] = "⚡  Hız Testi";
            d["nav.settings"] = "⚙   Ayarlar & Siteler";
            d["nav.diagnostics"] = "🔧  Kurulum & Tanı";

            // Legacy 4 tab titles (backward-compatible)
            d["tab.log"] = "1. Canlı Aktivite";
            d["tab.benchmark"] = "2. DNS Hız Testi";
            d["tab.settings"] = "3. Ayarlar ve Siteler";
            d["tab.diagnostics"] = "4. Otomatik Kurulum ve Test";

            // Header & Hero Selectors
            d["header.title"] = "VeloDPI";
            d["header.subtitle"] = "Akıllı İnternet Hızlandırıcı • Ctrl+Shift+D";
            d["header.profile"] = "Çalışma Profili:";
            d["header.profile_short"] = "Profil";
            d["header.scope_short"] = "Kapsam / Liste";
            d["header.dns"] = "DNS:";
            d["header.dns_short"] = "DNS";

            // Custom Profile & Target Scope
            d["profile.custom.short"] = "Özel Ayar (Gelişmiş)";
            d["profile.custom.display"] = "Özel Ayar — Ayarlar > Özel Profil tekniklerini kullanır";
            d["profile.custom.tip"] = "Ayarlar > Özel Profil sekmesinde tek tek işaretlediğiniz bypass tekniklerini uygular.";
            d["scope.all_traffic"] = "Tüm Trafik (Her Bağlantı)";
            d["scope.roblox_only"] = "Sadece Roblox";
            d["scope.discord_only"] = "Sadece Discord";
            d["scope.roblox_discord"] = "Roblox + Discord";
            d["scope.custom_list"] = "Özel Liste (Ayarlar)";
            d["tip.cbo_scope"] = "Seçili profilin hangi sitelere uygulanacağını belirler. 'Tüm Trafik' listede olsun olmasın her bağlantıyı maskeler.";

            // Settings Sub-Tabs & Custom Bypass Profile Builder
            d["settings.subtab.general"] = "⚙ Genel Ayarlar & Site Listeleri";
            d["settings.subtab.custom"] = "🎛️ Özel Profil (Bypass Teknikleri)";
            d["custom.header"] = "Özel Profil — Bypass & Maskeleme Teknikleri";
            d["custom.sub"] = "Ana ekranda Profil olarak 'Özel Ayar' seçildiğinde aşağıdaki işaretli teknikler birlikte çalışır.";
            d["custom.copy_label"] = "Şablon Kopyala:";
            d["custom.copy.pure"] = "Hafif & Hızlı";
            d["custom.copy.balanced"] = "Akıllı Dengeli";
            d["custom.copy.classic"] = "Klasik";
            d["custom.copy.badseq"] = "Tam Güç";
            d["custom.activate_btn"] = "✓ Özel Profili Seç";
            d["custom.activated_log"] = "[ÖZEL PROFİL] Ana profil 'Özel Ayar (Gelişmiş)' olarak seçildi.";
            d["custom.copied_log_fmt"] = "[ÖZEL PROFİL] '{0}' şablonundaki teknikler kopyalandı.";
            d["custom.grp.tls"] = "TLS / SNI Parçalama";
            d["custom.grp.fake"] = "Sahte Paket (Fake / Desync)";
            d["custom.grp.http"] = "HTTP & Pasif DPI Koruması";
            d["custom.grp.proto"] = "UDP & Protokol Katmanı";
            d["custom.chk.tls_frag"] = "TLS ClientHello Parçalama (2'li Bölme)";
            d["custom.chk.tls_3way"] = "3'lü Agresif TLS Parçalama";
            d["custom.chk.reverse"] = "Ters Sıralı Gönderim (Out-of-Order)";
            d["custom.chk.mid_sni"] = "Mid-SNI Ortadan Bölme";
            d["custom.chk.rand_sni"] = "Rastgele SNI Kaydırma (±2 Bayt)";
            d["custom.chk.fake_autottl"] = "Auto-TTL Sahte Paket (Akıllı Mesafe)";
            d["custom.chk.fake_ttl5"] = "Sabit TTL=5 Sahte Paket";
            d["custom.chk.fake_badseq"] = "BadSeq Sahte Paket (Seq - 10000)";
            d["custom.chk.fake_chksum"] = "Bozuk Checksum (Wrong Chksum)";
            d["custom.chk.fake_dynamic"] = "Dinamik Gerçekçi Sahte TLS Havuzu";
            d["custom.chk.fake_burst2x"] = "2x Çift Sahte Paket Gönderimi (Burst)";
            d["custom.chk.http_host"] = "HTTP Host Başlığı Dönüşümü (hOsT:)";
            d["custom.chk.http_frag"] = "HTTP (Port 80) İstek Parçalama";
            d["custom.chk.passive_dpi"] = "Pasif DPI Engelleme (Sahte 302 Düşür)";
            d["custom.chk.quic"] = "QUIC (UDP 443) Engelleme → TCP";
            d["custom.chk.discord_rtc"] = "Discord Ses (RTC) UDP Desync";
            d["custom.chk.discord_multi"] = "Discord 2x Kısa-TTL Çoklu Desync";
            d["custom.chk.ipv6_dns"] = "IPv6 DNS Sızıntı Koruması";
            d["header.custom_dns"] = "Özel";
            d["header.custom_dns_btn"] = "Özel...";
            d["header.lang_toggle"] = "TR | EN";

            // Main Action & Mode Buttons
            d["btn.start"] = "MOTORU BAŞLAT";
            d["btn.stop"] = "MOTORU DURDUR";
            d["btn.stop_connection"] = "BAĞLANTIYI DURDUR";
            d["btn.compact"] = "◱ Basit";
            d["btn.compact_mode"] = "◱ Basit Mod";
            d["btn.advanced"] = "◰ Gelişmiş";
            d["btn.background"] = "Arka Plan";
            d["btn.tray"] = "Tepsi";
            d["btn.wizard"] = "✨ En Hafif Ayar";
            d["btn.wizard_compact"] = "✨ En Hafif Ayarı Bul";

            // 5 Engine Profiles (DpiMode)
            d["profile.autottl.short"] = "Akıllı Dengeli (Önerilen)";
            d["profile.autottl.display"] = "Akıllı Dengeli (Önerilen) — Tüm sitelerde takılmasız ve akıcı";
            d["profile.autottl.tip"] = "Çoğu internet sağlayıcısında (Türk Telekom, TürkNet, Kablonet vb.) takılma ve hız kaybı olmadan çalışır.";

            d["profile.purefrag.short"] = "Hafif & Hızlı (%0 Kayıp)";
            d["profile.purefrag.display"] = "Hafif & Hızlı — %0 hız kaybı, hafif engeller için";
            d["profile.purefrag.tip"] = "Ekstra paket göndermeden sadece en hafif yöntemi kullanır; ping ve indirme hızını hiç etkilemez.";

            d["profile.ttl5.short"] = "Klasik Uyumluluk";
            d["profile.ttl5.display"] = "Klasik Uyumluluk — Eski modem ve ağ kartları için";
            d["profile.ttl5.tip"] = "Akıllı Dengeli modda sorun yaşayan eski modemler veya özel ağ kartları için standart uyumluluk ayarı.";

            d["profile.filtered.short"] = "Seçili Siteler (Liste Modu)";
            d["profile.filtered.display"] = "Seçili Siteler (Liste Modu) — Yalnızca listedeki sitelerde çalışır";
            d["profile.filtered.tip"] = "Yalnızca Ayarlar & Siteler sekmesindeki alan adı listenizde devreye girer; diğer tüm sitelere hiç dokunmaz.";

            d["profile.badseq.short"] = "Tam Güç (Katı ISS)";
            d["profile.badseq.display"] = "Tam Güç (Katı ISS) — Superonline ve sıkı engeller için";
            d["profile.badseq.tip"] = "Superonline gibi sıkı engelleme yapan internet sağlayıcıları için en güçlü engel aşma yöntemi.";
            d["profile.max_shield.short"] = "Maksimum Kalkan (Tam Güç + Şifreli DoH)";

            // 9 Built-in DNS Options + Custom DNS Format
            d["dns.cloudflare"] = "Cloudflare — Hızlı (1.1.1.1)";
            d["dns.quad9"] = "Quad9 — Güvenli (9.9.9.9)";
            d["dns.adguard"] = "AdGuard — Reklam Korumalı (94.140.14.140)";
            d["dns.adguard_5353"] = "AdGuard — Engel Aşan Port 5353";
            d["dns.opendns_5353"] = "OpenDNS — Engel Aşan Port 5353";
            d["dns.doh_cloudflare"] = "Şifreli DNS — Cloudflare (En Güvenli)";
            d["dns.doh_opendns"] = "Şifreli DNS — OpenDNS";
            d["dns.doh_adguard"] = "Şifreli DNS — AdGuard";
            d["dns.doh_google"] = "Şifreli DNS — Google";
            d["dns.custom_fmt"] = "Özel DNS ({0})";

            // Status Badges & Common Status Labels
            d["status.running"] = "●  AKTİF / ÇALIŞIYOR";
            d["status.active_full"] = "●  AKTİF • Koruma Devrede";
            d["status.running_compact"] = "●  AKTİF";
            d["status.stopped"] = "●  KAPALI";
            d["status.starting"] = "●  BAŞLATILIYOR...";
            d["status.stopping"] = "●  DURDURULUYOR...";
            d["status.measuring"] = "Ölçülüyor...";
            d["status.waiting"] = "Bekleniyor...";
            d["status.unreachable"] = "Erişim Yok";
            d["status.server_waiting"] = "Oyun Sunucusu: Bekleniyor...";
            d["status.uptime"] = "Çalışma Süresi";
            d["status.uptime_fmt"] = "Çalışma Süresi: {0:00}:{1:00}:{2:00}";
            d["status.stopped_label"] = "Durum: Kapalı";
            d["common.ok"] = "Başarılı";
            d["common.failed"] = "Başarısız";
            d["common.on"] = "Açık";
            d["common.off"] = "Kapalı";

            // Page 0 Telemetry Cards & Compact View Formats
            d["telemetry.ping_title"] = "Anlık Ping";
            d["telemetry.ping_sub_fmt"] = "DNS: {0} • Kayıp: %{1:0.0} • Tekrar: {2}";
            d["telemetry.ping_sub_init_fmt"] = "DNS: {0} • Kayıp: %0.0";
            d["telemetry.server_title"] = "Oyun Sunucusu";
            d["telemetry.server_warn_ping_fmt"] = "⚠ Uzak/Yüksek Ping: {0} ({1} ms)";
            d["telemetry.server_warn_fmt"] = "⚠ Uzak Sunucu: {0} ({1})";
            d["telemetry.server_ok_ping_fmt"] = "Oyun Sunucusu: {0} ({1} ms)";
            d["telemetry.server_ok_fmt"] = "Oyun Sunucusu: {0} ({1})";
            d["telemetry.profile_prefix"] = "Profil: ";
            d["telemetry.protect_title"] = "Koruma";
            d["telemetry.protect_exempt"] = "Banka & Anti-Cheat Muaf";
            d["telemetry.protect_active"] = "Koruma Aktif";
            d["telemetry.protect_sub_fmt"] = "TLS: {0:N0} • DNS: {1:N0} • Muaf: {2:N0} • Engel: {3:N0}";
            d["compact.profile_dns_fmt"] = "Profil: {0}  •  DNS: {1}";
            d["compact.metrics_fmt"] = "Ping: {0}  •  Kayıp: %{1:0.0}  •  Tekrar: {2}";
            d["compact.server_ping_fmt"] = "{0}Oyun Sunucusu: {1} ({2} ms)";
            d["compact.server_fmt"] = "{0}Oyun Sunucusu: {1}";
            d["compact.hint"] = "Ctrl+Shift+D: Motoru Aç/Kapat  •  Ctrl+Shift+O: Mini Çubuk";

            // Page 0 Log Toolbar
            d["log.clear"] = "Günlüğü Temizle";
            d["log.clear_short"] = "Temizle";
            d["log.flush_dns"] = "İnternet Önbelleğini Yenile";
            d["log.flush_short"] = "Önbelleği Yenile";
            d["log.flushing_short"] = "Yenileniyor...";
            d["log.hint"] = "Bağlantı hareketleri ve program kayıtları burada anlık görünür";

            // ISP Presets
            d["isp.label"] = "ISS Hızlı Ayar:";
            d["isp.select_placeholder"] = "Sağlayıcı Seçin...";
            d["isp.apply"] = "Uygula";
            d["isp.applied"] = "ISS profili uygulandı";

            // Region Lock & Country Packs
            d["region.lock_checkbox"] = "Uzak Roblox Sunucularını Engelle (Sadece Avrupa)";
            d["region.lock_tooltip"] = "Asya, Amerika ve Avustralya Roblox oyun sunucularını engelleyerek yalnızca Avrupa sunucularına bağlanmayı zorlar.";
            d["settings.chk.only_listed"] = "Sadece listedeki sitelerde uygula";
            d["tip.only_listed"] = "Açıkken seçili profil (Tam Güç dahil) yalnızca listedeki engelli sitelerde çalışır; diğer tüm siteler ham hızda kalır.";
            d["country.label"] = "Ülke Paketi:";
            d["country.load_btn"] = "Paketi Yükle";
            d["country.folder_btn"] = "Klasörü Aç";
            d["country.loaded_log_fmt"] = "[ÜLKE PAKETİ] '{0}' yüklendi ({1} alan adı). Uygulamak için 'Listeyi Kaydet'e basın.";
            d["country.empty"] = "(lists\\countries\\*.txt bulunamadı)";

            // Page 1: Speed Test (DNS Benchmark & Auto-Tune)
            d["bench.start_btn"] = "Hız Testini Başlat";
            d["bench.running_btn"] = "Test Ediliyor...";
            d["bench.autotune_btn"] = "⚡ En Hızlı DNS'i Seç";
            d["bench.autotune_running_btn"] = "Optimize Ediliyor...";
            d["bench.summary_idle"] = "En hızlı ve en düşük ping veren DNS sunucusunu tek tıkla ölçün veya otomatik seçin.";
            d["bench.summary_running"] = "Tüm DNS sağlayıcıları paralel olarak test ediliyor, lütfen bekleyin...";
            d["bench.summary_autotune_running"] = "En düşük ping + jitter sunan DNS otomatik seçiliyor...";
            d["bench.summary_best_fmt"] = "En hızlı CDN: {0} ({1}) — {2}, {3}{4}";
            d["bench.summary_reachable"] = "erişim var";
            d["bench.summary_done"] = "Test tamamlandı; ayrıntılar tabloda listelendi.";
            d["bench.summary_empty"] = "Test sonucu alınamadı.";
            d["bench.summary_err_fmt"] = "Test hatası: {0}";
            d["bench.autotune_err_fmt"] = "Oto-Optimize hatası: {0}";
            d["bench.autotune_none"] = "Uygun DNS sunucusu bulunamadı.";
            d["bench.autotune_done_fmt"] = "Oto-Optimize tamamlandı: {0} ({1})";
            d["bench.col.provider"] = "Sağlayıcı";
            d["bench.col.server"] = "Sunucu Adresi";
            d["bench.col.domain"] = "Test Sitesi";
            d["bench.col.resolved_ip"] = "IP Adresi";
            d["bench.col.dns_ms"] = "Yanıt Süresi";
            d["bench.col.ping"] = "Ping";
            d["bench.col.jitter"] = "Dalgalanma";
            d["bench.col.status"] = "Durum";

            // Page 2: Settings & Domain Editor
            d["settings.header"] = "Genel Ayarlar, Oyun Modu ve Bağlantı Koruması";
            d["settings.auto_note"] = "IPv6 sızıntı koruması, Discord ses düzeltmesi ve sessiz oyun modu arka planda her zaman otomatik aktiftir.";
            d["settings.chk.autostart"] = "Bilgisayar açılınca kayıtlı ayarlarımla otomatik çalış";
            d["settings.chk.gamemode"] = "Roblox veya Discord açılınca otomatik başlat";
            d["settings.chk.gamemode_stop"] = "Roblox ve Discord kapanınca otomatik durdur";
            d["settings.chk.overlay"] = "Oyun içi mini ping çubuğu (Ctrl+Shift+O)";
            d["settings.chk.whitelist"] = "Banka, e-Devlet ve oyun korumalarına dokunma";
            d["settings.chk.quic"] = "Tarayıcı QUIC düzeltmesi (Önerilen)";
            d["settings.chk.autoheal"] = "İnternet kopunca bağlantıyı otomatik onar";
            d["settings.chk.sound"] = "Kısayol ve durum değişikliklerinde sesli uyarı";
            d["settings.btn.tweaks_checking"] = "⚡ Windows Ağ Hızlandırma: Kontrol Ediliyor";
            d["settings.btn.tweaks_active"] = "⚡ Windows Ağ Hızlandırma: Aktif (Geri Al)";
            d["settings.btn.tweaks_apply"] = "⚡ Windows Ağ Hızlandırma: Uygula";
            d["settings.btn.tweaks_short"] = "⚡ Windows Ağ Hızlandırma";
            d["settings.btn.defender_guide"] = "🛡️ Antivirüs İstisna Rehberi";
            d["settings.btn.backup_export"] = "💾 Ayarları Yedekle";
            d["settings.btn.backup_import"] = "📂 Yedekten Yükle";

            d["domains.btn.blacklist"] = "Açılacak Siteler";
            d["domains.btn.whitelist"] = "Dokunulmayacak Siteler";
            d["domains.btn.save"] = "Listeyi Kaydet";
            d["domains.btn.reload"] = "Yenile";
            d["domains.btn.quick_add"] = "+ Site Ekle";
            d["domains.presets_label"] = "Hazır Listeler:";
            d["domains.preset.both"] = "Roblox+Discord";
            d["domains.preset.roblox"] = "Sadece Roblox";
            d["domains.preset.discord"] = "Sadece Discord";
            d["domains.preset.tr_general"] = "Türkiye Genel";
            d["domains.preset_hint"] = "Uygulamak için 'Listeyi Kaydet'e basın.";
            d["domains.whitelist_info"] = "Banka, e-Devlet ve oyun koruma siteleri bu listededir; bu sitelere hiçbir müdahale yapılmaz.";
            d["domains.search_label"] = "Ara:";
            d["domains.search_matches_fmt"] = "{0} satır";
            d["domains.count_fmt"] = "{0} — {1} alan adı";
            d["domains.missing_fmt"] = "Liste bulunamadı: {0}";
            d["domains.kind_whitelist"] = "Hariç tutma (Whitelist) listesi";
            d["domains.kind_blacklist"] = "Alan adı listesi";

            // Page 3: Setup & Diagnostics Toolbar, Checkbox & Summary
            d["diag.btn.check"] = "🔍 Bağlantı Kontrolü";
            d["diag.btn.check_running"] = "Tanı Çalışıyor...";
            d["diag.btn.region_ping"] = "🌍 Sunucu Ping Ölç";
            d["diag.btn.region_running"] = "Ölçülüyor...";
            d["diag.btn.wizard"] = "✨ En Hafif Ayarı Bul";
            d["diag.btn.wizard_stop"] = "⏹️ Taramayı Durdur";
            d["diag.btn.wizard_stop_short"] = "⏹️ Durdur";
            d["diag.btn.wizard_stopping"] = "⏹️ Durduruluyor...";
            d["diag.btn.wizard_stopping_short"] = "⏹️ Durdur...";
            d["diag.btn.history"] = "📜 Oyun Sunucu Geçmişi";
            d["diag.btn.export_report"] = "📤 Destek Raporu Kaydet";
            d["diag.chk.stop_first"] = "Çalışan ilk en hafif ayarda dur (Hızlı ve önerilen)";
            d["diag.summary_idle"] = "Hangi ayarı seçeceğinizi bilmiyorsanız '✨ En Hafif Ayarı Bul' düğmesine basın; en hızlı çalışan ayarı sizin için otomatik bulur.";
            d["diag.summary_checking"] = "WinDivert sürücüsü, çakışan servisler, TLS ve DoH erişimi kontrol ediliyor...";
            d["diag.summary_done_fmt"] = "Bağlantı tanısı tamamlandı: {0}/{1} kontrol sorunsuz geçti.";
            d["diag.summary_empty"] = "Tanı sonucu alınamadı.";
            d["diag.summary_err_fmt"] = "Tanı hatası: {0}";

            d["region.summary_running"] = "İstanbul Roblox CDN, Frankfurt, Amsterdam, Londra ve Discord Gateway gecikmeleri ölçülüyor...";
            d["region.summary_fastest_fmt"] = "En düşük gecikme: {0} ({1} ms{2}){3}";
            d["region.summary_done"] = "Bölge ping ölçümü tamamlandı.";
            d["region.summary_empty"] = "Bölge ping sonucu alınamadı.";
            d["region.summary_err_fmt"] = "Bölge ping hatası: {0}";
            d["region.summary_server_ping_fmt"] = "  |  Oyun Sunucusu: {0} ({1} ms)";
            d["region.summary_server_fmt"] = "  |  Oyun Sunucusu: {0}";

            d["wizard.summary_start"] = "⏳ Test ediliyor (1/6): En hafif (%0 hız etkili) yöntemden başlanıyor...";
            d["wizard.summary_stopping"] = "Tarama kullanıcı isteğiyle durduruluyor...";
            d["wizard.summary_stopping_step_fmt"] = "⏹️ Durduruluyor ({0}/{1}): {2}";
            d["wizard.summary_found_step_fmt"] = "✅ En hafif çalışan ayar bulundu ({0}/{1}): {2}";
            d["wizard.summary_next_step_fmt"] = "⏳ Test ediliyor ({0}/{1}): Sonuç alındı ({2}), sonraki kademe deneniyor...";
            d["wizard.summary_eval_fmt"] = "⏳ Değerlendiriliyor ({0}/{1}): En uygun ayar seçiliyor...";
            d["wizard.summary_cancelled"] = "Tarama kullanıcı tarafından durduruldu.";
            d["wizard.summary_applied"] = "En uygun hafif ayar bulundu ve uygulandı.";
            d["wizard.summary_none"] = "Çalışan bir bypass kademesi bulunamadı.";
            d["wizard.summary_none_hint"] = " (Antivirüs/Defender veya ağ bağlantısını kontrol edin.)";
            d["wizard.summary_err_fmt"] = "Tarama hatası: {0}";

            d["hist.summary_empty"] = "Henüz kaydedilmiş Roblox oyun sunucusu geçmişi yok (Roblox'a bağlanıldığında otomatik kaydedilir).";
            d["hist.summary_count_fmt"] = "Son {0} benzersiz Roblox oyun sunucusu listelendi.";

            // Page 3: 4 Dynamic Grid Modes & Cell Badges
            d["diag.col.check"] = "Kontrol";
            d["diag.col.status"] = "Durum";
            d["diag.col.details"] = "Detaylar";
            d["diag.col.rec"] = "Öneri";
            d["diag.cell.passed"] = "BAŞARILI";
            d["diag.cell.warn"] = "SORUN / UYARI";

            d["region.col.target"] = "Bölge / Hedef";
            d["region.col.host"] = "Sunucu";
            d["region.col.ip"] = "IP Adresi";
            d["region.col.ping"] = "Ping";
            d["region.col.jitter"] = "Dalgalanma";
            d["region.col.status"] = "Durum";

            d["wizard.col.tier"] = "Kademe ve Yöntem";
            d["wizard.col.impact"] = "Hız Etkisi";
            d["wizard.col.dns"] = "DNS";
            d["wizard.col.pass"] = "Başarı";
            d["wizard.col.rtt"] = "Süre";
            d["wizard.col.result"] = "Sonuç";
            d["wizard.cell.selected"] = "★ SEÇİLDİ";
            d["wizard.cell.passed"] = "BAŞARILI";
            d["wizard.cell.partial"] = "KISMİ";
            d["wizard.cell.failed"] = "BAŞARISIZ";

            d["hist.col.time"] = "Saat";
            d["hist.col.endpoint"] = "Sunucu IP:Port";
            d["hist.col.region"] = "Bölge";
            d["hist.col.ping"] = "Ping";
            d["hist.col.status"] = "Durum";
            d["hist.cell.high_ping"] = "⚠ Uzak / Yüksek Ping";
            d["hist.cell.eu_low"] = "Avrupa (Düşük Ping)";
            d["hist.cell.normal"] = "Normal";

            // Auto-Update UI & Prompts
            d["update.check_btn"] = "Güncelleme Kontrolü";
            d["update.checking_btn"] = "Kontrol Ediliyor...";
            d["update.downloading"] = "Güncelleme indiriliyor...";
            d["update.downloading_short"] = "İndiriliyor...";
            d["update.install_prompt"] = "Yeni sürüm indirilsin ve otomatik kurulsun mu?";
            d["update.up_to_date"] = "Güncel sürümü kullanıyorsunuz.";
            d["update.available_title"] = "Güncelleme Mevcut";
            d["update.summary_available_fmt"] = "Yeni sürüm mevcut: v{0} (Mevcut: v{1})";
            d["update.summary_err_fmt"] = "Güncelleme kontrolü başarısız: {0}";
            d["update.err_dialog_fmt"] = "Güncelleme kontrolü başarısız:\n{0}";
            d["update.browser_prompt_fmt"] = "VeloDPI için yeni bir sürüm yayınlandı!\n\nMevcut Sürüm: v{0}\nYeni Sürüm: v{1}\n\nİndirme sayfasını tarayıcıda açmak ister misiniz?";
            d["update.download_failed"] = "Güncelleme indirilemedi.";
            d["update.launch_failed"] = "Güncelleyici başlatılamadı.";

            // System Tray & Balloon Notifications
            d["tray.show"] = "Uygulamayı Göster";
            d["tray.ping_init"] = "Anlık Ping: Ölçülüyor...";
            d["tray.ping_fmt"] = "Anlık Ping: {0} ({1})";
            d["tray.server_waiting"] = "Oyun Sunucusu: Bekleniyor...";
            d["tray.server_prefix"] = "Oyun Sunucusu: ";
            d["tray.server_warn_prefix"] = "Oyun Sunucusu: ⚠ ";
            d["tray.start"] = "Motoru Başlat";
            d["tray.stop"] = "Motoru Durdur";
            d["tray.restart"] = "🔄 Motoru Yeniden Başlat";
            d["tray.wizard"] = "✨ En Hafif Ayarı Bul";
            d["tray.overlay"] = "Oyun İçi Mini Ping Çubuğu (Ctrl+Shift+O)";
            d["tray.profile_menu"] = "Çalışma Profili";
            d["tray.dns_menu"] = "DNS Sunucusu";
            d["tray.custom_dns"] = "Özel DNS (IP:Port)...";
            d["tray.flush_dns"] = "İnternet Önbelleğini Yenile";
            d["tray.check_update"] = "Güncelleme Kontrolü";
            d["tray.exit"] = "Tamamen Çıkış";
            d["tray.notify_active"] = "VeloDPI — Aktif";
            d["tray.notify_stopped"] = "VeloDPI — Kapalı";
            d["tray.tip.started_hotkey"] = "DPI Motoru Başlatıldı (Ctrl+Shift+D)";
            d["tray.tip.stopped_hotkey"] = "DPI Motoru Durduruldu (Ctrl+Shift+D)";
            d["tray.tip.minimized"] = "Uygulama sağ alt sistem tepsisinde çalışmaya devam ediyor (Kısayol: Ctrl+Shift+D).";
            d["tray.tip.autoescalate_title"] = "VeloDPI — Otomatik Yükseltme";
            d["tray.tip.autoescalate_fmt"] = "Erişim doğrulanamadı; otomatik üst kademeye geçildi: {0}";
            d["tray.tip.gamemode_title"] = "VeloDPI — Oyun Modu";
            d["tray.tip.gamemode_body"] = "Roblox/Discord algılandı; DPI motoru otomatik başlatıldı.";
            d["tray.tip.start_err_title"] = "VeloDPI — Başlatma Hatası";
            d["tray.tip.high_ping_title"] = "VeloDPI — Yüksek Ping Uyarısı";

            // In-Game Mini Overlay
            d["overlay.stopped"] = "VeloDPI • Kapalı";
            d["overlay.ready"] = "Hazır";

            // Dialogs & MessageBoxes
            d["dlg.error_title"] = "Hata";
            d["dlg.info_title"] = "Bilgi";
            d["dlg.engine_error_title"] = "VeloDPI — Hata";
            d["dlg.dns.title"] = "Özel DNS (IPv4:Port)";
            d["dlg.dns.prompt"] = "Özel DNS IPv4 veya IPv4:Port girin (ör. 1.0.0.1 veya 94.140.15.15:5353):";
            d["dlg.dns.cancel"] = "İptal";
            d["dlg.dns.apply"] = "Uygula";
            d["dlg.dns.invalid"] = "Geçersiz format! Örnek: 1.0.0.1 veya 94.140.15.15:5353";

            d["dlg.defender.title"] = "Windows Güvenliği (Defender) İstisna Rehberi";
            d["dlg.defender.body"] =
                "Windows Güvenliği (Defender) veya antivirüs yazılımı WinDivert64.sys sürücüsünü engellerse:\r\n" +
                "1. Başlat > Windows Güvenliği > Virüs ve tehdit koruması bölümünü açın.\r\n" +
                "2. 'Virüs ve tehdit koruması ayarları' altından 'Ayarları yönet'e tıklayın.\r\n" +
                "3. 'Dışlamalar' (Exclusions) bölümünde 'Dışlama ekle veya kaldır' > 'Bir dışlama ekle' > 'Klasör' seçin.\r\n" +
                "4. Uygulamanın bulunduğu klasörü seçip onaylayın (WinDivert.dll ve WinDivert64.sys bu klasördedir).";
            d["dlg.defender.open_btn"] = "🛡️ Windows Güvenliği'ni Aç";
            d["dlg.defender.close_btn"] = "Kapat";
            d["dlg.defender.open_err_fmt"] = "Windows Güvenliği açılamadı:\n{0}";

            d["dlg.tweaks.title"] = "Windows Ağ İnce Ayarı";
            d["dlg.tweaks.confirm_enable"] =
                "Windows TCP ağ gecikmesi ince ayarı (NetworkThrottlingIndex = -1, etkin NIC'lerde TcpAckFrequency = 1 ve TCPNoDelay = 1) yedeklenerek uygulanacaktır.\n\n" +
                "Not: TCP web/Roblox CDN/Discord API hızlandırır, oyun içi UDP trafiğine dokunmaz. İstediğiniz zaman tek tıkla geri alabilirsiniz.\n\n" +
                "Devam edilsin mi?";
            d["dlg.tweaks.confirm_restore"] =
                "Windows ağ ayarları kaydedilmiş yedekten orijinal haline geri yüklenecektir.\n\n" +
                "Devam edilsin mi?";
            d["dlg.tweaks.done"] = "İşlem tamamlandı.";
            d["dlg.tweaks.failed"] = "İşlem başarısız.";

            d["dlg.report.title"] = "Tanı ve Destek Raporunu Dışa Aktar";
            d["dlg.report.filter"] = "Metin Raporu (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            d["dlg.report.saved"] = "Destek ve tanı raporu başarıyla dışa aktarıldı.";
            d["dlg.report.err_fmt"] = "Rapor dışa aktarılamadı:\n{0}";

            d["dlg.profile.export_title"] = "Profil ve Alan Adı Listesini Dışa Aktar";
            d["dlg.profile.import_title"] = "Profil Dosyası İçe Aktar";
            d["dlg.profile.filter"] = "VeloDPI Profil (*.json)|*.json|Tüm Dosyalar (*.*)|*.*";
            d["dlg.profile.exported"] = "Profil ve alan adı listesi başarıyla dışa aktarıldı.";
            d["dlg.profile.export_err_fmt"] = "Profil dışa aktarılamadı:\n{0}";
            d["dlg.profile.imported_with_domains"] = "Profil ve alan adı listesi başarıyla içe aktarıldı ve kaydedildi.";
            d["dlg.profile.imported"] = "Profil başarıyla içe aktarıldı.";
            d["dlg.profile.import_err_fmt"] = "Profil içe aktarılamadı:\n{0}";

            d["dlg.domains.read_err_fmt"] = "{0} okunamadı:\n{1}";
            d["dlg.domains.save_err_fmt"] = "Liste kaydedilemedi:\n{0}";
            d["dlg.domains.saved_whitelist_fmt"] = "Hariç tutma (Whitelist) listesi kaydedildi ({0} kayıt){1}.";
            d["dlg.domains.saved_whitelist_live_suffix"] = " ve canlı motora uygulandı";
            d["dlg.domains.saved_live_fmt"] = "Alan adı listesi kaydedildi ({0} kayıt) ve filtreli motora anında uygulandı.";
            d["dlg.domains.saved_fmt"] = "Alan adı listesi başarıyla kaydedildi ({0} kayıt).";

            d["dlg.engine.missing_list_fmt"] = "Alan adı listesi bulunamadı: {0}";
            d["dlg.engine.unknown_err"] = "Bilinmeyen başlatma hatası.";
            d["dlg.engine.start_err_fmt"] = "DPI motoru başlatılamadı:\n\n{0}";
            d["dlg.autostart.err_fmt"] = "Otomatik başlatma ayarı uygulanamadı:\n\n{0}";
            d["dlg.autostart.task_err"] = "Görev Zamanlayıcı güncellenemedi.";

            // Control Tooltips (ApplyTooltips)
            d["tip.lang_toggle"] = "Arayüz dilini Türkçe / İngilizce (TR / EN) arasında değiştirir.";
            d["tip.compact_toggle"] = "Sade, küçük pencere (Basit Görünüm) ile Gelişmiş Görünüm arasında geçiş yapar.";
            d["tip.quick_wizard"] = "1. kademeden (en hafif, %0 ek yük) başlayarak bağlantınızı açan en hızlı ayarı tek tıkla bulur ve uygular.";
            d["tip.start_stop"] = "DPI engel aşma motorunu başlatır veya durdurur. Genel kısayol: Ctrl+Shift+D";
            d["tip.exit_tray"] = "Uygulamayı sağ alt tepsiye gizler; motor arka planda çalışmaya devam eder (X tuşu tamamen kapatır).";
            d["tip.compact_advanced"] = "Tüm sekmelere ve detaylı ayarlara erişmek için Gelişmiş Görünüme döner.";
            d["tip.compact_start_stop"] = "DPI engel aşma motorunu başlatır veya durdurur (Ctrl+Shift+D).";
            d["tip.compact_wizard"] = "Gelişmiş görünüme geçip tek tıkla en hafif çalışan ayarı otomatik bulur.";
            d["tip.status_badge"] = "VeloDPI koruma motorunun o an aktif olup olmadığını gösterir.";
            d["tip.cbo_profile"] = "Engel aşma yöntemini seçin. Hangisini seçeceğinizden emin değilseniz '✨ En Hafif Ayarı Bul' sihirbazını kullanın.";
            d["tip.cbo_dns"] = "DNS sunucusunu seçin. ISS DNS engeli varsa Port 5353 veya Şifreli DoH seçeneklerini kullanın.";
            d["tip.custom_dns"] = "Özel DNS (IP:Port) adresi tanımlayın (ör. 1.0.0.1 veya 94.140.15.15:5353).";
            d["tip.uptime"] = "Motorun kesintisiz aktif çalışma süresi.";
            d["tip.card_ping"] = "Roblox içerik sunucusuna (tr.rbxcdn.com) olan anlık gecikme, paket kaybı ve TCP tekrar iletim sayısı.";
            d["tip.card_protect"] = "DPI engelini aşmak için güvenli şekilde parçalanan HTTPS/TLS bağlantı sayısı ve koruma durumu.";
            d["tip.card_server"] = "Motor tarafından son yakalanan alan adı ve aktif Roblox oyun sunucusu bölgesi.";
            d["tip.nav_overview"] = "Canlı motor olaylarını izleyin, ISS hazır ayarlarını seçin ve DNS önbelleğini temizleyin.";
            d["tip.nav_speedtest"] = "Farklı DNS sağlayıcılarının yanıt hızını ve ping kararlılığını (jitter) test edin.";
            d["tip.nav_settings"] = "Başlangıç, ağ koruması, whitelist, oyun modu ve alan adı listesini yönetin.";
            d["tip.nav_diagnostics"] = "Kademeli En Hafif Ayar Sihirbazı, bağlantı tanısı, sunucu geçmişi ve bölge ping araçları.";
            d["tip.clear_log"] = "Günlük penceresindeki eski kayıt satırlarını temizler.";
            d["tip.flush_dns"] = "Windows DNS önbelleğini sıfırlar ve Roblox alan adlarını önceden ısıtır.";
            d["tip.run_benchmark"] = "Tüm DNS sağlayıcılarının Roblox CDN hızını ve ping/jitter değerini paralel ölçer.";
            d["tip.autotune"] = "En düşük ping + jitter sunan en hızlı DNS sunucusunu otomatik seçer.";
            d["tip.chk_autostart"] = "Bilgisayar açıldığında (pilde dahil) kayıtlı profil, DNS ve tüm ayarlarınızla arka planda sessizce otomatik çalışmaya başlar.";
            d["tip.chk_gamemode"] = "Roblox veya Discord açıldığında DPI motorunu otomatik olarak başlatır.";
            d["tip.chk_gamemode_stop"] = "Otomatik başlatılan motoru, Roblox ve Discord tamamen kapandıktan 15 saniye sonra otomatik durdurur.";
            d["tip.chk_overlay"] = "Ekranın sağ üstünde tıklamaları oyuna geçiren şeffaf anlık ping ve bölge çubuğu gösterir (Ctrl+Shift+O).";
            d["tip.chk_sound"] = "Kısayol tuşları veya otomatik kademe yükseltme tetiklendiğinde kısa bir sistem sesli bildirimi çalar.";
            d["tip.chk_quic"] = "Tarayıcı ve uygulamaların yavaş QUIC/UDP 443 yerine hızlı HTTPS/TCP 443 bağlantısına düşmesini sağlar (Önerilen).";
            d["tip.chk_whitelist"] = "Bankacılık, e-Devlet ve anti-cheat alan adlarına DPI müdahalesini tamamen devre dışı bırakır (Önerilen).";
            d["tip.chk_autoheal"] = "Ağ değişiminde hafızadaki profili uygular, DNS/DoH önbelleğini yeniler ve erişim düşerse üst kademeye yükseltir.";
            d["tip.cbo_isp"] = "İnternet sağlayıcınız için önerilen profil, DNS/DoH ve QUIC ayarlarını tek tıkla seçin.";
            d["tip.btn_apply_isp"] = "Seçilen ISS hızlı ayar profilini uygular.";
            d["tip.btn_tweaks"] = "Web ve oyun indirme gecikmesini azaltmak için Windows ağ ayarlarını optimize eder; istediğiniz zaman tek tıkla geri alabilirsiniz.";
            d["tip.btn_defender"] = "Windows Güvenliği uyarı verirse klasörü güvenilir olarak nasıl ekleyeceğinizi adım adım gösterir.";
            d["tip.btn_export_profile"] = "Mevcut profil, DNS, koruma ayarları ve alan adı listenizi .json dosyası olarak dışa aktarır.";
            d["tip.btn_import_profile"] = "Daha önce dışa aktardığınız .json profil dosyasını içe aktarır.";
            d["tip.btn_edit_blacklist"] = "Filtreli modda DPI bypass uygulanacak alan adları listesini düzenler.";
            d["tip.btn_edit_whitelist"] = "Banka, e-Devlet ve anti-cheat gibi DPI işleminden hariç tutulacak siteleri düzenler.";
            d["tip.txt_quick_add"] = "Tam URL veya alan adı girin (ör. https://discord.com/app) ve Enter'a veya '+ Site Ekle'ye basın.";
            d["tip.btn_quick_add"] = "Girilen URL'den temiz alan adını çıkarıp yinelenen yoksa editöre ekler.";
            d["tip.txt_search"] = "Aktif listede anlık arama yapar ve ilk eşleşen satıra odaklanır.";
            d["tip.btn_save_list"] = "Editördeki aktif listeyi diske kaydeder ve çalışan motoru anında günceller.";
            d["tip.btn_reload_list"] = "Diskteki kayıtlı listeyi editöre yeniden yükler.";
            d["tip.preset_both"] = "Sadece Roblox ve Discord alan adlarını editöre yükler (en hafif liste).";
            d["tip.preset_roblox"] = "Yalnızca Roblox alan adlarını editöre yükler.";
            d["tip.preset_discord"] = "Yalnızca Discord alan adlarını editöre yükler.";
            d["tip.preset_tr_general"] = "Roblox, Discord ve Türkiye'de sık engellenen ek siteleri editöre yükler.";
            d["tip.btn_diag"] = "WinDivert sürücüsü, çakışan araçlar, canlı HTTPS/TLS ve DoH erişimini kontrol eder.";
            d["tip.btn_region_ping"] = "İstanbul CDN, Frankfurt, Amsterdam, Londra ve Discord sunucularına olan ping/jitter değerlerini ölçer.";
            d["tip.btn_wizard"] = "6 kademeli testle en hafif (%0 hız etkili) yöntemden başlayıp ISS'nizde sorunsuz çalışan en uygun ayarı bulur.";
            d["tip.btn_history"] = "Oturum boyunca bağlandığınız son 10 benzersiz Roblox oyun sunucusunu bölge ve ping bilgileriyle listeler.";
            d["tip.chk_stop_first"] = "Açıkken ilk çalışan en hafif kademede taramayı durdurur (hızlı kurulum); kapalıyken 6 kademenin tamamını karşılaştırır.";
            d["tip.btn_export_report"] = "Tanı, bölge ping ve temizlenmiş günlükleri yerel yol/kullanıcı adı olmadan .txt dosyasına aktarır.";
            d["tip.btn_check_update"] = "GitHub üzerinde yeni bir VeloDPI sürümü yayınlanıp yayınlanmadığını kontrol eder.";

            // NetworkTools User-Visible Strings (Grids, Wizard Tiers, Diagnostics, Regions)
            d["nt.region.istanbul_cdn"] = "İstanbul Roblox CDN";
            d["nt.region.frankfurt"] = "Avrupa Merkez (Frankfurt)";
            d["nt.region.amsterdam"] = "Avrupa Batı (Amsterdam)";
            d["nt.region.london"] = "Avrupa Kuzey (Londra)";
            d["nt.region.discord"] = "Discord Gateway";

            d["nt.status.ok"] = "Başarılı";
            d["nt.status.error"] = "Hata";
            d["nt.status.timeout"] = "Zaman aşımı";
            d["nt.status.ping_timeout"] = "Ping Zaman Aşımı";
            d["nt.status.dns_failed"] = "DNS Başarısız";
            d["nt.status.dns_unresolved"] = "DNS çözümlenemedi";
            d["nt.status.dns_poisoned"] = "DNS Zehirli / Geçersiz IP";
            d["nt.status.tcp_timeout"] = "TCP Zaman aşımı";
            d["nt.status.conn_reset_dpi"] = "Bağlantı sıfırlandı (DPI/Engel)";
            d["nt.status.isp_redirect"] = "ISS Yönlendirme Engeli";
            d["nt.status.tls_cert_err"] = "TLS/SSL sertifika hatası";

            d["nt.autotune.best_ping_fmt"] = "En iyi DNS: {0} ({1}) — Ping: {2} ms, Jitter: {3} ms, DNS: {4} ms";
            d["nt.autotune.best_dns_fmt"] = "En iyi DNS: {0} ({1}) — DNS: {2} ms (ICMP ping yanıtı yok)";
            d["nt.autotune.none"] = "Hiçbir DNS sunucusundan yanıt alınamadı. Ağ bağlantınızı kontrol edin.";

            d["nt.update.no_release"] = "Henüz yayınlanmış sürüm bulunamadı (Sürümünüz güncel).";
            d["nt.update.rate_limit"] = "GitHub API istek sınırına ulaşıldı. Daha sonra tekrar deneyin.";
            d["nt.update.failed"] = "GitHub sürüm kontrolü başarısız.";
            d["nt.update.tag_parse_err"] = "GitHub sürüm etiketi okunamadı.";

            d["nt.tier1.name"] = "Kademe 1: Seçili Siteler (Liste Modu)";
            d["nt.tier1.impact"] = "%0 Hız Etkisi (En Hafif)";
            d["nt.tier2.name"] = "Kademe 2: Hafif & Hızlı (%0 Kayıp)";
            d["nt.tier2.impact"] = "%0 Hız Etkisi (Çok Hafif)";
            d["nt.tier3.name"] = "Kademe 3: Akıllı Dengeli (Önerilen)";
            d["nt.tier3.impact"] = "Sıfır Takılma (Dengeli)";
            d["nt.tier4.name"] = "Kademe 4: Akıllı Dengeli + Alternatif DNS (5353)";
            d["nt.tier4.impact"] = "Dengeli (Port 5353)";
            d["nt.tier5.name"] = "Kademe 5: Tam Güç (Katı ISS + 5353 DNS)";
            d["nt.tier5.impact"] = "Tam Güç (Katı ISS)";
            d["nt.tier6.name"] = "Kademe 6: Maksimum Kalkan (Tam Güç + Şifreli DoH)";
            d["nt.tier6.impact"] = "Maksimum Kalkan (DoH)";
            d["nt.wizard.not_tested"] = "Test edilemedi";
            d["nt.wizard.row_summary_fmt"] = "{0}/{1} hedef ({2} ms) — {3}";
            d["nt.wizard.cancelled_count_fmt"] = "Tarama kullanıcı tarafından durduruldu ({0}/{1} kademe test edildi).";
            d["nt.wizard.recommended_fmt"] = "Önerilen: {0} | {1} | DNS: {2} ({3}/{4} hedef, ort. {5} ms)";
            d["nt.wizard.partial_fmt"] = "Kısmi erişim ({0}/{1} hedef) — En iyi sonuç: {2} | DNS: {3}. Antivirüs/ağ kısıtlaması olabilir.";
            d["nt.wizard.none_fmt"] = "Çalışan bir bypass kademesi bulunamadı ({0}).";

            d["nt.roblox.london"] = "Londra (UK)";
            d["nt.roblox.warsaw"] = "Varşova (PL)";
            d["nt.roblox.us"] = "Kuzey Amerika (US)";
            d["nt.roblox.asia"] = "Asya (SG/JP)";
            d["nt.roblox.global"] = "Roblox Global Sunucu";
            d["nt.roblox.game_server"] = "Roblox Oyun Sunucusu";
            d["nt.roblox.high_ping_advice_fmt"] = "Uzak veya yüksek pingli sunucu ({0} • {1} ms). Daha düşük ping için farklı bir sunucuya bağlanmayı deneyebilirsiniz.";

            d["nt.diag.windivert.name"] = "WinDivert Sürücü ve Filtre";
            d["nt.diag.windivert.ok_details"] = "WinDivert.dll ve WinDivert64.sys mevcut; filtre derlemesi başarılı.";
            d["nt.diag.windivert.ok_rec"] = "Sürücü bileşenleri çalışmaya hazır.";
            d["nt.diag.windivert.fail_rec"] = "WinDivert.dll ve WinDivert64.sys dosyalarının uygulama klasöründe olduğundan ve antivirüs tarafından engellenmediğinden emin olun.";

            d["nt.diag.conflicts.name"] = "Çakışan Yazılım / Servis";
            d["nt.diag.conflicts.ok_details"] = "Çakışan DPI aracı (GoodbyeDPI/winws), WARP veya Kaspersky engeli algılanmadı.";
            d["nt.diag.conflicts.ok_rec"] = "Ek işlem gerekmiyor.";
            d["nt.diag.conflicts.found_fmt"] = "Algılanan çakışmalar: {0}";
            d["nt.diag.conflicts.kaspersky_rec"] = "Kaspersky kullanıyorsanız WinDivert64.sys dosyasını güvenilir/istisna listesine ekleyin; diğer DPI veya WARP servislerini kapatın.";
            d["nt.diag.conflicts.other_rec"] = "Çakışan DPI araçlarını (GoodbyeDPI/winws) veya Cloudflare WARP servisini durdurup motoru yeniden başlatın.";

            d["nt.diag.https.name"] = "Canlı HTTPS / TLS Erişimi";
            d["nt.diag.https.ok_rec"] = "Roblox, CDN ve Discord hedeflerine TLS bağlantısı sağlıklı.";
            d["nt.diag.https.fail_rec"] = "Erişim engeli veya zaman aşımı var. DPI motorunu başlatın ve Cloudflare veya Port 5353 (AdGuard/OpenDNS) DNS seçin.";

            d["nt.diag.doh.name"] = "Şifreli DoH (1.1.1.1) Erişimi";
            d["nt.diag.doh.ok_details_fmt"] = "1.1.1.1 DoH aktif ({0} ms) — tr.rbxcdn.com -> {1}";
            d["nt.diag.doh.ok_rec"] = "Şifreli DoH sorguları sorunsuz çalışıyor.";
            d["nt.diag.doh.unexpected_fmt"] = "DoH beklenmeyen yanıt döndürdü (HTTP {0}, {1} ms).";
            d["nt.diag.doh.unexpected_rec"] = "Ağınızda DoH engeli olabilir; DPI motorunu ve Port 5353 DNS seçeneğini deneyin.";
            d["nt.diag.doh.unreachable_fmt"] = "1.1.1.1 DoH erişilemedi ({0}).";
            d["nt.diag.doh.unreachable_rec"] = "İnternet bağlantınızı veya güvenlik duvarınızı kontrol edin; DNS olarak AdGuard/OpenDNS (Port 5353) deneyin.";

            d["nt.tweaks.admin_denied"] = "Sistem kayıt defterine (HKLM) yazma izni reddedildi. Lütfen uygulamayı Yönetici olarak çalıştırın.";

            return d;
        }

        private static Dictionary<string, string> CreateEnStrings()
        {
            Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Window & Sidebar Navigation
            d["app.window_title_fmt"] = "VeloDPI v{0} — Smart DPI Bypass & Game Network Accelerator";
            d["nav.overview"] = "⌂   Overview";
            d["nav.speedtest"] = "⚡  Speed Test";
            d["nav.settings"] = "⚙   Settings & Sites";
            d["nav.diagnostics"] = "🔧  Setup & Tests";

            // Legacy 4 tab titles (backward-compatible)
            d["tab.log"] = "1. Live Activity";
            d["tab.benchmark"] = "2. DNS Speed Test";
            d["tab.settings"] = "3. Settings & Sites";
            d["tab.diagnostics"] = "4. Auto Setup & Tests";

            // Header & Hero Selectors
            d["header.title"] = "VeloDPI";
            d["header.subtitle"] = "Smart DPI Accelerator • Ctrl+Shift+D";
            d["header.profile"] = "Engine Profile:";
            d["header.profile_short"] = "Profile";
            d["header.scope_short"] = "Scope / List";
            d["header.dns"] = "DNS:";
            d["header.dns_short"] = "DNS";

            // Custom Profile & Target Scope
            d["profile.custom.short"] = "Custom (Advanced)";
            d["profile.custom.display"] = "Custom — Uses techniques from Settings > Custom Profile";
            d["profile.custom.tip"] = "Applies the individual bypass techniques you checked under Settings > Custom Profile.";
            d["scope.all_traffic"] = "All Traffic (Every Connection)";
            d["scope.roblox_only"] = "Roblox Only";
            d["scope.discord_only"] = "Discord Only";
            d["scope.roblox_discord"] = "Roblox + Discord";
            d["scope.custom_list"] = "Custom List (Settings)";
            d["tip.cbo_scope"] = "Controls which sites the selected profile applies to. 'All Traffic' masks every connection regardless of list.";

            // Settings Sub-Tabs & Custom Bypass Profile Builder
            d["settings.subtab.general"] = "⚙ General Settings & Site Lists";
            d["settings.subtab.custom"] = "🎛️ Custom Profile (Bypass Techniques)";
            d["custom.header"] = "Custom Profile — Bypass & Masking Techniques";
            d["custom.sub"] = "When Profile is set to 'Custom' on Overview, all checked techniques below run together.";
            d["custom.copy_label"] = "Copy Preset:";
            d["custom.copy.pure"] = "Light & Fast";
            d["custom.copy.balanced"] = "Balanced";
            d["custom.copy.classic"] = "Classic";
            d["custom.copy.badseq"] = "Full Power";
            d["custom.activate_btn"] = "✓ Use Custom Profile";
            d["custom.activated_log"] = "[CUSTOM PROFILE] Active profile switched to 'Custom (Advanced)'.";
            d["custom.copied_log_fmt"] = "[CUSTOM PROFILE] Copied techniques from '{0}' preset.";
            d["custom.grp.tls"] = "TLS / SNI Fragmentation";
            d["custom.grp.fake"] = "Fake Packet (Desync)";
            d["custom.grp.http"] = "HTTP & Passive DPI Protection";
            d["custom.grp.proto"] = "UDP & Protocol Layer";
            d["custom.chk.tls_frag"] = "TLS ClientHello Split (2-Way)";
            d["custom.chk.tls_3way"] = "3-Way Aggressive TLS Split";
            d["custom.chk.reverse"] = "Reverse Order Send (Out-of-Order)";
            d["custom.chk.mid_sni"] = "Mid-SNI Split (Cut Inside Hostname)";
            d["custom.chk.rand_sni"] = "Random SNI Jitter (±2 Bytes)";
            d["custom.chk.fake_autottl"] = "Auto-TTL Fake Packet (Smart Hops)";
            d["custom.chk.fake_ttl5"] = "Fixed TTL=5 Fake Packet";
            d["custom.chk.fake_badseq"] = "BadSeq Fake Packet (Seq - 10000)";
            d["custom.chk.fake_chksum"] = "Wrong TCP Checksum Fake";
            d["custom.chk.fake_dynamic"] = "Dynamic Realistic Fake TLS Pool";
            d["custom.chk.fake_burst2x"] = "2x Double Fake Burst";
            d["custom.chk.http_host"] = "HTTP Host Header Tamper (hOsT:)";
            d["custom.chk.http_frag"] = "HTTP (Port 80) Request Split";
            d["custom.chk.passive_dpi"] = "Passive DPI Drop (Fake 302 Redirects)";
            d["custom.chk.quic"] = "Block QUIC (UDP 443) → TCP";
            d["custom.chk.discord_rtc"] = "Discord Voice (RTC) UDP Desync";
            d["custom.chk.discord_multi"] = "Discord 2x Short-TTL Multi-Desync";
            d["custom.chk.ipv6_dns"] = "IPv6 DNS Leak Protection";
            d["header.custom_dns"] = "Custom";
            d["header.custom_dns_btn"] = "Custom";
            d["header.lang_toggle"] = "EN | TR";

            // Main Action & Mode Buttons
            d["btn.start"] = "START ENGINE";
            d["btn.stop"] = "STOP ENGINE";
            d["btn.stop_connection"] = "STOP CONNECTION";
            d["btn.compact"] = "◱ Simple";
            d["btn.compact_mode"] = "◱ Simple";
            d["btn.advanced"] = "◰ Advanced";
            d["btn.background"] = "Background";
            d["btn.tray"] = "Tray";
            d["btn.wizard"] = "✨ Auto Setup";
            d["btn.wizard_compact"] = "✨ Find Best Setup";

            // 5 Engine Profiles (DpiMode)
            d["profile.autottl.short"] = "Smart Balanced (Recommended)";
            d["profile.autottl.display"] = "Smart Balanced (Recommended) — Smooth & zero-stutter on all sites";
            d["profile.autottl.tip"] = "Works smoothly with zero stutter or speed loss across most ISPs (Türk Telekom, TurkNet, Kablonet, etc.).";

            d["profile.purefrag.short"] = "Light & Fast (0% Loss)";
            d["profile.purefrag.display"] = "Light & Fast — 0% speed impact, for light DPI blocks";
            d["profile.purefrag.tip"] = "Uses pure TLS fragmentation without fake packets; zero impact on ping or download speed.";

            d["profile.ttl5.short"] = "Classic Compatibility";
            d["profile.ttl5.display"] = "Classic Compatibility — For older routers and network adapters";
            d["profile.ttl5.tip"] = "Standard fixed-TTL compatibility mode for older routers or custom NICs.";

            d["profile.filtered.short"] = "Selected Sites (List Mode)";
            d["profile.filtered.display"] = "Selected Sites (List Mode) — Only applies to listed domains";
            d["profile.filtered.tip"] = "Only processes domains listed in Settings & Sites; leaves all other traffic completely untouched.";

            d["profile.badseq.short"] = "Full Power (Strict ISP)";
            d["profile.badseq.display"] = "Full Power (Strict ISP) — For Superonline & strict DPI";
            d["profile.badseq.tip"] = "Strongest DPI bypass strategy tuned for strict ISPs such as Superonline Fiber.";
            d["profile.max_shield.short"] = "Max Shield (Full Power + Encrypted DoH)";

            // 9 Built-in DNS Options + Custom DNS Format
            d["dns.cloudflare"] = "Cloudflare — Fast (1.1.1.1)";
            d["dns.quad9"] = "Quad9 — Secure (9.9.9.9)";
            d["dns.adguard"] = "AdGuard — Ad-Blocking (94.140.14.140)";
            d["dns.adguard_5353"] = "AdGuard — Bypass Port 5353";
            d["dns.opendns_5353"] = "OpenDNS — Bypass Port 5353";
            d["dns.doh_cloudflare"] = "Encrypted DoH — Cloudflare (Safest)";
            d["dns.doh_opendns"] = "Encrypted DoH — OpenDNS";
            d["dns.doh_adguard"] = "Encrypted DoH — AdGuard";
            d["dns.doh_google"] = "Encrypted DoH — Google";
            d["dns.custom_fmt"] = "Custom DNS ({0})";

            // Status Badges & Common Status Labels
            d["status.running"] = "●  ACTIVE / RUNNING";
            d["status.active_full"] = "●  ACTIVE • Protection On";
            d["status.running_compact"] = "●  ACTIVE";
            d["status.stopped"] = "●  STOPPED";
            d["status.starting"] = "●  STARTING...";
            d["status.stopping"] = "●  STOPPING...";
            d["status.measuring"] = "Measuring...";
            d["status.waiting"] = "Waiting...";
            d["status.unreachable"] = "Unreachable";
            d["status.server_waiting"] = "Game Server: Waiting...";
            d["status.uptime"] = "Uptime";
            d["status.uptime_fmt"] = "Uptime: {0:00}:{1:00}:{2:00}";
            d["status.stopped_label"] = "Status: Stopped";
            d["common.ok"] = "OK";
            d["common.failed"] = "Failed";
            d["common.on"] = "On";
            d["common.off"] = "Off";

            // Page 0 Telemetry Cards & Compact View Formats
            d["telemetry.ping_title"] = "Live Ping";
            d["telemetry.ping_sub_fmt"] = "DNS: {0} • Loss: {1:0.0}% • Retrans: {2}";
            d["telemetry.ping_sub_init_fmt"] = "DNS: {0} • Loss: 0.0%";
            d["telemetry.server_title"] = "Game Server";
            d["telemetry.server_warn_ping_fmt"] = "⚠ Distant/High Ping: {0} ({1} ms)";
            d["telemetry.server_warn_fmt"] = "⚠ Distant Server: {0} ({1})";
            d["telemetry.server_ok_ping_fmt"] = "Game Server: {0} ({1} ms)";
            d["telemetry.server_ok_fmt"] = "Game Server: {0} ({1})";
            d["telemetry.profile_prefix"] = "Profile: ";
            d["telemetry.protect_title"] = "Protection";
            d["telemetry.protect_exempt"] = "Banking & Anti-Cheat Exempt";
            d["telemetry.protect_active"] = "Protection Active";
            d["telemetry.protect_sub_fmt"] = "TLS: {0:N0} • DNS: {1:N0} • Exempt: {2:N0} • Blocked: {3:N0}";
            d["compact.profile_dns_fmt"] = "Profile: {0}  •  DNS: {1}";
            d["compact.metrics_fmt"] = "Ping: {0}  •  Loss: {1:0.0}%  •  Retrans: {2}";
            d["compact.server_ping_fmt"] = "{0}Game Server: {1} ({2} ms)";
            d["compact.server_fmt"] = "{0}Game Server: {1}";
            d["compact.hint"] = "Ctrl+Shift+D: Toggle Engine  •  Ctrl+Shift+O: Mini Overlay";

            // Page 0 Log Toolbar
            d["log.clear"] = "Clear Log";
            d["log.clear_short"] = "Clear";
            d["log.flush_dns"] = "Flush & Prewarm DNS";
            d["log.flush_short"] = "Flush DNS";
            d["log.flushing_short"] = "Flushing...";
            d["log.hint"] = "Live connection events and engine logs appear here";

            // ISP Presets
            d["isp.label"] = "ISP Quick Preset:";
            d["isp.select_placeholder"] = "Select ISP...";
            d["isp.apply"] = "Apply";
            d["isp.applied"] = "ISP preset applied";

            // Region Lock & Country Packs
            d["region.lock_checkbox"] = "Block Distant Roblox Servers (Europe Only)";
            d["region.lock_tooltip"] = "Blocks Asia, Americas, and Oceania Roblox game servers to force European servers only.";
            d["settings.chk.only_listed"] = "Apply DPI only to listed sites";
            d["tip.only_listed"] = "When enabled, your active profile (including Full Power) applies only to listed domains; all other sites stay untouched.";
            d["country.label"] = "Country Pack:";
            d["country.load_btn"] = "Load Pack";
            d["country.folder_btn"] = "Open Folder";
            d["country.loaded_log_fmt"] = "[COUNTRY PACK] Loaded '{0}' ({1} domains). Click 'Save List' to apply.";
            d["country.empty"] = "(no lists\\countries\\*.txt found)";

            // Page 1: Speed Test (DNS Benchmark & Auto-Tune)
            d["bench.start_btn"] = "Start Speed Test";
            d["bench.running_btn"] = "Testing...";
            d["bench.autotune_btn"] = "⚡ Pick Fastest DNS";
            d["bench.autotune_running_btn"] = "Optimizing...";
            d["bench.summary_idle"] = "Measure all DNS servers in one click or automatically pick the lowest-ping server.";
            d["bench.summary_running"] = "Testing all DNS providers in parallel, please wait...";
            d["bench.summary_autotune_running"] = "Automatically selecting the DNS server with lowest ping + jitter...";
            d["bench.summary_best_fmt"] = "Fastest CDN: {0} ({1}) — {2}, {3}{4}";
            d["bench.summary_reachable"] = "reachable";
            d["bench.summary_done"] = "Speed test finished; results are listed below.";
            d["bench.summary_empty"] = "No benchmark results received.";
            d["bench.summary_err_fmt"] = "Benchmark error: {0}";
            d["bench.autotune_err_fmt"] = "Auto-Tune error: {0}";
            d["bench.autotune_none"] = "No reachable DNS server found.";
            d["bench.autotune_done_fmt"] = "Auto-Tune complete: {0} ({1})";
            d["bench.col.provider"] = "Provider";
            d["bench.col.server"] = "Server IP";
            d["bench.col.domain"] = "Test Site";
            d["bench.col.resolved_ip"] = "Resolved IP";
            d["bench.col.dns_ms"] = "DNS Time";
            d["bench.col.ping"] = "Ping";
            d["bench.col.jitter"] = "Jitter";
            d["bench.col.status"] = "Status";

            // Page 2: Settings & Domain Editor
            d["settings.header"] = "General Settings, Game Mode & Connection Protection";
            d["settings.auto_note"] = "IPv6 leak protection, Discord voice fix, and silent game mode remain active automatically in the background.";
            d["settings.chk.autostart"] = "Start automatically with Windows using saved settings";
            d["settings.chk.gamemode"] = "Auto-start when Roblox or Discord launches";
            d["settings.chk.gamemode_stop"] = "Auto-stop when Roblox and Discord close";
            d["settings.chk.overlay"] = "In-game mini ping overlay (Ctrl+Shift+O)";
            d["settings.chk.whitelist"] = "Exempt banking, gov & anti-cheat domains";
            d["settings.chk.quic"] = "Browser QUIC fix (Recommended)";
            d["settings.chk.autoheal"] = "Auto-heal connection on network changes";
            d["settings.chk.sound"] = "Sound feedback on hotkeys & state changes";
            d["settings.btn.tweaks_checking"] = "⚡ Windows Net Tweaks: Checking";
            d["settings.btn.tweaks_active"] = "⚡ Windows Net Tweaks: Active (Revert)";
            d["settings.btn.tweaks_apply"] = "⚡ Windows Net Tweaks: Apply";
            d["settings.btn.tweaks_short"] = "⚡ Windows Net Tweaks";
            d["settings.btn.defender_guide"] = "🛡️ Antivirus Exclusion Guide";
            d["settings.btn.backup_export"] = "💾 Backup Settings";
            d["settings.btn.backup_import"] = "📂 Restore Backup";

            d["domains.btn.blacklist"] = "Bypassed Sites";
            d["domains.btn.whitelist"] = "Exempt Sites (Safe)";
            d["domains.btn.save"] = "Save List";
            d["domains.btn.reload"] = "Reload";
            d["domains.btn.quick_add"] = "+ Add Site";
            d["domains.presets_label"] = "Presets:";
            d["domains.preset.both"] = "Roblox+Discord";
            d["domains.preset.roblox"] = "Roblox Only";
            d["domains.preset.discord"] = "Discord Only";
            d["domains.preset.tr_general"] = "TR General";
            d["domains.preset_hint"] = "Click 'Save List' to apply.";
            d["domains.whitelist_info"] = "Banking, government, and anti-cheat sites in this list are completely excluded from DPI processing.";
            d["domains.search_label"] = "Find:";
            d["domains.search_matches_fmt"] = "{0} lines";
            d["domains.count_fmt"] = "{0} — {1} domains";
            d["domains.missing_fmt"] = "List not found: {0}";
            d["domains.kind_whitelist"] = "Exclusion (Whitelist) list";
            d["domains.kind_blacklist"] = "Domain list";

            // Page 3: Setup & Diagnostics Toolbar, Checkbox & Summary
            d["diag.btn.check"] = "🔍 Connection Check";
            d["diag.btn.check_running"] = "Checking...";
            d["diag.btn.region_ping"] = "🌍 Region Ping";
            d["diag.btn.region_running"] = "Measuring...";
            d["diag.btn.wizard"] = "✨ Find Best Setup";
            d["diag.btn.wizard_stop"] = "⏹️ Stop Scan";
            d["diag.btn.wizard_stop_short"] = "⏹️ Stop";
            d["diag.btn.wizard_stopping"] = "⏹️ Stopping...";
            d["diag.btn.wizard_stopping_short"] = "⏹️ Stop...";
            d["diag.btn.history"] = "📜 Server History";
            d["diag.btn.export_report"] = "📤 Export Report";
            d["diag.chk.stop_first"] = "Stop on first working lightest tier (Fast & recommended)";
            d["diag.summary_idle"] = "Not sure which profile to pick? Click '✨ Find Best Setup' to automatically find the fastest working setup.";
            d["diag.summary_checking"] = "Checking WinDivert driver, conflicting services, live TLS, and DoH reachability...";
            d["diag.summary_done_fmt"] = "Connection diagnostics finished: {0}/{1} checks passed.";
            d["diag.summary_empty"] = "No diagnostic results received.";
            d["diag.summary_err_fmt"] = "Diagnostics error: {0}";

            d["region.summary_running"] = "Measuring latency to Istanbul Roblox CDN, Frankfurt, Amsterdam, London, and Discord Gateway...";
            d["region.summary_fastest_fmt"] = "Lowest latency: {0} ({1} ms{2}){3}";
            d["region.summary_done"] = "Region ping test completed.";
            d["region.summary_empty"] = "No region ping results received.";
            d["region.summary_err_fmt"] = "Region ping error: {0}";
            d["region.summary_server_ping_fmt"] = "  |  Game Server: {0} ({1} ms)";
            d["region.summary_server_fmt"] = "  |  Game Server: {0}";

            d["wizard.summary_start"] = "⏳ Testing (1/6): Starting from the lightest (0% speed impact) method...";
            d["wizard.summary_stopping"] = "Stopping scan as requested...";
            d["wizard.summary_stopping_step_fmt"] = "⏹️ Stopping ({0}/{1}): {2}";
            d["wizard.summary_found_step_fmt"] = "✅ Found lightest working setup ({0}/{1}): {2}";
            d["wizard.summary_next_step_fmt"] = "⏳ Testing ({0}/{1}): Checked ({2}), trying next tier...";
            d["wizard.summary_eval_fmt"] = "⏳ Evaluating ({0}/{1}): Selecting optimal setup...";
            d["wizard.summary_cancelled"] = "Scan stopped by user.";
            d["wizard.summary_applied"] = "Optimal lightweight setup found and applied.";
            d["wizard.summary_none"] = "No working bypass tier found.";
            d["wizard.summary_none_hint"] = " (Check Antivirus/Defender exclusions or network connectivity.)";
            d["wizard.summary_err_fmt"] = "Scan error: {0}";

            d["hist.summary_empty"] = "No Roblox game servers recorded yet (automatically logged when you join a Roblox server).";
            d["hist.summary_count_fmt"] = "Showing last {0} unique Roblox game servers.";

            // Page 3: 4 Dynamic Grid Modes & Cell Badges
            d["diag.col.check"] = "Check";
            d["diag.col.status"] = "Status";
            d["diag.col.details"] = "Details";
            d["diag.col.rec"] = "Recommendation";
            d["diag.cell.passed"] = "PASSED";
            d["diag.cell.warn"] = "ISSUE / WARN";

            d["region.col.target"] = "Region / Target";
            d["region.col.host"] = "Host";
            d["region.col.ip"] = "IP Address";
            d["region.col.ping"] = "Ping";
            d["region.col.jitter"] = "Jitter";
            d["region.col.status"] = "Status";

            d["wizard.col.tier"] = "Tier & Method";
            d["wizard.col.impact"] = "Speed Impact";
            d["wizard.col.dns"] = "DNS";
            d["wizard.col.pass"] = "Pass";
            d["wizard.col.rtt"] = "Time";
            d["wizard.col.result"] = "Result";
            d["wizard.cell.selected"] = "★ SELECTED";
            d["wizard.cell.passed"] = "PASSED";
            d["wizard.cell.partial"] = "PARTIAL";
            d["wizard.cell.failed"] = "FAILED";

            d["hist.col.time"] = "Time";
            d["hist.col.endpoint"] = "Server IP:Port";
            d["hist.col.region"] = "Region";
            d["hist.col.ping"] = "Ping";
            d["hist.col.status"] = "Status";
            d["hist.cell.high_ping"] = "⚠ Distant / High Ping";
            d["hist.cell.eu_low"] = "Europe (Low Ping)";
            d["hist.cell.normal"] = "Normal";

            // Auto-Update UI & Prompts
            d["update.check_btn"] = "Check for Updates";
            d["update.checking_btn"] = "Checking...";
            d["update.downloading"] = "Downloading update...";
            d["update.downloading_short"] = "Downloading...";
            d["update.install_prompt"] = "Download and install the new version automatically?";
            d["update.up_to_date"] = "You are using the latest version.";
            d["update.available_title"] = "Update Available";
            d["update.summary_available_fmt"] = "New version available: v{0} (Current: v{1})";
            d["update.summary_err_fmt"] = "Update check failed: {0}";
            d["update.err_dialog_fmt"] = "Update check failed:\n{0}";
            d["update.browser_prompt_fmt"] = "A new version of VeloDPI is available!\n\nCurrent Version: v{0}\nLatest Version: v{1}\n\nOpen the download page in your browser?";
            d["update.download_failed"] = "Failed to download update.";
            d["update.launch_failed"] = "Failed to launch updater helper.";

            // System Tray & Balloon Notifications
            d["tray.show"] = "Show Window";
            d["tray.ping_init"] = "Live Ping: Measuring...";
            d["tray.ping_fmt"] = "Live Ping: {0} ({1})";
            d["tray.server_waiting"] = "Game Server: Waiting...";
            d["tray.server_prefix"] = "Game Server: ";
            d["tray.server_warn_prefix"] = "Game Server: ⚠ ";
            d["tray.start"] = "Start Engine";
            d["tray.stop"] = "Stop Engine";
            d["tray.restart"] = "🔄 Restart Engine";
            d["tray.wizard"] = "✨ Find Best Setup";
            d["tray.overlay"] = "In-Game Mini Ping Overlay (Ctrl+Shift+O)";
            d["tray.profile_menu"] = "Engine Profile";
            d["tray.dns_menu"] = "DNS Server";
            d["tray.custom_dns"] = "Custom DNS (IP:Port)...";
            d["tray.flush_dns"] = "Flush & Prewarm DNS";
            d["tray.check_update"] = "Check for Updates";
            d["tray.exit"] = "Exit Completely";
            d["tray.notify_active"] = "VeloDPI — Active";
            d["tray.notify_stopped"] = "VeloDPI — Stopped";
            d["tray.tip.started_hotkey"] = "DPI Engine Started (Ctrl+Shift+D)";
            d["tray.tip.stopped_hotkey"] = "DPI Engine Stopped (Ctrl+Shift+D)";
            d["tray.tip.minimized"] = "VeloDPI continues running in the system tray (Shortcut: Ctrl+Shift+D).";
            d["tray.tip.autoescalate_title"] = "VeloDPI — Auto-Escalation";
            d["tray.tip.autoescalate_fmt"] = "Connectivity failed; automatically escalated to: {0}";
            d["tray.tip.gamemode_title"] = "VeloDPI — Game Mode";
            d["tray.tip.gamemode_body"] = "Roblox/Discord detected; DPI engine started automatically.";
            d["tray.tip.start_err_title"] = "VeloDPI — Startup Error";
            d["tray.tip.high_ping_title"] = "VeloDPI — High Ping Warning";

            // In-Game Mini Overlay
            d["overlay.stopped"] = "VeloDPI • Stopped";
            d["overlay.ready"] = "Ready";

            // Dialogs & MessageBoxes
            d["dlg.error_title"] = "Error";
            d["dlg.info_title"] = "Information";
            d["dlg.engine_error_title"] = "VeloDPI — Error";
            d["dlg.dns.title"] = "Custom DNS (IPv4:Port)";
            d["dlg.dns.prompt"] = "Enter custom DNS IPv4 or IPv4:Port (e.g. 1.0.0.1 or 94.140.15.15:5353):";
            d["dlg.dns.cancel"] = "Cancel";
            d["dlg.dns.apply"] = "Apply";
            d["dlg.dns.invalid"] = "Invalid format! Example: 1.0.0.1 or 94.140.15.15:5353";

            d["dlg.defender.title"] = "Windows Security (Defender) Exclusion Guide";
            d["dlg.defender.body"] =
                "If Windows Security (Defender) or your antivirus blocks the WinDivert64.sys driver:\r\n" +
                "1. Open Start > Windows Security > Virus & threat protection.\r\n" +
                "2. Under 'Virus & threat protection settings', click 'Manage settings'.\r\n" +
                "3. Under 'Exclusions', click 'Add or remove exclusions' > 'Add an exclusion' > 'Folder'.\r\n" +
                "4. Select and confirm the VeloDPI application folder (containing WinDivert.dll and WinDivert64.sys).";
            d["dlg.defender.open_btn"] = "🛡️ Open Windows Security";
            d["dlg.defender.close_btn"] = "Close";
            d["dlg.defender.open_err_fmt"] = "Could not open Windows Security:\n{0}";

            d["dlg.tweaks.title"] = "Windows Network Latency Tweaks";
            d["dlg.tweaks.confirm_enable"] =
                "Windows TCP latency tweaks (NetworkThrottlingIndex = -1, TcpAckFrequency = 1, and TCPNoDelay = 1 on active NICs) will be backed up and applied.\n\n" +
                "Note: Accelerates TCP web/Roblox CDN/Discord API traffic without touching in-game UDP packets. You can revert anytime in one click.\n\n" +
                "Continue?";
            d["dlg.tweaks.confirm_restore"] =
                "Windows network settings will be restored to their original values from your saved backup.\n\n" +
                "Continue?";
            d["dlg.tweaks.done"] = "Operation completed.";
            d["dlg.tweaks.failed"] = "Operation failed.";

            d["dlg.report.title"] = "Export Diagnostics & Support Report";
            d["dlg.report.filter"] = "Text Report (*.txt)|*.txt|All Files (*.*)|*.*";
            d["dlg.report.saved"] = "Diagnostics and support report exported successfully.";
            d["dlg.report.err_fmt"] = "Failed to export report:\n{0}";

            d["dlg.profile.export_title"] = "Export Profile & Domain List";
            d["dlg.profile.import_title"] = "Import Profile File";
            d["dlg.profile.filter"] = "VeloDPI Profile (*.json)|*.json|All Files (*.*)|*.*";
            d["dlg.profile.exported"] = "Profile and domain list exported successfully.";
            d["dlg.profile.export_err_fmt"] = "Failed to export profile:\n{0}";
            d["dlg.profile.imported_with_domains"] = "Profile and domain list imported and saved successfully.";
            d["dlg.profile.imported"] = "Profile imported successfully.";
            d["dlg.profile.import_err_fmt"] = "Failed to import profile:\n{0}";

            d["dlg.domains.read_err_fmt"] = "Failed to read {0}:\n{1}";
            d["dlg.domains.save_err_fmt"] = "Failed to save list:\n{0}";
            d["dlg.domains.saved_whitelist_fmt"] = "Exclusion (Whitelist) list saved ({0} entries){1}.";
            d["dlg.domains.saved_whitelist_live_suffix"] = " and applied to the running engine";
            d["dlg.domains.saved_live_fmt"] = "Domain list saved ({0} entries) and applied immediately to the running engine.";
            d["dlg.domains.saved_fmt"] = "Domain list saved successfully ({0} entries).";

            d["dlg.engine.missing_list_fmt"] = "Domain list file not found: {0}";
            d["dlg.engine.unknown_err"] = "Unknown startup error.";
            d["dlg.engine.start_err_fmt"] = "Failed to start DPI engine:\n\n{0}";
            d["dlg.autostart.err_fmt"] = "Failed to update startup setting:\n\n{0}";
            d["dlg.autostart.task_err"] = "Could not update Task Scheduler.";

            // Control Tooltips (ApplyTooltips)
            d["tip.lang_toggle"] = "Switches the interface language between Turkish and English (TR / EN).";
            d["tip.compact_toggle"] = "Switches between Simple (Compact) View and full Advanced View.";
            d["tip.quick_wizard"] = "Tests from Tier 1 (lightest, 0% overhead) upward and applies the fastest working setup in one click.";
            d["tip.start_stop"] = "Starts or stops the DPI bypass engine. Global shortcut: Ctrl+Shift+D";
            d["tip.exit_tray"] = "Minimizes VeloDPI to the system tray while keeping the engine running (the X button exits completely).";
            d["tip.compact_advanced"] = "Returns to Advanced View to access all pages and detailed settings.";
            d["tip.compact_start_stop"] = "Starts or stops the DPI bypass engine (Ctrl+Shift+D).";
            d["tip.compact_wizard"] = "Opens Advanced View and automatically finds the lightest working setup.";
            d["tip.status_badge"] = "Shows whether the VeloDPI protection engine is currently active.";
            d["tip.cbo_profile"] = "Select a DPI bypass method. Not sure? Use the '✨ Find Best Setup' wizard.";
            d["tip.cbo_dns"] = "Select a DNS server. If your ISP hijacks UDP 53 DNS, use Port 5353 or Encrypted DoH.";
            d["tip.custom_dns"] = "Configure a custom DNS (IPv4 or IPv4:Port, e.g. 1.0.0.1 or 94.140.15.15:5353).";
            d["tip.uptime"] = "Continuous active uptime of the DPI engine.";
            d["tip.card_ping"] = "Live latency, packet loss, and TCP retransmissions to Roblox CDN (tr.rbxcdn.com).";
            d["tip.card_protect"] = "Number of safely fragmented HTTPS/TLS handshakes and whitelist protection status.";
            d["tip.card_server"] = "Last domain detected by the engine and active Roblox game server region.";
            d["tip.nav_overview"] = "Monitor live engine events, apply ISP quick presets, and flush DNS cache.";
            d["tip.nav_speedtest"] = "Benchmark DNS response times, ping, and jitter across providers.";
            d["tip.nav_settings"] = "Manage startup, network protection, whitelist, game mode, and domain lists.";
            d["tip.nav_diagnostics"] = "Progressive Best Setup Wizard, connection diagnostics, server history, and region ping tools.";
            d["tip.clear_log"] = "Clears previous log lines from the activity console.";
            d["tip.flush_dns"] = "Flushes Windows DNS cache and prewarms Roblox CDN/API domains.";
            d["tip.run_benchmark"] = "Measures Roblox CDN resolution speed, ping, and jitter across all DNS providers in parallel.";
            d["tip.autotune"] = "Automatically selects the fastest DNS server with the lowest ping + jitter.";
            d["tip.chk_autostart"] = "Starts silently in the background at Windows logon (including on battery) with your saved settings.";
            d["tip.chk_gamemode"] = "Automatically starts the DPI engine when Roblox or Discord launches.";
            d["tip.chk_gamemode_stop"] = "Automatically stops the engine 15 seconds after Roblox and Discord close.";
            d["tip.chk_overlay"] = "Displays a click-through live ping & server region bar in the top-right corner (Ctrl+Shift+O).";
            d["tip.chk_sound"] = "Plays a short system sound on global hotkeys or automatic tier escalation.";
            d["tip.chk_quic"] = "Forces browsers and apps to fall back from UDP 443 QUIC to fast TCP 443 HTTPS (Recommended).";
            d["tip.chk_whitelist"] = "Completely bypasses DPI manipulation on banking, government, and anti-cheat domains (Recommended).";
            d["tip.chk_autoheal"] = "Restores remembered network profile on Wi-Fi/Ethernet switches, flushes DNS/DoH, and auto-escalates if blocked.";
            d["tip.cbo_isp"] = "Select recommended profile, DNS/DoH, and QUIC settings tuned for your ISP.";
            d["tip.btn_apply_isp"] = "Applies the selected ISP quick preset.";
            d["tip.btn_tweaks"] = "Optimizes Windows TCP settings to reduce web and game asset download latency; revertible in one click.";
            d["tip.btn_defender"] = "Shows step-by-step instructions to add the folder to Windows Security exclusions if flagged.";
            d["tip.btn_export_profile"] = "Exports your current profile, DNS, protection options, and domain list to a .json file.";
            d["tip.btn_import_profile"] = "Imports a previously exported .json profile backup.";
            d["tip.btn_edit_blacklist"] = "Edits the domain list targeted by DPI bypass in Selected Sites (List Mode).";
            d["tip.btn_edit_whitelist"] = "Edits safe domains (banking, gov, anti-cheat) excluded from DPI manipulation.";
            d["tip.txt_quick_add"] = "Enter a full URL or domain (e.g. https://discord.com/app) and press Enter or '+ Add Site'.";
            d["tip.btn_quick_add"] = "Extracts the clean domain name and appends it to the editor if not already present.";
            d["tip.txt_search"] = "Searches the active list as you type and jumps to the first matching line.";
            d["tip.btn_save_list"] = "Saves the active editor list to disk and reloads the running engine immediately.";
            d["tip.btn_reload_list"] = "Reloads the saved domain list from disk into the editor.";
            d["tip.preset_both"] = "Loads Roblox + Discord domains into the editor (lightest recommended list).";
            d["tip.preset_roblox"] = "Loads only Roblox domains into the editor.";
            d["tip.preset_discord"] = "Loads only Discord domains into the editor.";
            d["tip.preset_tr_general"] = "Loads Roblox, Discord, and commonly blocked sites in Turkey into the editor.";
            d["tip.btn_diag"] = "Checks WinDivert driver files, conflicting software, live HTTPS/TLS, and DoH reachability.";
            d["tip.btn_region_ping"] = "Measures ping and jitter to Istanbul CDN, Frankfurt, Amsterdam, London, and Discord.";
            d["tip.btn_wizard"] = "Runs a 6-tier test starting from 0% speed impact to find the lightest working setup for your ISP.";
            d["tip.btn_history"] = "Lists the last 10 unique Roblox game servers joined during this session with region and ping.";
            d["tip.chk_stop_first"] = "When checked, stops at the first working lightest tier (fast setup); uncheck to benchmark all 6 tiers.";
            d["tip.btn_export_report"] = "Exports diagnostics, region ping, and sanitized logs (without local paths/usernames) to a .txt file.";
            d["tip.btn_check_update"] = "Checks GitHub for a newer VeloDPI release and offers 1-click auto-update.";

            // NetworkTools User-Visible Strings (Grids, Wizard Tiers, Diagnostics, Regions)
            d["nt.region.istanbul_cdn"] = "Istanbul Roblox CDN";
            d["nt.region.frankfurt"] = "Europe Central (Frankfurt)";
            d["nt.region.amsterdam"] = "Europe West (Amsterdam)";
            d["nt.region.london"] = "Europe North (London)";
            d["nt.region.discord"] = "Discord Gateway";

            d["nt.status.ok"] = "OK";
            d["nt.status.error"] = "Error";
            d["nt.status.timeout"] = "Timeout";
            d["nt.status.ping_timeout"] = "Ping Timeout";
            d["nt.status.dns_failed"] = "DNS Failed";
            d["nt.status.dns_unresolved"] = "DNS resolution failed";
            d["nt.status.dns_poisoned"] = "DNS Poisoned / Invalid IP";
            d["nt.status.tcp_timeout"] = "TCP Timeout";
            d["nt.status.conn_reset_dpi"] = "Connection reset (DPI/Blocked)";
            d["nt.status.isp_redirect"] = "ISP Redirect Block";
            d["nt.status.tls_cert_err"] = "TLS/SSL certificate error";

            d["nt.autotune.best_ping_fmt"] = "Best DNS: {0} ({1}) — Ping: {2} ms, Jitter: {3} ms, DNS: {4} ms";
            d["nt.autotune.best_dns_fmt"] = "Best DNS: {0} ({1}) — DNS: {2} ms (no ICMP ping reply)";
            d["nt.autotune.none"] = "No response from any DNS server. Please check your network connection.";

            d["nt.update.no_release"] = "No published release found yet (your version is up to date).";
            d["nt.update.rate_limit"] = "GitHub API rate limit reached. Please try again later.";
            d["nt.update.failed"] = "GitHub update check failed.";
            d["nt.update.tag_parse_err"] = "Could not parse GitHub release tag.";

            d["nt.tier1.name"] = "Tier 1: Selected Sites (List Mode)";
            d["nt.tier1.impact"] = "0% Speed Impact (Lightest)";
            d["nt.tier2.name"] = "Tier 2: Light & Fast (0% Loss)";
            d["nt.tier2.impact"] = "0% Speed Impact (Very Light)";
            d["nt.tier3.name"] = "Tier 3: Smart Balanced (Recommended)";
            d["nt.tier3.impact"] = "Zero-Stutter (Balanced)";
            d["nt.tier4.name"] = "Tier 4: Smart Balanced + Alt DNS (5353)";
            d["nt.tier4.impact"] = "Balanced (Port 5353)";
            d["nt.tier5.name"] = "Tier 5: Full Power (Strict ISP + 5353 DNS)";
            d["nt.tier5.impact"] = "Full Power (Strict ISP)";
            d["nt.tier6.name"] = "Tier 6: Max Shield (Full Power + Encrypted DoH)";
            d["nt.tier6.impact"] = "Max Shield (DoH)";
            d["nt.wizard.not_tested"] = "Not tested";
            d["nt.wizard.row_summary_fmt"] = "{0}/{1} targets ({2} ms) — {3}";
            d["nt.wizard.cancelled_count_fmt"] = "Scan stopped by user ({0}/{1} tiers tested).";
            d["nt.wizard.recommended_fmt"] = "Recommended: {0} | {1} | DNS: {2} ({3}/{4} targets, avg. {5} ms)";
            d["nt.wizard.partial_fmt"] = "Partial reachability ({0}/{1} targets) — Best result: {2} | DNS: {3}. Check antivirus/network firewall.";
            d["nt.wizard.none_fmt"] = "No working bypass tier found ({0}).";

            d["nt.roblox.london"] = "London (UK)";
            d["nt.roblox.warsaw"] = "Warsaw (PL)";
            d["nt.roblox.us"] = "North America (US)";
            d["nt.roblox.asia"] = "Asia (SG/JP)";
            d["nt.roblox.global"] = "Roblox Global Server";
            d["nt.roblox.game_server"] = "Roblox Game Server";
            d["nt.roblox.high_ping_advice_fmt"] = "Distant or high-ping server ({0} • {1} ms). Rejoining or enabling EU Region Lock can improve ping.";

            d["nt.diag.windivert.name"] = "WinDivert Driver & Filter";
            d["nt.diag.windivert.ok_details"] = "WinDivert.dll and WinDivert64.sys present; filter compiled cleanly.";
            d["nt.diag.windivert.ok_rec"] = "Driver components are ready.";
            d["nt.diag.windivert.fail_rec"] = "Ensure WinDivert.dll and WinDivert64.sys are in the app folder and not quarantined by antivirus.";

            d["nt.diag.conflicts.name"] = "Conflicting Software / Services";
            d["nt.diag.conflicts.ok_details"] = "No conflicting DPI tool (GoodbyeDPI/winws), WARP, or Kaspersky block detected.";
            d["nt.diag.conflicts.ok_rec"] = "No action needed.";
            d["nt.diag.conflicts.found_fmt"] = "Detected conflicts: {0}";
            d["nt.diag.conflicts.kaspersky_rec"] = "Add WinDivert64.sys to Kaspersky exclusions and stop any other DPI or WARP services.";
            d["nt.diag.conflicts.other_rec"] = "Stop conflicting DPI tools (GoodbyeDPI/winws) or Cloudflare WARP and restart the engine.";

            d["nt.diag.https.name"] = "Live HTTPS / TLS Reachability";
            d["nt.diag.https.ok_rec"] = "TLS connectivity to Roblox, CDN, and Discord targets is healthy.";
            d["nt.diag.https.fail_rec"] = "Blocked or timed out. Start the DPI engine and try Cloudflare DoH or Port 5353 (AdGuard/OpenDNS).";

            d["nt.diag.doh.name"] = "Encrypted DoH (1.1.1.1) Reachability";
            d["nt.diag.doh.ok_details_fmt"] = "1.1.1.1 DoH active ({0} ms) — tr.rbxcdn.com -> {1}";
            d["nt.diag.doh.ok_rec"] = "Encrypted DoH queries are working normally.";
            d["nt.diag.doh.unexpected_fmt"] = "DoH returned unexpected response (HTTP {0}, {1} ms).";
            d["nt.diag.doh.unexpected_rec"] = "DoH may be filtered on your network; try starting the DPI engine or using Port 5353 DNS.";
            d["nt.diag.doh.unreachable_fmt"] = "1.1.1.1 DoH unreachable ({0}).";
            d["nt.diag.doh.unreachable_rec"] = "Check your internet/firewall connection or use AdGuard/OpenDNS (Port 5353).";

            d["nt.tweaks.admin_denied"] = "Write access to HKLM registry was denied. Please run VeloDPI as Administrator.";

            return d;
        }
    }
}
