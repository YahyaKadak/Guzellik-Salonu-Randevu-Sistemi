// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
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
