// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
    public class HizmetRepository
    {
        // Tüm kayıtları getirir.
        public List<Hizmet> TumunuGetir()
        {
            // liste değerini hazırlar.
            var liste = new List<Hizmet>();
            // Kullanılan kaynağı işlem sonunda kapatır.
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                // Veritabanı bağlantısını açar.
                baglanti.Open();
                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var komut = new MySqlCommand("SELECT * FROM Hizmetler ORDER BY HizmetId DESC", baglanti))
                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var dr = komut.ExecuteReader())
                {
                    // Kayıtlar bitene kadar okumayı sürdürür.
                    while (dr.Read())
                    {
                        // Öğeyi listeye ekler.
                        liste.Add(new Hizmet
                        {
                            // hizmet kimlik değerini ayarlar.
                            HizmetId = Convert.ToInt32(dr["HizmetId"]),
                            // hizmet adı değerini ayarlar.
                            HizmetAdi = dr["HizmetAdi"].ToString(),
                            // ücret değerini ayarlar.
                            Ucret = Convert.ToDecimal(dr["Ucret"]),
                            // süre dakika değerini ayarlar.
                            SureDakika = dr["SureDakika"] == DBNull.Value ? 30 : Convert.ToInt32(dr["SureDakika"])
                        // İlgili işlemin devamını belirtir.
                        });
                    }
                }
            }
            // Hesaplanan sonucu döndürür.
            return liste;
        }

        // Yeni kaydı ekler.
        public bool Ekle(Hizmet h) => Calistir(
            // İlgili işlemin devamını belirtir.
            "INSERT INTO Hizmetler (HizmetAdi, Ucret, SureDakika) VALUES (@Ad, @Ucret, @Sure)",
            // İlgili işlemin devamını belirtir.
            ("@Ad", h.HizmetAdi), ("@Ucret", h.Ucret), ("@Sure", h.SureDakika));

        // Seçili kaydı günceller.
        public bool Guncelle(Hizmet h) => Calistir(
            // İlgili işlemin devamını belirtir.
            "UPDATE Hizmetler SET HizmetAdi=@Ad, Ucret=@Ucret, SureDakika=@Sure WHERE HizmetId=@Id",
            // İlgili işlemin devamını belirtir.
            ("@Id", h.HizmetId), ("@Ad", h.HizmetAdi), ("@Ucret", h.Ucret), ("@Sure", h.SureDakika));

        // Seçili kaydı siler.
        public bool Sil(int id) => Calistir("DELETE FROM Hizmetler WHERE HizmetId=@id", ("@id", id));

        // Veritabanı işlemini çalıştırır.
        private static bool Calistir(string sql, params (string Ad, object Deger)[] p)
        {
            // Kullanılan kaynağı işlem sonunda kapatır.
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                // Veritabanı bağlantısını açar.
                baglanti.Open();
                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    // Listedeki öğeleri sırayla işler.
                    foreach (var (ad, deger) in p) komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
                    // Hesaplanan sonucu döndürür.
                    return komut.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
