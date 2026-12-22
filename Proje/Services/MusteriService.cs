// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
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
}
