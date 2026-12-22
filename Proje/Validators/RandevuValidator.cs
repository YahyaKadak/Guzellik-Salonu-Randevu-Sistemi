// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
    public class RandevuValidator
    {
        // Veriyi kurallara göre kontrol eder.
        public string KontrolEt(Randevu r, bool tarihDegismedi = false)
        {
            // Gerekli değerin boş olup olmadığını kontrol eder.
            if (r == null) return "Randevu bilgisi boş geldi.";
            // İşlem için gereken koşulu kontrol eder.
            if (r.MusteriId <= 0) return "Lütfen bir müşteri seçin.";
            // İşlem için gereken koşulu kontrol eder.
            if (r.HizmetId <= 0) return "Lütfen bir hizmet seçin.";
            // Randevu tarihini kontrol eder.
            if (!tarihDegismedi && r.RandevuTarihi < DateTime.Now.AddMinutes(-5))
                // Hesaplanan sonucu döndürür.
                return "Geçmiş bir zamana randevu verilmez.";
            // Randevu durumunu kontrol eder.
            if (r.Durum != "Bekliyor" && r.Durum != "Onaylandı" &&
                // İlgili işlemin devamını belirtir.
                r.Durum != "Tamamlandı" && r.Durum != "İptal")
                // Hesaplanan sonucu döndürür.
                return "Geçerli bir durum seçin.";
            // Boş sonucu döndürür.
            return "";
        }
    }
}
