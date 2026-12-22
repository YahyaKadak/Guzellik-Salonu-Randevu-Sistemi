// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
    public class HizmetValidator
    {
        // Veriyi kurallara göre kontrol eder.
        public string KontrolEt(Hizmet h)
        {
            if (h == null) return "Hizmet bilgisi boş geldi."; // Nesne boşsa uyarır
            if (string.IsNullOrWhiteSpace(h.HizmetAdi)) return "Hizmet adı boş bırakılamaz."; // Hizmet adı zorunlu
            if (h.Ucret <= 0) return "Ücret sıfırdan büyük olmalı."; // Ücret kontrolü
            if (h.SureDakika <= 0) return "Süre sıfırdan büyük olmalı."; // Dakika kontrolü
            return ""; // Hata yoksa boş metin döner
        }
    }
}
