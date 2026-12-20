// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
    // müşteri servis sınıfını tanımlar.
    public class MusteriService
    {
        private MusteriRepository repo = new MusteriRepository(); // Müşteri repo nesnesi
        private MusteriValidator validator = new MusteriValidator(); // Müşteri kontrol nesnesi

        // Kayıtları listeler.
        public List<Musteri> Listele()
        {
            return repo.TumunuGetir(); // Tüm müşterileri getirir
        }

        // Yeni kaydı ekler.
        public bool Ekle(Musteri m, out string mesaj)
        {
            mesaj = validator.KontrolEt(m); // Önce veriyi kontrol eder
            if (mesaj != "") return false; // Hata varsa eklemez

            bool ok = repo.Ekle(m); // Kaydı ekler
            mesaj = ok ? "Müşteri eklendi." : "Müşteri eklenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        // Seçili kaydı günceller.
        public bool Guncelle(Musteri m, out string mesaj)
        {
            mesaj = validator.KontrolEt(m); // Güncellemeden önce kontrol eder
            if (mesaj != "") return false; // Hata varsa güncellemez

            bool ok = repo.Guncelle(m); // Kaydı günceller
            mesaj = ok ? "Müşteri güncellendi." : "Müşteri güncellenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        // Seçili kaydı siler.
        public bool Sil(int id, out string mesaj)
        {
            if (id <= 0) // Geçersiz ID kontrolü
            {
                mesaj = "Geçerli bir müşteri seçilmedi."; // Hata mesajı
                return false; // Silmez
            }

            bool ok = repo.Sil(id); // Kaydı siler
            mesaj = ok ? "Müşteri silindi." : "Müşteri silinemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }
    }

    // hizmet servis sınıfını tanımlar.
    public class HizmetService
    {
        private HizmetRepository repo = new HizmetRepository(); // Hizmet repo nesnesi
        private HizmetValidator validator = new HizmetValidator(); // Hizmet kontrol nesnesi

        // Kayıtları listeler.
        public List<Hizmet> Listele()
        {
            return repo.TumunuGetir(); // Tüm hizmetleri getirir
        }

        // Yeni kaydı ekler.
        public bool Ekle(Hizmet h, out string mesaj)
        {
            mesaj = validator.KontrolEt(h); // Hizmet verisini kontrol eder
            if (mesaj != "") return false; // Hata varsa durur

            bool ok = repo.Ekle(h); // Hizmeti ekler
            mesaj = ok ? "Hizmet eklendi." : "Hizmet eklenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        // Seçili kaydı günceller.
        public bool Guncelle(Hizmet h, out string mesaj)
        {
            mesaj = validator.KontrolEt(h); // Güncelleme öncesi kontrol
            if (mesaj != "") return false; // Hata varsa durur

            bool ok = repo.Guncelle(h); // Hizmeti günceller
            mesaj = ok ? "Hizmet güncellendi." : "Hizmet güncellenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        // Seçili kaydı siler.
        public bool Sil(int id, out string mesaj)
        {
            if (id <= 0) // ID kontrolü
            {
                mesaj = "Geçerli bir hizmet seçilmedi."; // Hata mesajı
                return false; // Silmez
            }

            bool ok = repo.Sil(id); // Hizmeti siler
            mesaj = ok ? "Hizmet silindi." : "Hizmet silinemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }
    }

    // randevu servis sınıfını tanımlar.
    public class RandevuService
    {
        // veri erişimi alanını tanımlar.
        private readonly RandevuRepository repo = new RandevuRepository();
        // hizmet veri erişimi alanını tanımlar.
        private readonly HizmetRepository hizmetRepo = new HizmetRepository();
        // validator alanını tanımlar.
        private readonly RandevuValidator validator = new RandevuValidator();

        // Kayıtları listeler.
        public List<Randevu> Listele(string arama = null, string durum = null, DateTime? tarih = null)
            // İlgili işlemin devamını belirtir.
            => repo.FiltreliGetir(arama, durum, tarih);

        // Veriyi kurallara göre kontrol eder.
        private string KontrolEt(Randevu r, bool guncelleme)
        {
            // tarih degismedi değerini hazırlar.
            bool tarihDegismedi = false;
            // Gerekli değerin boş olup olmadığını kontrol eder.
            if (guncelleme && r != null)
            {
                // eski değerini hazırlar.
                var eski = repo.TumunuGetir().Find(x => x.RandevuId == r.RandevuId);
                // Gerekli değerin boş olup olmadığını kontrol eder.
                if (eski == null) return "Randevu bulunamadı.";
                // tarih degismedi değerini ayarlar.
                tarihDegismedi = eski.RandevuTarihi == r.RandevuTarihi;
            }
            // mesaj değerini hazırlar.
            string mesaj = validator.KontrolEt(r, tarihDegismedi);
            // İşlem için gereken koşulu kontrol eder.
            if (mesaj != "") return mesaj;
            // hizmet değerini hazırlar.
            var hizmet = hizmetRepo.TumunuGetir().Find(x => x.HizmetId == r.HizmetId);
            // Gerekli değerin boş olup olmadığını kontrol eder.
            if (hizmet == null) return "Seçilen hizmet bulunamadı.";
            // Randevu durumunu kontrol eder.
            if (r.Durum != "İptal")
            {
                // sure değerini hazırlar.
                int sure = hizmet.SureDakika > 0 ? hizmet.SureDakika : 30;
                // Randevu tarihini kontrol eder.
                if (repo.CakismaVarMi(r.RandevuTarihi, r.RandevuTarihi.AddMinutes(sure),
                    // İlgili işlemin devamını belirtir.
                    guncelleme ? (int?)r.RandevuId : null))
                    // Hesaplanan sonucu döndürür.
                    return "Bu saat aralığında başka bir randevu var.";
            }
            // Boş sonucu döndürür.
            return "";
        }

        // Yeni kaydı ekler.
        public bool Ekle(Randevu r, out string mesaj)
        {
            // mesaj değerini ayarlar.
            mesaj = KontrolEt(r, false);
            // İşlem için gereken koşulu kontrol eder.
            if (mesaj != "") return false;
            // ok değerini hazırlar.
            bool ok = repo.Ekle(r);
            // mesaj değerini ayarlar.
            mesaj = ok ? "Randevu oluşturuldu." : "Randevu oluşturulamadı.";
            // Hesaplanan sonucu döndürür.
            return ok;
        }

        // Seçili kaydı günceller.
        public bool Guncelle(Randevu r, out string mesaj)
        {
            // mesaj değerini ayarlar.
            mesaj = KontrolEt(r, true);
            // İşlem için gereken koşulu kontrol eder.
            if (mesaj != "") return false;
            // ok değerini hazırlar.
            bool ok = repo.Guncelle(r);
            // mesaj değerini ayarlar.
            mesaj = ok ? "Randevu güncellendi." : "Randevu güncellenemedi.";
            // Hesaplanan sonucu döndürür.
            return ok;
        }

        // Seçili kaydı siler.
        public bool Sil(int id, out string mesaj)
        {
            // İşlem için gereken koşulu kontrol eder.
            if (id <= 0) { mesaj = "Lütfen geçerli bir randevu seçin."; return false; }
            // ok değerini hazırlar.
            bool ok = repo.Sil(id);
            // mesaj değerini ayarlar.
            mesaj = ok ? "Randevu silindi." : "Randevu silinemedi.";
            // Hesaplanan sonucu döndürür.
            return ok;
        }
    }
}