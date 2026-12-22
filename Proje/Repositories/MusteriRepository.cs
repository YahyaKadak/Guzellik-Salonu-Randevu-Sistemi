// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
    public class MusteriRepository
    {
        // Tüm kayıtları getirir.
        public List<Musteri> TumunuGetir()
        {
            // liste değerini hazırlar.
            var liste = new List<Musteri>();
            // Kullanılan kaynağı işlem sonunda kapatır.
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                // Veritabanı bağlantısını açar.
                baglanti.Open();
                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var komut = new MySqlCommand("SELECT * FROM Musteriler ORDER BY MusteriId DESC", baglanti))
                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var dr = komut.ExecuteReader())
                {
                    // Kayıtlar bitene kadar okumayı sürdürür.
                    while (dr.Read())
                    {
                        // Öğeyi listeye ekler.
                        liste.Add(new Musteri
                        {
                            // müşteri kimlik değerini ayarlar.
                            MusteriId = Convert.ToInt32(dr["MusteriId"]),
                            // ad soyad değerini ayarlar.
                            AdSoyad = dr["AdSoyad"].ToString(),
                            // telefon değerini ayarlar.
                            Telefon = dr["Telefon"]?.ToString() ?? "",
                            // kayit tarih değerini ayarlar.
                            KayitTarihi = dr["KayitTarihi"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["KayitTarihi"])
                        // İlgili işlemin devamını belirtir.
                        });
                    }
                }
            }
            // Hesaplanan sonucu döndürür.
            return liste;
        }

        // Yeni kaydı ekler.
        public bool Ekle(Musteri m) => Calistir(
            // İlgili işlemin devamını belirtir.
            "INSERT INTO Musteriler (AdSoyad, Telefon, KayitTarihi) VALUES (@AdSoyad, @Telefon, @KayitTarihi)",
            // İlgili işlemin devamını belirtir.
            ("@AdSoyad", m.AdSoyad),
            // İlgili işlemin devamını belirtir.
            ("@Telefon", m.Telefon ?? ""),
            // İlgili işlemin devamını belirtir.
            ("@KayitTarihi", DateTime.Now));

        // Seçili kaydı günceller.
        public bool Guncelle(Musteri m) => Calistir(
            // İlgili işlemin devamını belirtir.
            "UPDATE Musteriler SET AdSoyad=@AdSoyad, Telefon=@Telefon WHERE MusteriId=@MusteriId",
            // İlgili işlemin devamını belirtir.
            ("@MusteriId", m.MusteriId),
            // İlgili işlemin devamını belirtir.
            ("@AdSoyad", m.AdSoyad),
            // İlgili işlemin devamını belirtir.
            ("@Telefon", m.Telefon ?? ""));

        // Seçili kaydı siler.
        public bool Sil(int id) => Calistir("DELETE FROM Musteriler WHERE MusteriId=@id", ("@id", id));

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
