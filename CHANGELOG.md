# Değişiklik Günlüğü (Changelog)

**VeloDPI** projesindeki tüm önemli sürüm değişiklikleri bu dosyada kayıt altına alınır.
Yeni sürümler [GitHub Releases](https://github.com/SandL0J/RobloxDPI-Turbo/releases) üzerinden yayımlanır ve uygulama içi **Tek Tık Güncelleyici** ile doğrudan indirilebilir.

---

## [v1.5.5] — 2026-12-14

### ✨ Yeni Özellikler
- **Tek Tık Güncelleyici:** Uygulama içinden GitHub Releases sürüm kontrolü, indirme ve SHA-256 bütünlük doğrulaması ile otomatik güncelleme desteği eklendi.
- **ISS Hızlı Ayar Profilleri:** Türkiye'deki popüler internet servis sağlayıcıları (**Superonline Fiber**, **Türk Telekom**, **TurkNet**, **Kablonet**) için önceden optimize edilmiş tek tık DPI + DNS + QUIC profilleri eklendi.
- **Avrupa Dışı Roblox Bölge Engelleyici:** Roblox `AS22697` (`128.116.0.0/16`) UDMUX oyun sunucularında Avrupa dışındaki yüksek pingli bölgeleri engelleyip yalnızca **Frankfurt, Amsterdam, Londra, Varşova ve Paris** sunucularına bağlanma seçeneği eklendi.
- **TR / EN Dil Desteği:** Tüm arayüz, sihirbaz ve bildirim metinleri için anında Türkçe / İngilizce dil geçişi eklendi.

### 🔧 İyileştirmeler
- `settings.json` taşınabilir yapılandırmasına bölge engelleyici (`BlockNonEuRobloxServers`) ve dil (`Language`) tercihleri eklendi.
- GitHub Actions `Build & Release` hattı üzerinden otomatik paketleme (`win64.zip`) ve `SHA256SUMS.txt` üretimi sağlandı.

---

## [v1.5.0] — Önceki Temel Sürüm

### ✨ Öne Çıkanlar
- **6 Kademeli En Hafif-Önce Sihirbazı:** Önce `%0 hız etkili` kademeleri deneyip çalışan ilk ayarda duran otomatik ağ profili bulucu.
- **Banka, e-Devlet & Anti-Cheat Koruması:** `turkiye.gov.tr`, 11 Türk bankası, Valorant (Vanguard), EasyAC, BattlEye, Steam ve Epic trafiğini otomatik muaf tutma.
- **Discord Ses (RTC) 2x UDP Desync:** Oyun UDP trafiğine dokunmadan `RTC Connecting` takılmalarını çözme.
- **5'li Yedekli Şifreli DoH Proxy:** Cloudflare, AdGuard, Google ve OpenDNS arasında sıcak önbellekli kesintisiz geçiş.
- **Dinamik Sahte TLS & Mid-SNI:** Her bağlantıda farklı meşru alan adı ve kaydırılmış SNI bölmesi.
- **Sessiz Oyun Modu & Ağ Hafızası:** Roblox ön plandayken arka plan taramalarını durdurma, ağa özel profil kaydetme, Basit/Gelişmiş görünüm ve oyun içi şeffaf mini ping çubuğu (`Ctrl+Shift+O`).

---

<!-- Yeni sürüm eklerken aşağıdaki şablonu en üste kopyalayın:
## [vX.Y.Z] — YYYY-AA-GG

### ✨ Yeni Özellikler
- ...

### 🔧 İyileştirmeler
- ...

### 🐛 Hata Düzeltmeleri
- ...
-->
