// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
    public class MusteriValidator
    {
        // Veriyi kurallara göre kontrol eder.
        public string KontrolEt(Musteri m)
        {
            if (m == null) return "Müşteri bilgisi boş geldi."; // Nesne boşsa uyarır
            if (string.IsNullOrWhiteSpace(m.AdSoyad)) return "Ad soyad boş bırakılamaz."; // İsim zorunlu
            if (m.AdSoyad.Trim().Length < 2) return "Ad soyad en az 2 karakter olmalı."; // Çok kısa isimleri engeller
            if (!string.IsNullOrWhiteSpace(m.Telefon) && m.Telefon.Trim().Length < 10) return "Telefon numarası eksik görünüyor."; // Telefon girildiyse en az 10 hane bakar
            return ""; // Hata yoksa boş metin döner
        }
    }
}
