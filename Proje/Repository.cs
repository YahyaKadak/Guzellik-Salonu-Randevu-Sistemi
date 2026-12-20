// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;
// MySql.Data.MySqlClient ad alanını kullanır.
using MySql.Data.MySqlClient;

// Sınıfların ad alanını belirler.
namespace Proje
{
    // müşteri veri erişimi sınıfını tanımlar.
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

    // hizmet veri erişimi sınıfını tanımlar.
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

    // randevu veri erişimi sınıfını tanımlar.
    public class RandevuRepository
    {
        // Tüm kayıtları getirir.
        public List<Randevu> TumunuGetir() => FiltreliGetir();

        // Filtreye uyan randevuları getirir.
        public List<Randevu> FiltreliGetir(string arama = null, string durum = null, DateTime? tarih = null)
        {
            // liste değerini hazırlar.
            var liste = new List<Randevu>();
            // Kullanılan kaynağı işlem sonunda kapatır.
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                // Veritabanı bağlantısını açar.
                baglanti.Open();
                // Veritabanı işleminin sorgusunu hazırlar.
                string sql = @"SELECT r.RandevuId, r.MusteriId, r.HizmetId, r.RandevuTarihi, r.Durum,
                                      m.AdSoyad AS MusteriAdSoyad, h.HizmetAdi, h.Ucret AS HizmetUcreti
                               FROM Randevular r
                               INNER JOIN Musteriler m ON r.MusteriId = m.MusteriId
                               INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId
                               WHERE 1=1";

                // Metnin boş olup olmadığını kontrol eder.
                if (!string.IsNullOrWhiteSpace(arama)) sql += " AND (m.AdSoyad LIKE @Arama OR m.Telefon LIKE @Arama)";
                // Metnin boş olup olmadığını kontrol eder.
                if (!string.IsNullOrWhiteSpace(durum) && durum != "Tümü") sql += " AND r.Durum = @Durum";
                // Randevu tarihini kontrol eder.
                if (tarih.HasValue) sql += " AND DATE(r.RandevuTarihi) = DATE(@Tarih)";
                // sql olayını bağlar.
                sql += " ORDER BY r.RandevuTarihi DESC";

                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    // Metnin boş olup olmadığını kontrol eder.
                    if (!string.IsNullOrWhiteSpace(arama)) komut.Parameters.AddWithValue("@Arama", "%" + arama.Trim() + "%");
                    // Metnin boş olup olmadığını kontrol eder.
                    if (!string.IsNullOrWhiteSpace(durum) && durum != "Tümü") komut.Parameters.AddWithValue("@Durum", durum);
                    // İşlem için gereken koşulu kontrol eder.
                    if (tarih.HasValue) komut.Parameters.AddWithValue("@Tarih", tarih.Value.Date);

                    // Kullanılan kaynağı işlem sonunda kapatır.
                    using (var dr = komut.ExecuteReader())
                    {
                        // Kayıtlar bitene kadar okumayı sürdürür.
                        while (dr.Read())
                        {
                            // Öğeyi listeye ekler.
                            liste.Add(new Randevu
                            {
                                // randevu kimlik değerini ayarlar.
                                RandevuId = Convert.ToInt32(dr["RandevuId"]),
                                // müşteri kimlik değerini ayarlar.
                                MusteriId = Convert.ToInt32(dr["MusteriId"]),
                                // hizmet kimlik değerini ayarlar.
                                HizmetId = Convert.ToInt32(dr["HizmetId"]),
                                // randevu tarih değerini ayarlar.
                                RandevuTarihi = Convert.ToDateTime(dr["RandevuTarihi"]),
                                // durum değerini ayarlar.
                                Durum = dr["Durum"]?.ToString() ?? "Bekliyor",
                                // müşteri ad soyad değerini ayarlar.
                                MusteriAdSoyad = dr["MusteriAdSoyad"].ToString(),
                                // hizmet adı değerini ayarlar.
                                HizmetAdi = dr["HizmetAdi"].ToString(),
                                // hizmet ucreti değerini ayarlar.
                                HizmetUcreti = dr["HizmetUcreti"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["HizmetUcreti"])
                            // İlgili işlemin devamını belirtir.
                            });
                        }
                    }
                }
            }
            // Hesaplanan sonucu döndürür.
            return liste;
        }

        // Saat aralığı çakışmasını kontrol eder.
        public bool CakismaVarMi(DateTime baslangic, DateTime bitis, int? haricRandevuId = null)
        {
            // Kullanılan kaynağı işlem sonunda kapatır.
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                // Veritabanı bağlantısını açar.
                baglanti.Open();
                // Veritabanı işleminin sorgusunu hazırlar.
                string sql = @"SELECT r.RandevuTarihi, IFNULL(h.SureDakika, 30) AS SureDakika
                               FROM Randevular r
                               INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId
                               WHERE r.Durum <> 'İptal' AND r.RandevuTarihi < @Bit" +
                               // İlgili işlemin devamını belirtir.
                               (haricRandevuId.HasValue ? " AND r.RandevuId <> @Id" : "");

                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    // Sorgu parametresini ekler.
                    komut.Parameters.AddWithValue("@Bit", bitis);
                    // İşlem için gereken koşulu kontrol eder.
                    if (haricRandevuId.HasValue) komut.Parameters.AddWithValue("@Id", haricRandevuId.Value);

                    // Kullanılan kaynağı işlem sonunda kapatır.
                    using (var dr = komut.ExecuteReader())
                    {
                        // Kayıtlar bitene kadar okumayı sürdürür.
                        while (dr.Read())
                        {
                            // m bas değerini hazırlar.
                            var mBas = Convert.ToDateTime(dr["RandevuTarihi"]);
                            // m bit değerini hazırlar.
                            var mBit = mBas.AddMinutes(Convert.ToInt32(dr["SureDakika"]));
                            // İşlem için gereken koşulu kontrol eder.
                            if (baslangic < mBit && bitis > mBas) return true;
                        }
                    }
                }
            }
            // Hesaplanan sonucu döndürür.
            return false;
        }

        // Tamamlanan randevuların cirosunu hesaplar.
        public decimal TamamlananCiroGetir(DateTime? bas = null, DateTime? bit = null)
        {
            // Kullanılan kaynağı işlem sonunda kapatır.
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                // Veritabanı bağlantısını açar.
                baglanti.Open();
                // Veritabanı işleminin sorgusunu hazırlar.
                string sql = @"SELECT IFNULL(SUM(h.Ucret), 0)
                               FROM Randevular r
                               INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId
                               WHERE r.Durum = 'Tamamlandı'";
                // Randevu tarihini kontrol eder.
                if (bas.HasValue) sql += " AND r.RandevuTarihi >= @Bas";
                // Randevu tarihini kontrol eder.
                if (bit.HasValue) sql += " AND r.RandevuTarihi <= @Bit";

                // Kullanılan kaynağı işlem sonunda kapatır.
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    // İşlem için gereken koşulu kontrol eder.
                    if (bas.HasValue) komut.Parameters.AddWithValue("@Bas", bas.Value);
                    // İşlem için gereken koşulu kontrol eder.
                    if (bit.HasValue) komut.Parameters.AddWithValue("@Bit", bit.Value);
                    // sonuc değerini hazırlar.
                    var sonuc = komut.ExecuteScalar();
                    // Hesaplanan sonucu döndürür.
                    return sonuc == null || sonuc == DBNull.Value ? 0m : Convert.ToDecimal(sonuc);
                }
            }
        }

        // Randevu durumunu günceller.
        public bool DurumGuncelle(int randevuId, string yeniDurum) => Calistir(
            // İlgili işlemin devamını belirtir.
            "UPDATE Randevular SET Durum=@Durum WHERE RandevuId=@Id", ("@Durum", yeniDurum), ("@Id", randevuId));

        // Yeni kaydı ekler.
        public bool Ekle(Randevu r) => Calistir(
            // İlgili işlemin devamını belirtir.
            "INSERT INTO Randevular (MusteriId, HizmetId, RandevuTarihi, Durum) VALUES (@MusteriId, @HizmetId, @Tarih, @Durum)",
            // İlgili işlemin devamını belirtir.
            ("@MusteriId", r.MusteriId), ("@HizmetId", r.HizmetId), ("@Tarih", r.RandevuTarihi),
            // İlgili işlemin devamını belirtir.
            ("@Durum", string.IsNullOrWhiteSpace(r.Durum) ? "Bekliyor" : r.Durum));

        // Seçili kaydı günceller.
        public bool Guncelle(Randevu r) => Calistir(
            // İlgili işlemin devamını belirtir.
            "UPDATE Randevular SET MusteriId=@MusteriId, HizmetId=@HizmetId, RandevuTarihi=@Tarih, Durum=@Durum WHERE RandevuId=@Id",
            // İlgili işlemin devamını belirtir.
            ("@Id", r.RandevuId), ("@MusteriId", r.MusteriId), ("@HizmetId", r.HizmetId),
            // İlgili işlemin devamını belirtir.
            ("@Tarih", r.RandevuTarihi), ("@Durum", r.Durum));

        // Seçili kaydı siler.
        public bool Sil(int id) => Calistir("DELETE FROM Randevular WHERE RandevuId=@id", ("@id", id));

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