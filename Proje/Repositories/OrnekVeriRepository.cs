using System;
using MySql.Data.MySqlClient;

namespace Proje
{
    // Örnek kayıtları mevcut kayıtları değiştirmeden ekler.
    public class OrnekVeriRepository
    {
        private static bool TabloBosMu(MySqlConnection baglanti, MySqlTransaction islem, string sorgu)
        {
            using (var komut = new MySqlCommand(sorgu, baglanti, islem))
                return Convert.ToInt32(komut.ExecuteScalar()) == 0;
        }

        public void Hazirla()
        {
            using (var baglanti = DbBaglanti.BaglantiGetir())
            {
                baglanti.Open();
                using (var islem = baglanti.BeginTransaction())
                {
                    bool musteriBos = TabloBosMu(baglanti, islem, "SELECT COUNT(*) FROM Musteriler");
                    bool hizmetBos = TabloBosMu(baglanti, islem, "SELECT COUNT(*) FROM Hizmetler");
                    foreach (var m in new[] { ("Deniz Yılmaz", "00000000001"), ("Ece Demir", "00000000002"), ("Ada Kaya", "00000000003") })
                    {
                        if (!musteriBos) break;
                        using (var kontrol = new MySqlCommand("SELECT COUNT(*) FROM Musteriler WHERE AdSoyad=@ad", baglanti, islem))
                        {
                            kontrol.Parameters.AddWithValue("@ad", m.Item1);
                            if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0) continue;
                        }
                        using (var ekle = new MySqlCommand("INSERT INTO Musteriler (AdSoyad, Telefon) VALUES (@ad, @telefon)", baglanti, islem))
                        {
                            ekle.Parameters.AddWithValue("@ad", m.Item1);
                            ekle.Parameters.AddWithValue("@telefon", m.Item2);
                            ekle.ExecuteNonQuery();
                        }
                    }
                    foreach (var h in new[] { ("Saç kesimi", 450m, 45), ("Fön", 250m, 30), ("Manikür", 350m, 40) })
                    {
                        if (!hizmetBos) break;
                        using (var kontrol = new MySqlCommand("SELECT COUNT(*) FROM Hizmetler WHERE HizmetAdi=@ad", baglanti, islem))
                        {
                            kontrol.Parameters.AddWithValue("@ad", h.Item1);
                            if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0) continue;
                        }
                        using (var ekle = new MySqlCommand("INSERT INTO Hizmetler (HizmetAdi, Ucret, SureDakika) VALUES (@ad, @ucret, @sure)", baglanti, islem))
                        {
                            ekle.Parameters.AddWithValue("@ad", h.Item1);
                            ekle.Parameters.AddWithValue("@ucret", h.Item2);
                            ekle.Parameters.AddWithValue("@sure", h.Item3);
                            ekle.ExecuteNonQuery();
                        }
                    }
                    islem.Commit();
                }
            }
        }
    }
}
