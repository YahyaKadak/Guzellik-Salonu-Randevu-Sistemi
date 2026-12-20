using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Proje
{
    public class MusteriRepository
    {
        public List<Musteri> TumunuGetir()
        {
            var liste = new List<Musteri>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                using (var komut = new MySqlCommand("SELECT * FROM Musteriler ORDER BY MusteriId DESC", baglanti))
                using (var dr = komut.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Musteri
                        {
                            MusteriId = Convert.ToInt32(dr["MusteriId"]),
                            AdSoyad = dr["AdSoyad"].ToString(),
                            Telefon = dr["Telefon"]?.ToString() ?? "",
                            KayitTarihi = dr["KayitTarihi"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["KayitTarihi"])
                        });
                    }
                }
            }
            return liste;
        }

        public bool Ekle(Musteri m) => Calistir(
            "INSERT INTO Musteriler (AdSoyad, Telefon, KayitTarihi) VALUES (@AdSoyad, @Telefon, @KayitTarihi)",
            ("@AdSoyad", m.AdSoyad),
            ("@Telefon", m.Telefon ?? ""),
            ("@KayitTarihi", DateTime.Now));

        public bool Guncelle(Musteri m) => Calistir(
            "UPDATE Musteriler SET AdSoyad=@AdSoyad, Telefon=@Telefon WHERE MusteriId=@MusteriId",
            ("@MusteriId", m.MusteriId),
            ("@AdSoyad", m.AdSoyad),
            ("@Telefon", m.Telefon ?? ""));

        public bool Sil(int id) => Calistir("DELETE FROM Musteriler WHERE MusteriId=@id", ("@id", id));

        private static bool Calistir(string sql, params (string Ad, object Deger)[] p)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    foreach (var (ad, deger) in p) komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
                    return komut.ExecuteNonQuery() > 0;
                }
            }
        }
    }

    public class HizmetRepository
    {
        public List<Hizmet> TumunuGetir()
        {
            var liste = new List<Hizmet>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                using (var komut = new MySqlCommand("SELECT * FROM Hizmetler ORDER BY HizmetId DESC", baglanti))
                using (var dr = komut.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Hizmet
                        {
                            HizmetId = Convert.ToInt32(dr["HizmetId"]),
                            HizmetAdi = dr["HizmetAdi"].ToString(),
                            Ucret = Convert.ToDecimal(dr["Ucret"]),
                            SureDakika = dr["SureDakika"] == DBNull.Value ? 30 : Convert.ToInt32(dr["SureDakika"])
                        });
                    }
                }
            }
            return liste;
        }

        public bool Ekle(Hizmet h) => Calistir(
            "INSERT INTO Hizmetler (HizmetAdi, Ucret, SureDakika) VALUES (@Ad, @Ucret, @Sure)",
            ("@Ad", h.HizmetAdi), ("@Ucret", h.Ucret), ("@Sure", h.SureDakika));

        public bool Guncelle(Hizmet h) => Calistir(
            "UPDATE Hizmetler SET HizmetAdi=@Ad, Ucret=@Ucret, SureDakika=@Sure WHERE HizmetId=@Id",
            ("@Id", h.HizmetId), ("@Ad", h.HizmetAdi), ("@Ucret", h.Ucret), ("@Sure", h.SureDakika));

        public bool Sil(int id) => Calistir("DELETE FROM Hizmetler WHERE HizmetId=@id", ("@id", id));

        private static bool Calistir(string sql, params (string Ad, object Deger)[] p)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    foreach (var (ad, deger) in p) komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
                    return komut.ExecuteNonQuery() > 0;
                }
            }
        }
    }

    public class RandevuRepository
    {
        public List<Randevu> TumunuGetir() => FiltreliGetir();

        public List<Randevu> FiltreliGetir(string arama = null, string durum = null, DateTime? tarih = null)
        {
            var liste = new List<Randevu>();
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sql = @"SELECT r.RandevuId, r.MusteriId, r.HizmetId, r.RandevuTarihi, r.Durum,
                                      m.AdSoyad AS MusteriAdSoyad, h.HizmetAdi, h.Ucret AS HizmetUcreti
                               FROM Randevular r
                               INNER JOIN Musteriler m ON r.MusteriId = m.MusteriId
                               INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId
                               WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(arama)) sql += " AND (m.AdSoyad LIKE @Arama OR m.Telefon LIKE @Arama)";
                if (!string.IsNullOrWhiteSpace(durum) && durum != "Tümü") sql += " AND r.Durum = @Durum";
                if (tarih.HasValue) sql += " AND DATE(r.RandevuTarihi) = DATE(@Tarih)";
                sql += " ORDER BY r.RandevuTarihi DESC";

                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    if (!string.IsNullOrWhiteSpace(arama)) komut.Parameters.AddWithValue("@Arama", "%" + arama.Trim() + "%");
                    if (!string.IsNullOrWhiteSpace(durum) && durum != "Tümü") komut.Parameters.AddWithValue("@Durum", durum);
                    if (tarih.HasValue) komut.Parameters.AddWithValue("@Tarih", tarih.Value.Date);

                    using (var dr = komut.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            liste.Add(new Randevu
                            {
                                RandevuId = Convert.ToInt32(dr["RandevuId"]),
                                MusteriId = Convert.ToInt32(dr["MusteriId"]),
                                HizmetId = Convert.ToInt32(dr["HizmetId"]),
                                RandevuTarihi = Convert.ToDateTime(dr["RandevuTarihi"]),
                                Durum = dr["Durum"]?.ToString() ?? "Bekliyor",
                                MusteriAdSoyad = dr["MusteriAdSoyad"].ToString(),
                                HizmetAdi = dr["HizmetAdi"].ToString(),
                                HizmetUcreti = dr["HizmetUcreti"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["HizmetUcreti"])
                            });
                        }
                    }
                }
            }
            return liste;
        }

        public bool CakismaVarMi(DateTime baslangic, DateTime bitis, int? haricRandevuId = null)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sql = @"SELECT r.RandevuTarihi, IFNULL(h.SureDakika, 30) AS SureDakika
                               FROM Randevular r
                               INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId
                               WHERE r.Durum <> 'İptal' AND DATE(r.RandevuTarihi) = DATE(@Tarih)" +
                               (haricRandevuId.HasValue ? " AND r.RandevuId <> @Id" : "");

                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@Tarih", baslangic.Date);
                    if (haricRandevuId.HasValue) komut.Parameters.AddWithValue("@Id", haricRandevuId.Value);

                    using (var dr = komut.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var mBas = Convert.ToDateTime(dr["RandevuTarihi"]);
                            var mBit = mBas.AddMinutes(Convert.ToInt32(dr["SureDakika"]));
                            if (baslangic < mBit && bitis > mBas) return true;
                        }
                    }
                }
            }
            return false;
        }

        public decimal TamamlananCiroGetir(DateTime? bas = null, DateTime? bit = null)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                string sql = @"SELECT IFNULL(SUM(h.Ucret), 0)
                               FROM Randevular r
                               INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId
                               WHERE r.Durum = 'Tamamlandı'";
                if (bas.HasValue) sql += " AND r.RandevuTarihi >= @Bas";
                if (bit.HasValue) sql += " AND r.RandevuTarihi <= @Bit";

                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    if (bas.HasValue) komut.Parameters.AddWithValue("@Bas", bas.Value);
                    if (bit.HasValue) komut.Parameters.AddWithValue("@Bit", bit.Value);
                    var sonuc = komut.ExecuteScalar();
                    return sonuc == null || sonuc == DBNull.Value ? 0m : Convert.ToDecimal(sonuc);
                }
            }
        }

        public bool DurumGuncelle(int randevuId, string yeniDurum) => Calistir(
            "UPDATE Randevular SET Durum=@Durum WHERE RandevuId=@Id", ("@Durum", yeniDurum), ("@Id", randevuId));

        public bool Ekle(Randevu r) => Calistir(
            "INSERT INTO Randevular (MusteriId, HizmetId, RandevuTarihi, Durum) VALUES (@MusteriId, @HizmetId, @Tarih, @Durum)",
            ("@MusteriId", r.MusteriId), ("@HizmetId", r.HizmetId), ("@Tarih", r.RandevuTarihi),
            ("@Durum", string.IsNullOrWhiteSpace(r.Durum) ? "Bekliyor" : r.Durum));

        public bool Guncelle(Randevu r) => Calistir(
            "UPDATE Randevular SET MusteriId=@MusteriId, HizmetId=@HizmetId, RandevuTarihi=@Tarih, Durum=@Durum WHERE RandevuId=@Id",
            ("@Id", r.RandevuId), ("@MusteriId", r.MusteriId), ("@HizmetId", r.HizmetId),
            ("@Tarih", r.RandevuTarihi), ("@Durum", r.Durum));

        public bool Sil(int id) => Calistir("DELETE FROM Randevular WHERE RandevuId=@id", ("@id", id));

        private static bool Calistir(string sql, params (string Ad, object Deger)[] p)
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                using (var komut = new MySqlCommand(sql, baglanti))
                {
                    foreach (var (ad, deger) in p) komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
                    return komut.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}