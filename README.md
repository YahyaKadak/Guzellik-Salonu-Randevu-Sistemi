# Güzellik Salonu Randevu Uygulaması

C# Windows Forms ve MySQL ile geliştirilen masaüstü randevu yönetim uygulaması.

## Uygulama ne işe yarar?

Salon müşterilerini ve hizmetleri kaydeder. Randevuları, çakışan saatleri ve tamamlanan randevuların günlük cirosunu takip eder.

## Nasıl kullanılır?

1. Müşteriler ekranında ad soyad ve telefon bilgilerini girip Ekle düğmesine basın.
2. Hizmetler ekranında hizmet adı, ücret ve süreyi girip kaydedin.
3. Randevular ekranında müşteri ve hizmeti seçin. Tarih alanından günü, yanındaki açılır listelerden saat ve dakikayı seçip Ekle düğmesine basın.
4. Güncellemek veya silmek için listeden kaydı seçin. Silme işleminde onay istenir.
5. Randevular ekranında bir satır seçince Güncelle etkinleşir. Yeni kayıt ile ekleme moduna dönülebilir. Randevu durumunu Tamamlandı yapınca günlük ciro güncellenir. Arama ve filtrelerle listeyi daraltabilirsiniz.

## Özellikler

- Müşteri, hizmet ve randevu ekleme, güncelleme ve silme
- Randevu çakışması kontrolü
- Müşteri adı veya telefonla arama
- Tarih ve durum filtreleri
- Günlük randevu ve ciro özeti

## Mimari

Proje MVC/NLayer yaklaşımına uygun olarak klasörlere ayrıldı.

- `Form1.cs` ve `Form1.Designer.cs` — sol menü ve içerik alanı
- `Proje/Forms` — müşteri, hizmet ve randevu ekranlarının ayrı UserControl ve tasarım dosyaları
- `Proje/Models` — her model için ayrı sınıf
- `Proje/Validators` — müşteri, hizmet ve randevu doğrulamaları
- `Proje/Services` — iş kuralları
- `Proje/Repositories` — MySQL kayıt işlemleri
- `Proje/Data` — veritabanı bağlantısı

İşlem akışı form, validator, service, repository ve model şeklindedir.
## Kurulum

1. Visual Studio'da .NET masaüstü geliştirme bileşenini ve .NET Framework 4.7.2 hedefleme paketini yükleyin.
2. MySQL Server'ı kurup başlatın.
3. MySQL istemcisinde `schema.sql` dosyasını çalıştırın. Dosya `GuzellikSalonuDB` veritabanını ve üç tabloyu oluşturur.
4. `Proje/Data/DbBaglanti.cs` içindeki bağlantı bağlantı ayarlarını yerel MySQL ortamınıza göre düzenleyin.
5. `Proje.sln` dosyasını Visual Studio ile açın ve NuGet paketlerini geri yükleyin.
6. Çözümü derleyip uygulamayı başlatın.

## Veritabanı

`Musteriler`, `Hizmetler` ve `Randevular` tabloları kullanılır. Randevular müşteri ve hizmet kayıtlarına bağlanır. Şema betiği mevcut tabloları değiştirmez. Ayrıca üç örnek müşteri ve üç örnek hizmet ekler. Uygulama açılışında müşteri veya hizmet tablosu boşsa ilgili örnek kayıtlar otomatik eklenir. Dolu tablolara otomatik kayıt eklenmez. Mevcut veritabanına eksik örnekleri eklemek için `schema.sql` dosyasını yeniden çalıştırabilirsiniz. Aynı adlı kayıtlar tekrar eklenmez. Örnek telefonlar kurgusaldır.

## Kullanım

Sol menüden müşteri, hizmet veya randevu ekranına geçin. Kayıtları ilgili formdan ekleyin, listeden seçerek güncelleyin veya silin. Randevu ekranındaki arama ve filtrelerle listeyi daraltabilirsiniz.

## Doğrulama testleri

`tests/ValidatorSmoke.cs` müşteri, hizmet ve randevu doğrulayıcıları için altı örnek içerir. MySQL bağlantısı gerektirmez.

Debug derlemesinden sonra Visual Studio Geliştirici PowerShell'de, çözüm klasöründen çalıştırın.

```powershell
csc /nologo /reference:.\Proje\bin\Debug\Proje.exe "/out:$env:TEMP\ValidatorSmoke.exe" .\tests\ValidatorSmoke.cs
& "$env:TEMP\ValidatorSmoke.exe" ".\Proje\bin\Debug\Proje.exe"
```