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
        private readonly RandevuRepository repo = new RandevuRepository();
        private readonly HizmetRepository hizmetRepo = new HizmetRepository();
        private readonly RandevuValidator validator = new RandevuValidator();

        public List<Randevu> Listele(string arama = null, string durum = null, DateTime? tarih = null)
            => repo.FiltreliGetir(arama, durum, tarih);

        private string KontrolEt(Randevu r, bool guncelleme)
        {
            bool tarihDegismedi = false;
            if (guncelleme && r != null)
            {
                var eski = repo.TumunuGetir().Find(x => x.RandevuId == r.RandevuId);
                if (eski == null) return "Randevu bulunamadı.";
                tarihDegismedi = eski.RandevuTarihi == r.RandevuTarihi;
            }
            string mesaj = validator.KontrolEt(r, tarihDegismedi);
            if (mesaj != "") return mesaj;
            var hizmet = hizmetRepo.TumunuGetir().Find(x => x.HizmetId == r.HizmetId);
            if (hizmet == null) return "Seçilen hizmet bulunamadı.";
            if (r.Durum != "İptal")
            {
                int sure = hizmet.SureDakika > 0 ? hizmet.SureDakika : 30;
                if (repo.CakismaVarMi(r.RandevuTarihi, r.RandevuTarihi.AddMinutes(sure),
                    guncelleme ? (int?)r.RandevuId : null))
                    return "Bu saat aralığında başka bir randevu var.";
            }
            return "";
        }

        public bool Ekle(Randevu r, out string mesaj)
        {
            mesaj = KontrolEt(r, false);
            if (mesaj != "") return false;
            bool ok = repo.Ekle(r);
            mesaj = ok ? "Randevu oluşturuldu." : "Randevu oluşturulamadı.";
            return ok;
        }

        public bool Guncelle(Randevu r, out string mesaj)
        {
            mesaj = KontrolEt(r, true);
            if (mesaj != "") return false;
            bool ok = repo.Guncelle(r);
            mesaj = ok ? "Randevu güncellendi." : "Randevu güncellenemedi.";
            return ok;
        }

        public bool Sil(int id, out string mesaj)
        {
            if (id <= 0) { mesaj = "Lütfen geçerli bir randevu seçin."; return false; }
            bool ok = repo.Sil(id);
            mesaj = ok ? "Randevu silindi." : "Randevu silinemedi.";
            return ok;
        }
    }
}