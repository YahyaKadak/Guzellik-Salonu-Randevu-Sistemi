using System;
using MySql.Data.MySqlClient;

namespace Proje
{
    public class DbBaglanti
    {
        // GitHub'a gönderirken Pwd kısmını boş bırak; yerelde test ederken 741852 yaz
        private static string baglantiCumlesi = "Server=localhost;Database=GuzellikSalonuDB;Uid=root;Pwd=;";

        public static MySqlConnection BaglantiGetir()
        {
            return new MySqlConnection(baglantiCumlesi);
        }
    }

    public class Musteri
    {
        public int MusteriId { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public DateTime KayitTarihi { get; set; }
    }

    public class Hizmet
    {
        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; }
        public decimal Ucret { get; set; }
        public int SureDakika { get; set; } = 30;
    }

    public class Randevu
    {
        public int RandevuId { get; set; }
        public int MusteriId { get; set; }
        public int HizmetId { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string Durum { get; set; } = "Bekliyor";
        public string MusteriAdSoyad { get; set; }
        public string HizmetAdi { get; set; }
        public decimal HizmetUcreti { get; set; }
    }
}