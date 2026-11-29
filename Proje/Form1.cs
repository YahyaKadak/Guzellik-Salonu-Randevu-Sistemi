using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proje
{
    public class DbBaglanti
    {
        private static string baglantiCumlesi = "Server=localhost;Database=GuzellikSalonuDB;Uid=root;Pwd=;"; // MySQL bağlantı cümlesi

        public static MySqlConnection BaglantiGetir()
        {
            return new MySqlConnection(baglantiCumlesi); // Yeni bağlantı nesnesi oluşturur
        }
    }

    public class Musteri
    {
        public int MusteriId { get; set; } // Müşteri ID
        public string AdSoyad { get; set; } // Ad soyad
        public string Telefon { get; set; } // Telefon
        public DateTime KayitTarihi { get; set; } // Kayıt tarihi
    }

    public class Hizmet
    {
        public int HizmetId { get; set; } // Hizmet ID
        public string HizmetAdi { get; set; } // Hizmet adı
        public decimal Ucret { get; set; } // Ücret
        public int SureDakika { get; set; } // Süre (dakika)
    }

    public class Randevu
    {
        public int RandevuId { get; set; } // Randevu ID
        public int MusteriId { get; set; } // Müşteri ID
        public int HizmetId { get; set; } // Hizmet ID
        public DateTime RandevuTarihi { get; set; } // Randevu tarihi
        public string Durum { get; set; } // Durum
        public string MusteriAdSoyad { get; set; } // Müşteri adı
        public string HizmetAdi { get; set; } // Hizmet adı
    }

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // Tasarım bileşenlerini yükler
            Text = "Güzellik Salonu Randevu Sistemi"; // Pencere başlığı
            Width = 800; // Genişlik
            Height = 500; // Yükseklik
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form açıldığında çalışacak kodlar buraya gelecek
        }
    }
}