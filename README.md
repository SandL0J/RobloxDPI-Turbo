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
  <a href="https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest"><strong>⬇️ Son Sürümü İndir (Releases)</strong></a>
  &nbsp;·&nbsp;
  <a href="#nedir">Ne İşe Yarar?</a>
  &nbsp;·&nbsp;
  <a href="#kurulum">Kurulum</a>
  &nbsp;·&nbsp;
  <a href="#derleme">Kaynak Koddan Derle</a>
</p>

</div>

---

<a id="nedir"></a>
## 💡 VeloDPI Nedir, Ne İşe Yarar?

**VeloDPI**, internet kısıtlamalarını ve DPI (Derin Paket İnceleme) filtrelerini **VPN kullanmadan**, **hız/ping kaybı yaşamadan** ve karmaşık `.cmd` / `.bat` betikleriyle uğraşmadan aşmak için geliştirilmiş ücretsiz, açık kaynaklı bir Windows aracıdır.

- **VPN değildir:** İnternet hızını düşürmez, IP adresini değiştirmez, indirme/oyun pingine ek yük bindirmez.
- **Profil + Kapsam + DNS özgürlüğü:** Bypass gücünü (*Hafif & Hızlı, Akıllı Dengeli, Klasik, Tam Güç veya 18 teknikli Özel Profil*), hangi sitelere uygulanacağını (*Sadece Roblox, Sadece Discord, Roblox + Discord, Ülke Paketleri, Özel Liste veya Tüm Trafik*) ve DNS/DoH ayarını birbirinden bağımsız seçebilirsin.
- **Banka, e-Devlet & Anti-Cheat muafiyeti:** `lists/exclude_whitelist.txt` sayesinde bankalar, `turkiye.gov.tr` ve oyun koruma sistemleri (Valorant, EasyAC, BattlEye, Steam vb.) dokunulmadan geçirilir.
- **Tek tıkla en hafif ayar & otomatik güncelleme:** Hattında çalışan en hafif ayarı kendi bulur, hazır ISS profilleri sunar, Avrupa sunucusu bölge kilidi içerir ve yeni sürümleri uygulama içinden tek tıkla günceller.
- **Genişletilebilir ülke paketleri:** `lists/countries/` klasörüne eklenen yeni ülke listeleri kod değiştirmeden arayüzde otomatik görünür.

<div align="center">
  <img src="docs/assets/how-it-works.svg" alt="VeloDPI Nasıl Çalışır?" width="100%">
</div>

---

<a id="kurulum"></a>
## 🚀 Nasıl Kullanılır?

1. **[Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest)** sayfasından en güncel `win64.zip` arşivini indirip boş bir klasöre çıkar.
2. **`RobloxDPITurbo.exe`** dosyasına çift tıkla ve yönetici (UAC) iznini onayla.
3. Profil, Kapsam ve DNS seçimini yapıp **`MOTORU BAŞLAT`** tuşuna bas *(veya **`En Hafif Ayarı Bul`** ile otomatik buldur)*.

**Kısayollar:** `Ctrl + Shift + D` motoru her yerden açıp kapatır · `Ctrl + Shift + O` oyun içi mini ping çubuğunu açıp kapatır.

---

<a id="derleme"></a>
## 🛠️ Kaynak Koddan Derleme

Bu depo tamamen saf açık kaynak kod içerir (`.exe`, `.dll`, `.sys` barındırmaz). Windows 10/11 ile yerleşik gelen `.NET Framework 4.x x64` derleyicisiyle ekstra araç kurmadan derleyebilirsin:

```cmd
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe ^
  /target:winexe /platform:x64 /optimize+ /unsafe /utf8output ^
  /win32manifest:src\app.manifest /win32icon:src\app.ico ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.ServiceProcess.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /out:RobloxDPITurbo.exe ^
  src\Program.cs src\AppIcon.cs src\AutoUpdater.cs src\CountryPacks.cs src\IspPresets.cs src\Localization.cs src\RegionBlocker.cs src\NativeWinDivert.cs src\DpiEngine.cs src\NetworkTools.cs src\MainForm.cs
```

Kendi derlediğin `RobloxDPITurbo.exe`'yi çalıştırmak için resmi açık kaynak [WinDivert 2.2.2](https://github.com/basil00/WinDivert/releases/tag/v2.2.2) arşivinden `x64\WinDivert.dll` ve `x64\WinDivert64.sys` dosyalarını yanına koyman yeterlidir. Her sürümün SHA-256 doğrulama özetleri [Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases/latest) sayfasındaki `SHA256SUMS.txt` dosyasında yer alır.

---

<div align="center">
  <sub><a href="LICENSE">GPL-3.0</a> lisansı ile açık kaynak olarak geliştirilmektedir. Üçüncü parti bileşen lisansları <a href="licenses"><code>licenses/</code></a> klasöründedir (WinDivert · GoodbyeDPI · getline · uthash).</sub>
</div>
