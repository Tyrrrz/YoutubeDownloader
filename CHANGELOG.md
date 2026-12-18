# Sürüm notları

## 1.18.0

- Ana proje (Tyrrrz/YoutubeDownloader) ile birleştirildi: .NET 11, Avalonia 12, yeni oturum açma tarayıcısı, YoutubeExplode 6.6.4, kanal çözümleme ve kalite düzeltmeleri. Kuyruk, profiller, Türkçe/İngilizce arayüz ve özel güncelleme yapısı korundu.
- macOS: Apple Silicon (osx-arm64) ve Intel (osx-x64) için `.app` paketi, oturum açma, Anahtar Zinciri ile korunan oturum bilgisi ve dosyayı Finder'da gösterme.
- Linux'ta da oturum açma ve şifreli oturum saklama.
- Ayarlarda özel FFmpeg yolu; FFmpeg yoksa (Bare paketler) kullanıcı klasörüne otomatik indirme seçeneği.
- Çoklu indirme penceresinde "Tümünü seç / Seçimi kaldır" menüsü.
- Açık temada üst şerit düğmelerinin okunabilirliği düzeltildi; arka arkaya açılan pencerelerin görünmemesi sorunu giderildi.
- Avalonia paket sürümleri arasındaki, uygulamanın açılışta çökmesine yol açan uyumsuzluk giderildi.

## 1.17.0

- Mevcut dosyayı koruyan geçici çıktı ve güvenli değiştirme.
- Yeni akış bilgisiyle başlatılan indirmeler ve geçici ağ hatalarında sınırlı yeniden deneme.
- Yerel kalıcı kuyruk, yarım kalan işleri yeniden başlatma ve kuyruk sıralama.
- Türkçe/İngilizce arayüz, düzenlenebilir profiller ve hızlı indirme.
- Kullanıcı dizininde ayarlar ve Windows kullanıcı hesabıyla korunan oturum bilgileri.
- Aktarım, altyazı, dönüştürme ve etiketleme aşamaları; aktarım hızı ve kalan süre.
- Yalnızca özel depodan, kurulum öncesi onayla güncelleme.
- Linux'ta dosya adı temizleme ve macOS'ta paketleme/FFmpeg izin uyumluluğu.
- Testler ve paket kontrolleri geçen sürümlerin, SHA-256 özetleriyle GitHub'da yayınlanması.

## 1.15.4

- YoutubeExplode 6.6.2 ile indirme uyumluluğu düzeltildi.
- Güncelleme ve sürüm bağlantıları MrHakan/YoutubeDownloader deposuna taşındı.
- FFmpeg derleme komutları boşluk içeren yollar için düzeltildi.
