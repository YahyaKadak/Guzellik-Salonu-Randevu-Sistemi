using System;
using System.Collections.Generic;

namespace Proje
{
    public class MusteriValidator
    {
        public string KontrolEt(Musteri m)
        {
            if (m == null) return "Müşteri bilgisi boş geldi."; // Nesne boşsa uyarır
            if (string.IsNullOrWhiteSpace(m.AdSoyad)) return "Ad soyad boş bırakılamaz."; // İsim zorunlu
            if (m.AdSoyad.Trim().Length < 2) return "Ad soyad en az 2 karakter olmalı."; // Çok kısa isimleri engeller
            if (!string.IsNullOrWhiteSpace(m.Telefon) && m.Telefon.Trim().Length < 10) return "Telefon numarası eksik görünüyor."; // Telefon girildiyse en az 10 hane bakar
            return ""; // Hata yoksa boş metin döner
        }
    }

    public class HizmetValidator
    {
        public string KontrolEt(Hizmet h)
        {
            if (h == null) return "Hizmet bilgisi boş geldi."; // Nesne boşsa uyarır
            if (string.IsNullOrWhiteSpace(h.HizmetAdi)) return "Hizmet adı boş bırakılamaz."; // Hizmet adı zorunlu
            if (h.Ucret <= 0) return "Ücret sıfırdan büyük olmalı."; // Ücret kontrolü
            if (h.SureDakika <= 0) return "Süre sıfırdan büyük olmalı."; // Dakika kontrolü
            return ""; // Hata yoksa boş metin döner
        }
    }

    public class RandevuValidator
    {
        public string KontrolEt(Randevu r, bool tarihDegismedi = false)
        {
            if (r == null) return "Randevu bilgisi boş geldi.";
            if (r.MusteriId <= 0) return "Lütfen bir müşteri seçin.";
            if (r.HizmetId <= 0) return "Lütfen bir hizmet seçin.";
            if (!tarihDegismedi && r.RandevuTarihi < DateTime.Now.AddMinutes(-5))
                return "Geçmiş bir zamana randevu verilmez.";
            if (r.Durum != "Bekliyor" && r.Durum != "Onaylandı" &&
                r.Durum != "Tamamlandı" && r.Durum != "İptal")
                return "Geçerli bir durum seçin.";
            return "";
        }
    }
}