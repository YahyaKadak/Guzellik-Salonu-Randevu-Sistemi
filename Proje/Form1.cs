using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proje
{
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