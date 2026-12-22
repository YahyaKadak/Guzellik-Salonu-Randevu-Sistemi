// System ad alanını kullanır.
using System;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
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
}
