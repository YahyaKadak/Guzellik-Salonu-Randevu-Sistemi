using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Proje
{
    public class MusteriRepository
    {
        public List<Musteri> TumunuGetir()
        {
            List<Musteri> liste = new List<Musteri>(); // Müşterileri tutacak liste
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            MySqlCommand komut = new MySqlCommand("SELECT * FROM Musteriler ORDER BY MusteriId DESC", baglanti); // Müşterileri tersten çeken sorgu
            MySqlDataReader dr = komut.ExecuteReader(); // Sorguyu çalıştırıp okuyucuyu başlatır
            while (dr.Read()) // Satırlar bitene kadar tek tek okur
            {
                Musteri m = new Musteri(); // Yeni müşteri nesnesi oluşturur
                m.MusteriId = Convert.ToInt32(dr["MusteriId"]); // Müşteri ID'sini alır
                m.AdSoyad = dr["AdSoyad"].ToString(); // Müşteri adını soyadını alır
                m.Telefon = dr["Telefon"].ToString(); // Telefon boşsa da sorun olmaz
                m.KayitTarihi = dr["KayitTarihi"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["KayitTarihi"]); // Tarih boşsa şu anı alır
                liste.Add(m); // Müşteriyi listeye ekler
            }
            baglanti.Close(); // Bağlantıyı kapatır
            return liste; // Müşteri listesini geri döndürür
        }

        public bool Ekle(Musteri m)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            string sql = "INSERT INTO Musteriler (AdSoyad, Telefon, KayitTarihi) VALUES (@AdSoyad, @Telefon, @KayitTarihi)"; // Parametreli ekleme sorgusu
            MySqlCommand komut = new MySqlCommand(sql, baglanti); // SQL komutunu oluşturur
            komut.Parameters.AddWithValue("@AdSoyad", m.AdSoyad); // AdSoyad parametresini verir
            komut.Parameters.AddWithValue("@Telefon", m.Telefon ?? ""); // Telefon null ise boş metin gönderir
            komut.Parameters.AddWithValue("@KayitTarihi", DateTime.Now); // Şimdilik kayıt anını alıyor
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // En az bir kayıt eklendiyse true döner
        }

        public bool Guncelle(Musteri m)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            string sql = "UPDATE Musteriler SET AdSoyad=@AdSoyad, Telefon=@Telefon WHERE MusteriId=@MusteriId"; // Parametreli güncelleme sorgusu
            MySqlCommand komut = new MySqlCommand(sql, baglanti); // SQL komutunu oluşturur
            komut.Parameters.AddWithValue("@MusteriId", m.MusteriId); // Güncellenecek müşteri ID'si
            komut.Parameters.AddWithValue("@AdSoyad", m.AdSoyad); // Yeni ad soyad bilgisi
            komut.Parameters.AddWithValue("@Telefon", m.Telefon ?? ""); // Yeni telefon bilgisi
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Güncelleme olduysa true döner
        }

        public bool Sil(int id)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            MySqlCommand komut = new MySqlCommand("DELETE FROM Musteriler WHERE MusteriId=@id", baglanti); // ID'ye göre silme sorgusu
            komut.Parameters.AddWithValue("@id", id); // Silinecek müşteri ID'sini verir
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Silme olduysa true döner
        }
    }

    public class HizmetRepository
    {
        public List<Hizmet> TumunuGetir()
        {
            List<Hizmet> liste = new List<Hizmet>(); // Hizmetleri tutacak liste
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            MySqlCommand komut = new MySqlCommand("SELECT * FROM Hizmetler ORDER BY HizmetId DESC", baglanti); // Hizmetleri tersten çeken sorgu
            MySqlDataReader dr = komut.ExecuteReader(); // Kayıtları okumaya başlar
            while (dr.Read()) // Her hizmet satırını okur
            {
                Hizmet h = new Hizmet(); // Yeni hizmet nesnesi oluşturur
                h.HizmetId = Convert.ToInt32(dr["HizmetId"]); // Hizmet ID'sini alır
                h.HizmetAdi = dr["HizmetAdi"].ToString(); // Hizmet adını alır
                h.Ucret = Convert.ToDecimal(dr["Ucret"]); // Hizmet ücretini alır
                h.SureDakika = Convert.ToInt32(dr["SureDakika"]); // Hizmet süresini (dakika) alır
                liste.Add(h); // Hizmeti listeye ekler
            }
            baglanti.Close(); // Bağlantıyı kapatır
            return liste; // Hizmet listesini geri döndürür
        }

        public bool Ekle(Hizmet h)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            string sql = "INSERT INTO Hizmetler (HizmetAdi, Ucret, SureDakika) VALUES (@HizmetAdi, @Ucret, @SureDakika)"; // Hizmet ekleme sorgusu
            MySqlCommand komut = new MySqlCommand(sql, baglanti); // SQL komutunu oluşturur
            komut.Parameters.AddWithValue("@HizmetAdi", h.HizmetAdi); // Hizmet adı parametresi
            komut.Parameters.AddWithValue("@Ucret", h.Ucret); // Ücret parametresi
            komut.Parameters.AddWithValue("@SureDakika", h.SureDakika); // Süre parametresi
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Eklendiyse true döner
        }

        public bool Guncelle(Hizmet h)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            string sql = "UPDATE Hizmetler SET HizmetAdi=@HizmetAdi, Ucret=@Ucret, SureDakika=@SureDakika WHERE HizmetId=@HizmetId"; // Hizmet güncelleme sorgusu
            MySqlCommand komut = new MySqlCommand(sql, baglanti); // SQL komutunu oluşturur
            komut.Parameters.AddWithValue("@HizmetId", h.HizmetId); // Güncellenecek hizmet ID'si
            komut.Parameters.AddWithValue("@HizmetAdi", h.HizmetAdi); // Yeni hizmet adı
            komut.Parameters.AddWithValue("@Ucret", h.Ucret); // Yeni ücret
            komut.Parameters.AddWithValue("@SureDakika", h.SureDakika); // Yeni süre
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Güncellendiyse true döner
        }

        public bool Sil(int id)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            MySqlCommand komut = new MySqlCommand("DELETE FROM Hizmetler WHERE HizmetId=@id", baglanti); // Hizmet silme sorgusu
            komut.Parameters.AddWithValue("@id", id); // Silinecek hizmet ID'si
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Silindiyse true döner
        }
    }

    public class RandevuRepository
    {
        public List<Randevu> TumunuGetir()
        {
            List<Randevu> liste = new List<Randevu>(); // Randevuları tutacak liste
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            string sql = @"SELECT r.*, m.AdSoyad AS MusteriAdSoyad, h.HizmetAdi
                           FROM Randevular r
                           INNER JOIN Musteriler m ON r.MusteriId = m.MusteriId
                           INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId
                           ORDER BY r.RandevuTarihi DESC"; // Müşteri ve hizmet adıyla randevuları çeken JOIN sorgusu
            MySqlCommand komut = new MySqlCommand(sql, baglanti); // SQL komutunu oluşturur
            MySqlDataReader dr = komut.ExecuteReader(); // Kayıtları okumaya başlar
            while (dr.Read()) // Her randevu satırını okur
            {
                Randevu r = new Randevu(); // Yeni randevu nesnesi oluşturur
                r.RandevuId = Convert.ToInt32(dr["RandevuId"]); // Randevu ID'sini alır
                r.MusteriId = Convert.ToInt32(dr["MusteriId"]); // Müşteri ID'sini alır
                r.HizmetId = Convert.ToInt32(dr["HizmetId"]); // Hizmet ID'sini alır
                r.RandevuTarihi = Convert.ToDateTime(dr["RandevuTarihi"]); // Randevu tarihini alır
                r.Durum = dr["Durum"].ToString(); // Randevu durumunu alır
                r.MusteriAdSoyad = dr["MusteriAdSoyad"].ToString(); // Birleşen müşteri adını alır
                r.HizmetAdi = dr["HizmetAdi"].ToString(); // Birleşen hizmet adını alır
                liste.Add(r); // Randevuyu listeye ekler
            }
            baglanti.Close(); // Bağlantıyı kapatır
            return liste; // Randevu listesini geri döndürür
        }

        public bool Ekle(Randevu r)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            string sql = "INSERT INTO Randevular (MusteriId, HizmetId, RandevuTarihi, Durum) VALUES (@MusteriId, @HizmetId, @RandevuTarihi, @Durum)"; // Randevu ekleme sorgusu
            MySqlCommand komut = new MySqlCommand(sql, baglanti); // SQL komutunu oluşturur
            komut.Parameters.AddWithValue("@MusteriId", r.MusteriId); // Müşteri ID parametresi
            komut.Parameters.AddWithValue("@HizmetId", r.HizmetId); // Hizmet ID parametresi
            komut.Parameters.AddWithValue("@RandevuTarihi", r.RandevuTarihi); // Randevu tarihi parametresi
            komut.Parameters.AddWithValue("@Durum", string.IsNullOrWhiteSpace(r.Durum) ? "Bekliyor" : r.Durum); // Durum boşsa Bekliyor yapar
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Eklendiyse true döner
        }

        public bool Guncelle(Randevu r)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            string sql = "UPDATE Randevular SET MusteriId=@MusteriId, HizmetId=@HizmetId, RandevuTarihi=@RandevuTarihi, Durum=@Durum WHERE RandevuId=@RandevuId"; // Randevu güncelleme sorgusu
            MySqlCommand komut = new MySqlCommand(sql, baglanti); // SQL komutunu oluşturur
            komut.Parameters.AddWithValue("@RandevuId", r.RandevuId); // Güncellenecek randevu ID'si
            komut.Parameters.AddWithValue("@MusteriId", r.MusteriId); // Yeni müşteri ID
            komut.Parameters.AddWithValue("@HizmetId", r.HizmetId); // Yeni hizmet ID
            komut.Parameters.AddWithValue("@RandevuTarihi", r.RandevuTarihi); // Yeni randevu tarihi
            komut.Parameters.AddWithValue("@Durum", r.Durum); // Yeni randevu durumu
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Güncellendiyse true döner
        }

        public bool Sil(int id)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiGetir(); // Bağlantı nesnesini alır
            baglanti.Open(); // Veritabanı bağlantısını açar
            MySqlCommand komut = new MySqlCommand("DELETE FROM Randevular WHERE RandevuId=@id", baglanti); // Randevu silme sorgusu
            komut.Parameters.AddWithValue("@id", id); // Silinecek randevu ID'si
            int adet = komut.ExecuteNonQuery(); // Etkilenen satır sayısını döndürür
            baglanti.Close(); // Bağlantıyı kapatır
            return adet > 0; // Silindiyse true döner
        }
    }
}