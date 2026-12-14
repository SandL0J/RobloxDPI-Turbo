<div align="center">

<br>

<img src="docs/logo.svg" alt="VeloDPI" width="84" height="84">

# VeloDPI

**Roblox ve Discord için betiksiz, `%0 hız etkili` akıllı Windows DPI aracı.**

<br>

<a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest/download/RobloxDPI-Turbo-v1.5.5-win64.zip">
  <img src="docs/assets/download.svg" alt="VeloDPI v1.5.5 İndir" height="54">
</a>

<p>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/tag/v1.5.5">Sürüm Notları (v1.5.5)</a>
  &nbsp;·&nbsp;
  <a href="#kurulum">Kurulum</a>
  &nbsp;·&nbsp;
  <a href="#one-cikanlar">Öne Çıkanlar</a>
  &nbsp;·&nbsp;
  <a href="#arayuz">Arayüz</a>
  &nbsp;·&nbsp;
  <a href="https://sandl0j.github.io/RobloxDPI-Turbo/">Web Sayfası</a>
</p>

<img src="docs/assets/hero.png" alt="VeloDPI v1.5.5 Arayüzü" width="920">

</div>

---

## Kurulum

Harici `goodbyedpi.exe`, `.cmd` veya `.ps1` dosyalarıyla uğraşmanıza gerek yoktur; her şey tek uygulamada çalışır.

1. **[RobloxDPI-Turbo-v1.5.5-win64.zip](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest/download/RobloxDPI-Turbo-v1.5.5-win64.zip)** arşivini indirip yeni bir klasöre çıkarın.
2. **`RobloxDPITurbo.exe`** dosyasına çift tıklayın ve açılan yönetici iznini onaylayın.
3. Üst çubuktaki **`En Hafif Ayar`** düğmesine basın — sihirbaz hattınızda çalışan en hafif ayarı bulup kaydeder ve motoru başlatır.

> [!NOTE]
> Pencerenin sağ üstündeki **`X`** düğmesi motoru durdurur ve uygulamadan tamamen çıkar. Motor arka planda çalışmaya devam etsin isterseniz **`Arka Plan`** *(Basit görünümde **`Tepsi`**)* düğmesini kullanın.

---

## Öne Çıkanlar

<table>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-bolt.svg" width="28" height="28" align="absmiddle" alt="">&nbsp;&nbsp;<strong>6 Kademeli En Hafif-Önce Sihirbaz</strong><br><br>
      Her hattı en ağır moda zorlamak yerine önce <code>%0 hız etkili</code> kademeleri dener; çalışan ilk ayarda otomatik durur.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-shield.svg" width="28" height="28" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Banka, e-Devlet &amp; Anti-Cheat Koruması</strong><br><br>
      <code>turkiye.gov.tr</code>, 11 Türk bankası, Valorant, EasyAC, BattlEye, Steam ve Epic trafiğine hiçbir modda dokunulmaz.
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-mic.svg" width="28" height="28" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Discord Ses (RTC) 2x UDP Desync</strong><br><br>
      Ses kanallarına girerken yaşanan <code>RTC Connecting</code> takılmalarını oyun UDP paketlerini etkilemeden çözer.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-lock.svg" width="28" height="28" align="absmiddle" alt="">&nbsp;&nbsp;<strong>5'li Yedekli Şifreli DoH Proxy</strong><br><br>
      Sıcak DNS önbelleği ile Cloudflare, AdGuard, Google ve OpenDNS arasında kesintisiz şifreli geçiş yapar.
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-layers.svg" width="28" height="28" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Dinamik Sahte TLS &amp; Mid-SNI</strong><br><br>
      Sabit tek imza yerine her bağlantıda farklı meşru alan adı ve kaydırılmış SNI bölmesiyle katı ISS filtrelerini aşar.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-gauge.svg" width="28" height="28" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Sessiz Oyun Modu &amp; Ağ Hafızası</strong><br><br>
      Roblox ön plandayken arka plan taramalarını durdurur, ağınıza özel profili hatırlar ve kopmada otomatik üst kademeye geçer.
    </td>
  </tr>
</table>

> **v1.5.5 Yenilikleri:** Tek Tık Güncelleyici (uygulama içi otomatik güncelleme), ISS Hızlı Ayar (Superonline, Türk Telekom, TurkNet, Kablonet), Avrupa Dışı Roblox Bölge Engelleyici ve TR/EN Dil Desteği.

---

## Arayüz

<div align="center">

<p>
  <img src="docs/assets/screen-activity.png" alt="Canlı Aktivite Sekmesi" width="49%">
  <img src="docs/assets/screen-wizard.png" alt="Otomatik Kurulum ve Test Sekmesi" width="49%">
</p>

<img src="docs/assets/screen-compact.png" alt="Basit Görünüm" width="420">

<p>
  <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>D</kbd> Motoru Anında Aç / Kapat
  &nbsp;&nbsp;·&nbsp;&nbsp;
  <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>O</kbd> Oyun İçi Şeffaf Mini Çubuk
</p>

</div>

---

<details>
<summary><strong>Kaynak Koddan Derleme &amp; SHA-256 Doğrulama</strong></summary>

<br>

Windows 10/11 ile yerleşik gelen `.NET Framework 4.x x64` (`csc.exe`) ile harici araç kurmadan derlenebilir:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /target:winexe /platform:x64 /optimize+ /unsafe /utf8output ^
  /win32manifest:src\app.manifest /win32icon:src\app.ico ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.ServiceProcess.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /out:RobloxDPITurbo.exe ^
  src\Program.cs src\AppIcon.cs src\AutoUpdater.cs src\IspPresets.cs src\Localization.cs src\RegionBlocker.cs src\NativeWinDivert.cs src\DpiEngine.cs src\NetworkTools.cs src\MainForm.cs
```

- **Dosya:** `RobloxDPITurbo.exe` (`425.984` bayt)
- **SHA-256:** `027F045842C830F08A6F1D715569AD68BC4ADF0C1A973FD71D854A1514F2EB93`

</details>

<details>
<summary><strong>Sık Sorulan Sorular</strong></summary>

<br>

- **Antivirüs neden WinDivert uyarısı verebiliyor?**
  `WinDivert.dll` ve `WinDivert64.sys` açık kaynaklı ağ paket sürücüleridir. Yanlış alarm durumunda **3. Ayarlar ve Siteler** sekmesindeki **Antivirüs İstisna Rehberi** üzerinden klasörü dışlamalara ekleyebilirsiniz.
- **Başka bir DPI aracı veya Cloudflare WARP ile birlikte çalışır mı?**
  Hayır. Aynı anda iki WinDivert aracı veya WARP çakışmaya yol açar. VeloDPI açılışta eski `GoodbyeDPI` süreç/servislerini temizler; **4. Otomatik Kurulum ve Test** sekmesindeki **Bağlantı Kontrolü** olası çakışmaları bildirir.
- **Klasörü taşırsam ayarlarım silinir mi?**
  Hayır. Ayarlar klasör içindeki taşınabilir `settings.json` dosyasında saklanır; yalnızca otomatik başlatma açıksa kapatıp yeni konumda tekrar açmanız yeterlidir.

</details>

---

<div align="center">
  <sub>Üçüncü parti açık kaynak bileşen lisansları <a href="licenses"><code>licenses/</code></a> klasöründe yer alır (WinDivert · GoodbyeDPI · getline · uthash).</sub>
</div>
