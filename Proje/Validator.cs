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
        public string KontrolEt(Randevu r, List<Randevu> mevcutRandevular = null)
        {
            if (r == null) return "Randevu bilgisi boş geldi."; // Nesne boşsa uyarır
            if (r.MusteriId <= 0) return "Lütfen bir müşteri seçin."; // Müşteri seçimi zorunlu
            if (r.HizmetId <= 0) return "Lütfen bir hizmet seçin."; // Hizmet seçimi zorunlu
            if (r.RandevuTarihi < DateTime.Now.AddMinutes(-5)) return "Geçmiş bir zamana randevu verilmez."; // Geçmiş tarih kontrolü

            if (mevcutRandevular != null) // Çakışma listesi gönderildiyse bakar
            {
                foreach (var item in mevcutRandevular) // Mevcut randevuları gezer
                {
                    if (item.RandevuId != r.RandevuId && item.Durum != "İptal") // Kendisi ve iptal olanlar hariç
                    {
                        double farkDakika = Math.Abs((item.RandevuTarihi - r.RandevuTarihi).TotalMinutes); // İki randevu arasındaki dakika farkı
                        if (farkDakika < 30) // 30 dakika içindeyse çakışma sayar
                        {
                            return "Bu saat aralığında başka bir randevu var."; // Çakışma mesajı
                        }
                    }
                }
            }

            return ""; // Sorun yoksa boş metin döner
        }
    }
}