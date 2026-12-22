// System ad alanını kullanır.
using System;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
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
}
