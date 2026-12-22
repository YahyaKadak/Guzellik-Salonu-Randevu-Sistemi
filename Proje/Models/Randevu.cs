// System ad alanını kullanır.
using System;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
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
