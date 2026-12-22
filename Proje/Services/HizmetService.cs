// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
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
}
