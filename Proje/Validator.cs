// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;

// Sınıfların ad alanını belirler.
namespace Proje
{
    // müşteri doğrulayıcı sınıfını tanımlar.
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

    // hizmet doğrulayıcı sınıfını tanımlar.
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

    // randevu doğrulayıcı sınıfını tanımlar.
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