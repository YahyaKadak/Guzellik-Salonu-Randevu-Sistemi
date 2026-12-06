using System;
using MySql.Data.MySqlClient;

namespace Proje
{
    public class DbBaglanti
    {
        private static string baglantiCumlesi = "Server=localhost;Database=GuzellikSalonuDB;Uid=root;Pwd=1234;"; // MySQL bağlantı cümlesi

        public static MySqlConnection BaglantiGetir()
        {
            return new MySqlConnection(baglantiCumlesi); // Yeni bağlantı nesnesi oluşturur
        }
    }

    public class Musteri
    {
        public int MusteriId { get; set; } // Müşteri ID
        public string AdSoyad { get; set; } // Ad soyad
        public string Telefon { get; set; } // Telefon
        public DateTime KayitTarihi { get; set; } // Kayıt tarihi
    }

    public class Hizmet
    {
        public int HizmetId { get; set; } // Hizmet ID
        public string HizmetAdi { get; set; } // Hizmet adı
        public decimal Ucret { get; set; } // Ücret
        public int SureDakika { get; set; } // Süre (dakika)
    }

    public class Randevu
    {
        public int RandevuId { get; set; } // Randevu ID
        public int MusteriId { get; set; } // Müşteri ID
        public int HizmetId { get; set; } // Hizmet ID
        public DateTime RandevuTarihi { get; set; } // Randevu tarihi
        public string Durum { get; set; } // Durum
        public string MusteriAdSoyad { get; set; } // Müşteri adı
        public string HizmetAdi { get; set; } // Hizmet adı
    }
}