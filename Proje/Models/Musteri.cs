// System ad alanını kullanır.
using System;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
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
}
