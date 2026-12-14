<div align="center">

<p align="right">
  <strong>🇹🇷 Türkçe</strong> &nbsp;|&nbsp; <a href="README.en.md">🇬🇧 English</a>
</p>

<a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest">
  <img src="docs/assets/banner.svg" alt="VeloDPI" width="100%">
</a>

<br><br>

<p>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest">
    <img src="https://img.shields.io/github/v/release/SandL0J/RobloxDPI-Turbo?style=for-the-badge&logo=github&label=S%C3%BCr%C3%BCm&color=10B981&labelColor=0D1520" alt="Son Sürüm">
  </a>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases">
    <img src="https://img.shields.io/github/downloads/SandL0J/RobloxDPI-Turbo/total?style=for-the-badge&logo=windows&label=%C4%B0ndirme&color=3B82F6&labelColor=0D1520" alt="Toplam İndirme">
  </a>
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/actions/workflows/release.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/SandL0J/RobloxDPI-Turbo/release.yml?style=for-the-badge&logo=githubactions&label=Derleme&labelColor=0D1520" alt="Derleme Durumu">
  </a>
  <img src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-0EA5E9?style=for-the-badge&logo=windows11&labelColor=0D1520" alt="Windows 10/11 x64">
  <img src="https://img.shields.io/badge/Dil-TR%20%2F%20EN-8B5CF6?style=for-the-badge&labelColor=0D1520" alt="TR / EN">
</p>

<p>
  <a href="#nedir">Ne İşe Yarar?</a>
  &nbsp;·&nbsp;
  <a href="#arayuz">Arayüz</a>
  &nbsp;·&nbsp;
  <a href="#neler-yapar">Neler Yapar?</a>
  &nbsp;·&nbsp;
  <a href="#son-surum">Son Sürüm (v1.5.6)</a>
  &nbsp;·&nbsp;
  <a href="#kurulum">Nasıl Kullanılır?</a>
  &nbsp;·&nbsp;
  <a href="CHANGELOG.md">Sürüm Geçmişi</a>
  &nbsp;·&nbsp;
  <a href="https://sandl0j.github.io/RobloxDPI-Turbo/">Web Sayfası</a>
</p>

</div>

---

<a id="nedir"></a>
## 💡 Bu Proje Nedir, Ne İşe Yarar?

**VeloDPI**, internet kısıtlamalarını ve DPI (Derin Paket İnceleme) filtrelerini **VPN açmadan**, **ping/hız kaybetmeden** ve karmaşık `.cmd` / `.bat` dosyalarıyla uğraşmadan aşmak için geliştirdiğim ücretsiz, açık kaynaklı bir Windows DPI aracıdır.

- **VPN değildir:** İnternet hızını düşürmez, IP adresini değiştirmez, indirme hızına etki etmez.
- **Sadece gereken trafiğe dokunur:** Bankalar, e-Devlet ve oyun koruma sistemleri (Valorant, EasyAC, BattlEye vb.) otomatik olarak dışarıda bırakılır.
- **Tek uygulama:** Harici `goodbyedpi.exe` veya betik kurulumu gerekmez; açıp tek tuşla çalıştırman yeterlidir.

<div align="center">
  <img src="docs/assets/how-it-works.svg" alt="VeloDPI Nasıl Çalışır? — Canlı Trafik Akışı" width="100%">
</div>

---

<a id="arayuz"></a>
## 🖥️ Uygulamadan Görüntüler (`v1.5.6`)

<div align="center">

<img src="docs/assets/hero.png" alt="VeloDPI v1.5.6 Genel Bakış" width="100%">

<br><br>

<table>
  <tr>
    <td width="58%" align="center" valign="middle">
      <img src="docs/assets/screen-settings.png" alt="Ayarlar ve Siteler" width="100%"><br>
      <sub><strong>Ayarlar &amp; Siteler</strong> — ISS profilleri, güvenli liste ve özel alan adları</sub>
    </td>
    <td width="42%" align="center" valign="middle">
      <img src="docs/assets/screen-compact.png" alt="Basit Mod" width="100%"><br>
      <sub><strong>Basit Mod</strong> — Tek tıkla aç/kapat için kompakt görünüm</sub>
    </td>
  </tr>
</table>

</div>

---

<a id="neler-yapar"></a>
## ⚙️ Neler Yapar?

<table>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-bolt.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Hattına Göre Otomatik Ayar Bulur</strong><br><br>
      6 farklı kademeyi en hafifinden başlayarak dener; çalışan ilk ayarda durur, gereksiz ağır modlarla bağlantını yormaz.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-shield.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Banka, e-Devlet &amp; Oyun Koruması</strong><br><br>
      <code>turkiye.gov.tr</code>, 11 Türk bankası, Valorant, EasyAC, BattlEye, Steam ve Epic trafiğine hiçbir zaman müdahale etmez.
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-mic.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Ses Kanalı (RTC) Takılmasını Çözer</strong><br><br>
      Sesli sohbet uygulamalarında yaşanan <code>RTC Connecting</code> sorununu oyun UDP paketlerini etkilemeden düzeltir.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-lock.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Yedekli Şifreli DNS (DoH)</strong><br><br>
      Cloudflare, AdGuard, Google ve OpenDNS arasında otomatik geçiş yaparak DNS engellerini aşar.
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-isp.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Hazır ISS Profilleri &amp; Bölge Filtresi</strong><br><br>
      Superonline, Türk Telekom, TurkNet ve Kablonet için tek tıkla hazır profiller ve düşük ping için Avrupa sunucu filtresi içerir.
    </td>
    <td width="50%" valign="top">
      <img src="docs/assets/ic-3d-gauge.png" width="34" height="34" align="absmiddle" alt="">&nbsp;&nbsp;<strong>Sessiz Oyun Modu &amp; Ağ Hafızası</strong><br><br>
      Tam ekran oyun sırasında arka planda test yapmaz, ağ ayarını hatırlar ve bağlantı koparsa otomatik toparlar.
    </td>
  </tr>
</table>

<details>
<summary><strong>🌐 Hazır ISS Profilleri (Detaylar)</strong></summary>

<br>

| İnternet Sağlayıcı | Kullanılan Yöntem | DNS Ayarı | QUIC Engelleme |
| :--- | :--- | :--- | :---: |
| **Superonline Fiber** | BadSeq (Katı filtre uyumlu) | Cloudflare DoH (`1.1.1.1`) | ✅ |
| **Türk Telekom** | Takılmasız Auto-TTL | Cloudflare DNS (`1.1.1.1`) | ✅ |
| **TurkNet** | Saf TLS Parçalama | Cloudflare DNS (`1.1.1.1`) | ✅ |
| **Kablonet (Türksat)** | Takılmasız Auto-TTL | OpenDNS `5353` portu | ✅ |

</details>

---

<a id="son-surum"></a>
## 🆕 Son Sürümde Neler Eklendi? (`v1.5.6`)

<!-- RELEASE-HIGHLIGHTS:START -->
> [!TIP]
> Tüm eski ve yeni değişiklikler için [CHANGELOG.md](CHANGELOG.md) sayfasına bakabilirsin.

- 🎯 **3'lü Bağımsız Kontrol Çubuğu (`Profil` + `Kapsam / Liste` + `DNS`):** Ana ekrandan bypass gücünü, hangi sitelere uygulanacağını (`Tüm Trafik`, `Sadece Roblox`, `Sadece Discord`, `Roblox + Discord`, Ülke Paketleri, `Özel Liste`) ve DNS/DoH sunucusunu birbirinden bağımsız seçebilirsin.
- 🎛️ **Özel Profil (18 Ayrı Bypass Tekniği):** `Ayarlar & Siteler` altındaki **Özel Profil (Bypass Teknikleri)** sekmesinden TLS 2'li/3'lü parçalama, Ters Sıralı Gönderim, Mid-SNI, Rastgele SNI, Auto-TTL, Sabit TTL=5, BadSeq, Bozuk Checksum, Dinamik Sahte TLS, 2x Fake Burst, HTTP Host Tamper, Pasif DPI Engelleme, QUIC, Discord 2x UDP Desync ve IPv6 DNS korumasını tek tek işaretleyip kendi profilini oluşturabilirsin.
- 🌍 **Dinamik Ülke Paketleri (`lists/countries/*.txt`):** Türkiye'deki 158 servis / 229 benzersiz engelli alan adını içeren `tr_blocked.txt` ve 28 İSS-opsiyonel alan adlık `tr_isp_optional.txt` paketi eklendi. İleride eklenecek yeni ülke `.txt` dosyaları kod değiştirmeden otomatik tanınır.
- 🔄 **Önceki v1.5.5 Yenilikleri:** Tek tıkla uygulama içi güncelleme, hazır ISS ayarları, Avrupa bölge kilidi ve tam TR/EN dil desteği.
<!-- RELEASE-HIGHLIGHTS:END -->

---

<a id="kurulum"></a>
## 🚀 Nasıl Kullanılır? (3 Basit Adım)

1. Sağdaki **[Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest)** bölümünden `RobloxDPI-Turbo-v1.5.6-win64.zip` arşivini indirip boş bir klasöre çıkar.
2. **`RobloxDPITurbo.exe`** dosyasına çift tıkla ve yönetici iznini onayla.
3. Üstteki **`En Hafif Ayar`** tuşuna bas — uygulama kendi kendine hattında çalışan en hafif ayarı bulur, kaydeder ve başlatır.

> [!NOTE]
> Sağ üstteki **`X`** tuşu motoru kapatıp uygulamadan tamamen çıkar. Arka planda sessizce çalışmaya devam etmesini istersen **`Arka Plan`** *(Basit görünümde **`Tepsi`**)* tuşunu kullanabilirsin.

**Klavye Kısayolları:**
- <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>D</kbd> — Motoru her yerden anında aç / kapat
- <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>O</kbd> — Oyun içi şeffaf mini ping çubuğunu göster / gizle

---

## 🛠️ Merak Edenler İçin (Derleme & SSS)

<details>
<summary><strong>📦 Kaynak Koddan Kendin Derle &amp; SHA-256</strong></summary>

<br>

Ekstra program kurmadan Windows'un kendi `.NET Framework 4.x x64` derleyicisi (`csc.exe`) ile derleyebilirsin:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /target:winexe /platform:x64 /optimize+ /unsafe /utf8output ^
  /win32manifest:src\app.manifest /win32icon:src\app.ico ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.ServiceProcess.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /out:RobloxDPITurbo.exe ^
  src\Program.cs src\AppIcon.cs src\AutoUpdater.cs src\CountryPacks.cs src\IspPresets.cs src\Localization.cs src\RegionBlocker.cs src\NativeWinDivert.cs src\DpiEngine.cs src\NetworkTools.cs src\MainForm.cs
```

> **Not:** Bu depo tamamen saf kaynak kod içerir (`.exe` / `.dll` / `.sys` barındırmaz). Kendi derlediğin `RobloxDPITurbo.exe`'yi çalıştırmak için resmi açık kaynak [WinDivert 2.2.2](https://github.com/basil00/WinDivert/releases/tag/v2.2.2) arşivinden `x64\WinDivert.dll` ve `x64\WinDivert64.sys` dosyalarını yanına koyman yeterlidir. Hazır çalıştırılabilir paket için **[Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest)** sayfasını kullanabilirsin.

<!-- RELEASE-SHA:START -->
- **Sürüm:** `v1.5.6`
- **Dosya:** `RobloxDPITurbo.exe` (`782.848` bayt)
- **SHA-256:** `909628F8FDD4A4E44D6F233BEF59D1B52F52FA0243DCEB31EE6D96D173A57270`
<!-- RELEASE-SHA:END -->

</details>

<details>
<summary><strong>❓ Sık Sorulan Sorular</strong></summary>

<br>

- **Antivirüs neden WinDivert uyarısı verebiliyor?**
  `WinDivert.dll` ve `WinDivert64.sys` açık kaynaklı ağ sürücüleridir. Yanlış uyarı alırsan **3. Ayarlar ve Siteler** sekmesindeki **Antivirüs İstisna Rehberi** ile klasörü güvenilenlere ekleyebilirsin.
- **Başka bir DPI aracı veya Cloudflare WARP ile aynı anda çalışır mı?**
  Hayır, iki araç aynı anda çakışır. VeloDPI açılışta eski `GoodbyeDPI` kalıntılarını otomatik temizler.
- **Klasörü taşırsam ayarlarım gider mi?**
  Hayır, tüm ayarlar klasördeki `settings.json` dosyasında durur.

</details>

---

<div align="center">
  <p>Bu proje tamamen hobi amaçlı ve açık kaynak olarak geliştirilmektedir. İşine yaradıysa ⭐ bırakabilir veya sorun/öneri için <a href="https://github.com/SandL0J/RobloxDPI-Turbo/issues">Issue</a> açabilirsin.</p>
  <sub>Üçüncü parti açık kaynak bileşen lisansları <a href="licenses"><code>licenses/</code></a> klasöründe yer alır (WinDivert · GoodbyeDPI · getline · uthash).</sub>
</div>
