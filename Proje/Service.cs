using System;
using System.Collections.Generic;

namespace Proje
{
    public class MusteriService
    {
        private MusteriRepository repo = new MusteriRepository(); // Müşteri repo nesnesi
        private MusteriValidator validator = new MusteriValidator(); // Müşteri kontrol nesnesi

        public List<Musteri> Listele()
        {
            return repo.TumunuGetir(); // Tüm müşterileri getirir
        }

        public bool Ekle(Musteri m, out string mesaj)
        {
            mesaj = validator.KontrolEt(m); // Önce veriyi kontrol eder
            if (mesaj != "") return false; // Hata varsa eklemez

            bool ok = repo.Ekle(m); // Kaydı ekler
            mesaj = ok ? "Müşteri eklendi." : "Müşteri eklenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        public bool Guncelle(Musteri m, out string mesaj)
        {
            mesaj = validator.KontrolEt(m); // Güncellemeden önce kontrol eder
            if (mesaj != "") return false; // Hata varsa güncellemez

            bool ok = repo.Guncelle(m); // Kaydı günceller
            mesaj = ok ? "Müşteri güncellendi." : "Müşteri güncellenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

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

    public class HizmetService
    {
        private HizmetRepository repo = new HizmetRepository(); // Hizmet repo nesnesi
        private HizmetValidator validator = new HizmetValidator(); // Hizmet kontrol nesnesi

        public List<Hizmet> Listele()
        {
            return repo.TumunuGetir(); // Tüm hizmetleri getirir
        }

        public bool Ekle(Hizmet h, out string mesaj)
        {
            mesaj = validator.KontrolEt(h); // Hizmet verisini kontrol eder
            if (mesaj != "") return false; // Hata varsa durur

            bool ok = repo.Ekle(h); // Hizmeti ekler
            mesaj = ok ? "Hizmet eklendi." : "Hizmet eklenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        public bool Guncelle(Hizmet h, out string mesaj)
        {
            mesaj = validator.KontrolEt(h); // Güncelleme öncesi kontrol
            if (mesaj != "") return false; // Hata varsa durur

            bool ok = repo.Guncelle(h); // Hizmeti günceller
            mesaj = ok ? "Hizmet güncellendi." : "Hizmet güncellenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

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

    public class RandevuService
    {
        private RandevuRepository repo = new RandevuRepository(); // Randevu repo nesnesi
        private RandevuValidator validator = new RandevuValidator(); // Randevu kontrol nesnesi

        public List<Randevu> Listele()
        {
            return repo.TumunuGetir(); // Randevuları getirir
        }

        public bool Ekle(Randevu r, out string mesaj)
        {
            var mevcutlar = repo.TumunuGetir(); // Çakışma kontrolü için mevcut randevular
            mesaj = validator.KontrolEt(r, mevcutlar); // Tarih ve çakışma kontrolü
            if (mesaj != "") return false; // Sorun varsa kaydetmez

            bool ok = repo.Ekle(r); // Randevuyu kaydeder
            mesaj = ok ? "Randevu oluşturuldu." : "Randevu oluşturulamadı."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        public bool Guncelle(Randevu r, out string mesaj)
        {
            var mevcutlar = repo.TumunuGetir(); // Çakışma kontrolü için mevcut randevular
            mesaj = validator.KontrolEt(r, mevcutlar); // Güncelleme öncesi kontrol
            if (mesaj != "") return false; // Sorun varsa güncellemez

            bool ok = repo.Guncelle(r); // Randevuyu günceller
            mesaj = ok ? "Randevu güncellendi." : "Randevu güncellenemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }

        public bool Sil(int id, out string mesaj)
        {
            if (id <= 0) // ID kontrolü
            {
                mesaj = "Geçerli bir randevu seçilmedi."; // Hata mesajı
                return false; // Silmez
            }

            bool ok = repo.Sil(id); // Randevuyu siler
            mesaj = ok ? "Randevu silindi." : "Randevu silinemedi."; // Sonuç mesajı
            return ok; // İşlem sonucu
        }
    }
}