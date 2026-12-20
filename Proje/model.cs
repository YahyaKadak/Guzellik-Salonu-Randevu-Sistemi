// System ad alanını kullanır.
using System;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
    // db bağlantı sınıfını tanımlar.
    public class DbBaglanti
    {
        // bağlantı cumlesi alanını tanımlar.
        private static string baglantiCumlesi = "Server=localhost;Database=GuzellikSalonuDB;Uid=root;Pwd=;";

        // MySQL bağlantısı oluşturur.
        public static MySqlConnection BaglantiGetir()
        {
            // Yeni MySQL bağlantısını döndürür.
            return new MySqlConnection(baglantiCumlesi);
        }
    }

    // müşteri sınıfını tanımlar.
    public class Musteri
    {
        // müşteri kimlik bilgisini tutar.
        public int MusteriId { get; set; }
        // ad soyad bilgisini tutar.
        public string AdSoyad { get; set; }
        // telefon bilgisini tutar.
        public string Telefon { get; set; }
        // kayit tarih bilgisini tutar.
        public DateTime KayitTarihi { get; set; }
    }

    // hizmet sınıfını tanımlar.
    public class Hizmet
    {
        // hizmet kimlik bilgisini tutar.
        public int HizmetId { get; set; }
        // hizmet adı bilgisini tutar.
        public string HizmetAdi { get; set; }
        // ücret bilgisini tutar.
        public decimal Ucret { get; set; }
        // süre dakika bilgisini tutar.
        public int SureDakika { get; set; } = 30;
    }

    // randevu sınıfını tanımlar.
    public class Randevu
    {
        // randevu kimlik bilgisini tutar.
        public int RandevuId { get; set; }
        // müşteri kimlik bilgisini tutar.
        public int MusteriId { get; set; }
        // hizmet kimlik bilgisini tutar.
        public int HizmetId { get; set; }
        // randevu tarih bilgisini tutar.
        public DateTime RandevuTarihi { get; set; }
        // durum bilgisini tutar.
        public string Durum { get; set; } = "Bekliyor";
        // müşteri ad soyad bilgisini tutar.
        public string MusteriAdSoyad { get; set; }
        // hizmet adı bilgisini tutar.
        public string HizmetAdi { get; set; }
        // hizmet ucreti bilgisini tutar.
        public decimal HizmetUcreti { get; set; }
    }
}