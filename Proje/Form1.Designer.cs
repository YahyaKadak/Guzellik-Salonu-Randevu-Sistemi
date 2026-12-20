// System ad alanını kullanır.
using System;
// System.Drawing ad alanını kullanır.
using System.Drawing;
// System.Windows.Forms ad alanını kullanır.
using System.Windows.Forms;

// Sınıfların ad alanını belirler.
namespace Proje
{
    // form 1 sınıfını tanımlar.
    partial class Form1
    {
        // components alanını tanımlar.
        private System.ComponentModel.IContainer components = null;

        // menü paneli alanını tanımlar.
        private Panel pnlMenu;
        // içerik paneli alanını tanımlar.
        private Panel pnlIcerik;
        // müşteriler paneli alanını tanımlar.
        private Panel pnlMusteriler;
        // hizmetler paneli alanını tanımlar.
        private Panel pnlHizmetler;
        // randevular paneli alanını tanımlar.
        private Panel pnlRandevular;

        // menü müşteri düğmesi alanını tanımlar.
        private Button btnMenuMusteri;
        // menü hizmet düğmesi alanını tanımlar.
        private Button btnMenuHizmet;
        // menü randevu düğmesi alanını tanımlar.
        private Button btnMenuRandevu;

        // müşteri başlık etiketi alanını tanımlar.
        private Label lblMusteriBaslik;
        // müşteri ad etiketi alanını tanımlar.
        private Label lblMusteriAd;
        // telefon etiketi alanını tanımlar.
        private Label lblTelefon;
        // müşteri ad metin alanı alanını tanımlar.
        private TextBox txtMusteriAd;
        // telefon metin alanı alanını tanımlar.
        private TextBox txtTelefon;
        // müşteri ekleme düğmesi alanını tanımlar.
        private Button btnMusteriEkle;
        // müşteri güncelleme düğmesi alanını tanımlar.
        private Button btnMusteriGuncelle;
        // müşteri silme düğmesi alanını tanımlar.
        private Button btnMusteriSil;
        // müşteriler tablo alanını tanımlar.
        private DataGridView dgvMusteriler;

        // hizmet başlık etiketi alanını tanımlar.
        private Label lblHizmetBaslik;
        // hizmet adı etiketi alanını tanımlar.
        private Label lblHizmetAdi;
        // ücret etiketi alanını tanımlar.
        private Label lblUcret;
        // süre etiketi alanını tanımlar.
        private Label lblSure;
        // hizmet adı metin alanı alanını tanımlar.
        private TextBox txtHizmetAdi;
        // ücret metin alanı alanını tanımlar.
        private TextBox txtUcret;
        // süre metin alanı alanını tanımlar.
        private TextBox txtSure;
        // hizmet ekleme düğmesi alanını tanımlar.
        private Button btnHizmetEkle;
        // hizmet güncelleme düğmesi alanını tanımlar.
        private Button btnHizmetGuncelle;
        // hizmet silme düğmesi alanını tanımlar.
        private Button btnHizmetSil;
        // hizmetler tablo alanını tanımlar.
        private DataGridView dgvHizmetler;

        // randevu başlık etiketi alanını tanımlar.
        private Label lblRandevuBaslik;
        // randevu müşteri etiketi alanını tanımlar.
        private Label lblRandevuMusteri;
        // randevu hizmet etiketi alanını tanımlar.
        private Label lblRandevuHizmet;
        // randevu tarih etiketi alanını tanımlar.
        private Label lblRandevuTarih;
        // randevu durum etiketi alanını tanımlar.
        private Label lblRandevuDurum;
        // müşteri seçim kutusu alanını tanımlar.
        private ComboBox cmbMusteri;
        // hizmet seçim kutusu alanını tanımlar.
        private ComboBox cmbHizmet;
        // randevu tarih tarih alanı alanını tanımlar.
        private DateTimePicker dtpRandevuTarihi;
        // durum seçim kutusu alanını tanımlar.
        private ComboBox cmbDurum;
        // randevu ekleme düğmesi alanını tanımlar.
        private Button btnRandevuEkle;
        // randevu güncelleme düğmesi alanını tanımlar.
        private Button btnRandevuGuncelle;
        // randevu silme düğmesi alanını tanımlar.
        private Button btnRandevuSil;
        // randevular tablo alanını tanımlar.
        private DataGridView dgvRandevular;

        // dispose işlemini tanımlar.
        protected override void Dispose(bool disposing)
        {
            // Gerekli değerin boş olup olmadığını kontrol eder.
            if (disposing && (components != null))
            {
                // Kaynağı serbest bırakır.
                components.Dispose();
            }
            // Kaynağı serbest bırakır.
            base.Dispose(disposing);
        }

        // Form bileşenlerini oluşturur.
        private void InitializeComponent()
        {
            // menü paneli bileşenini oluşturur.
            this.pnlMenu = new System.Windows.Forms.Panel();
            // menü randevu düğmesi bileşenini oluşturur.
            this.btnMenuRandevu = new System.Windows.Forms.Button();
            // menü hizmet düğmesi bileşenini oluşturur.
            this.btnMenuHizmet = new System.Windows.Forms.Button();
            // menü müşteri düğmesi bileşenini oluşturur.
            this.btnMenuMusteri = new System.Windows.Forms.Button();
            // içerik paneli bileşenini oluşturur.
            this.pnlIcerik = new System.Windows.Forms.Panel();
            // müşteriler paneli bileşenini oluşturur.
            this.pnlMusteriler = new System.Windows.Forms.Panel();
            // müşteri başlık etiketi bileşenini oluşturur.
            this.lblMusteriBaslik = new System.Windows.Forms.Label();
            // müşteri ad etiketi bileşenini oluşturur.
            this.lblMusteriAd = new System.Windows.Forms.Label();
            // müşteri ad metin alanı bileşenini oluşturur.
            this.txtMusteriAd = new System.Windows.Forms.TextBox();
            // telefon etiketi bileşenini oluşturur.
            this.lblTelefon = new System.Windows.Forms.Label();
            // telefon metin alanı bileşenini oluşturur.
            this.txtTelefon = new System.Windows.Forms.TextBox();
            // müşteri ekleme düğmesi bileşenini oluşturur.
            this.btnMusteriEkle = new System.Windows.Forms.Button();
            // müşteri güncelleme düğmesi bileşenini oluşturur.
            this.btnMusteriGuncelle = new System.Windows.Forms.Button();
            // müşteri silme düğmesi bileşenini oluşturur.
            this.btnMusteriSil = new System.Windows.Forms.Button();
            // müşteriler tablo bileşenini oluşturur.
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            // hizmetler paneli bileşenini oluşturur.
            this.pnlHizmetler = new System.Windows.Forms.Panel();
            // hizmet başlık etiketi bileşenini oluşturur.
            this.lblHizmetBaslik = new System.Windows.Forms.Label();
            // hizmet adı etiketi bileşenini oluşturur.
            this.lblHizmetAdi = new System.Windows.Forms.Label();
            // hizmet adı metin alanı bileşenini oluşturur.
            this.txtHizmetAdi = new System.Windows.Forms.TextBox();
            // ücret etiketi bileşenini oluşturur.
            this.lblUcret = new System.Windows.Forms.Label();
            // ücret metin alanı bileşenini oluşturur.
            this.txtUcret = new System.Windows.Forms.TextBox();
            // süre etiketi bileşenini oluşturur.
            this.lblSure = new System.Windows.Forms.Label();
            // süre metin alanı bileşenini oluşturur.
            this.txtSure = new System.Windows.Forms.TextBox();
            // hizmet ekleme düğmesi bileşenini oluşturur.
            this.btnHizmetEkle = new System.Windows.Forms.Button();
            // hizmet güncelleme düğmesi bileşenini oluşturur.
            this.btnHizmetGuncelle = new System.Windows.Forms.Button();
            // hizmet silme düğmesi bileşenini oluşturur.
            this.btnHizmetSil = new System.Windows.Forms.Button();
            // hizmetler tablo bileşenini oluşturur.
            this.dgvHizmetler = new System.Windows.Forms.DataGridView();
            // randevular paneli bileşenini oluşturur.
            this.pnlRandevular = new System.Windows.Forms.Panel();
            // randevu başlık etiketi bileşenini oluşturur.
            this.lblRandevuBaslik = new System.Windows.Forms.Label();
            // randevu müşteri etiketi bileşenini oluşturur.
            this.lblRandevuMusteri = new System.Windows.Forms.Label();
            // müşteri seçim kutusu bileşenini oluşturur.
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            // randevu hizmet etiketi bileşenini oluşturur.
            this.lblRandevuHizmet = new System.Windows.Forms.Label();
            // hizmet seçim kutusu bileşenini oluşturur.
            this.cmbHizmet = new System.Windows.Forms.ComboBox();
            // randevu tarih etiketi bileşenini oluşturur.
            this.lblRandevuTarih = new System.Windows.Forms.Label();
            // randevu tarih tarih alanı bileşenini oluşturur.
            this.dtpRandevuTarihi = new System.Windows.Forms.DateTimePicker();
            // randevu durum etiketi bileşenini oluşturur.
            this.lblRandevuDurum = new System.Windows.Forms.Label();
            // durum seçim kutusu bileşenini oluşturur.
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            // randevu ekleme düğmesi bileşenini oluşturur.
            this.btnRandevuEkle = new System.Windows.Forms.Button();
            // randevu güncelleme düğmesi bileşenini oluşturur.
            this.btnRandevuGuncelle = new System.Windows.Forms.Button();
            // randevu silme düğmesi bileşenini oluşturur.
            this.btnRandevuSil = new System.Windows.Forms.Button();
            // randevular tablo bileşenini oluşturur.
            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            // Yerleşim güncellemelerini geçici olarak durdurur.
            this.pnlMenu.SuspendLayout();
            // Yerleşim güncellemelerini geçici olarak durdurur.
            this.pnlIcerik.SuspendLayout();
            // Yerleşim güncellemelerini geçici olarak durdurur.
            this.pnlMusteriler.SuspendLayout();
            // İlgili işlemin devamını belirtir.
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            // Yerleşim güncellemelerini geçici olarak durdurur.
            this.pnlHizmetler.SuspendLayout();
            // İlgili işlemin devamını belirtir.
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).BeginInit();
            // Yerleşim güncellemelerini geçici olarak durdurur.
            this.pnlRandevular.SuspendLayout();
            // İlgili işlemin devamını belirtir.
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            // Yerleşim güncellemelerini geçici olarak durdurur.
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            // menü randevu düğmesi öğesini menü paneli içine ekler.
            this.pnlMenu.Controls.Add(this.btnMenuRandevu);
            // menü hizmet düğmesi öğesini menü paneli içine ekler.
            this.pnlMenu.Controls.Add(this.btnMenuHizmet);
            // menü müşteri düğmesi öğesini menü paneli içine ekler.
            this.pnlMenu.Controls.Add(this.btnMenuMusteri);
            // menü paneli yerleşimini ayarlar.
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            // menü paneli konumunu ayarlar.
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            // menü paneli adını ayarlar.
            this.pnlMenu.Name = "pnlMenu";
            // menü paneli boyutunu ayarlar.
            this.pnlMenu.Size = new System.Drawing.Size(217, 640);
            // menü paneli sekme sırasını ayarlar.
            this.pnlMenu.TabIndex = 1;
            // 
            // btnMenuRandevu
            // 
            // menü randevu düğmesi konumunu ayarlar.
            this.btnMenuRandevu.Location = new System.Drawing.Point(17, 160);
            // menü randevu düğmesi adını ayarlar.
            this.btnMenuRandevu.Name = "btnMenuRandevu";
            // menü randevu düğmesi boyutunu ayarlar.
            this.btnMenuRandevu.Size = new System.Drawing.Size(183, 45);
            // menü randevu düğmesi sekme sırasını ayarlar.
            this.btnMenuRandevu.TabIndex = 0;
            // menü randevu düğmesi görünen metnini ayarlar.
            this.btnMenuRandevu.Text = "Randevular";
            // menü randevu düğmesi için click olayını bağlar.
            this.btnMenuRandevu.Click += new System.EventHandler(this.btnMenuRandevu_Click);
            // 
            // btnMenuHizmet
            // 
            // menü hizmet düğmesi konumunu ayarlar.
            this.btnMenuHizmet.Location = new System.Drawing.Point(17, 101);
            // menü hizmet düğmesi adını ayarlar.
            this.btnMenuHizmet.Name = "btnMenuHizmet";
            // menü hizmet düğmesi boyutunu ayarlar.
            this.btnMenuHizmet.Size = new System.Drawing.Size(183, 45);
            // menü hizmet düğmesi sekme sırasını ayarlar.
            this.btnMenuHizmet.TabIndex = 1;
            // menü hizmet düğmesi görünen metnini ayarlar.
            this.btnMenuHizmet.Text = "Hizmetler";
            // menü hizmet düğmesi için click olayını bağlar.
            this.btnMenuHizmet.Click += new System.EventHandler(this.btnMenuHizmet_Click);
            // 
            // btnMenuMusteri
            // 
            // menü müşteri düğmesi konumunu ayarlar.
            this.btnMenuMusteri.Location = new System.Drawing.Point(17, 43);
            // menü müşteri düğmesi adını ayarlar.
            this.btnMenuMusteri.Name = "btnMenuMusteri";
            // menü müşteri düğmesi boyutunu ayarlar.
            this.btnMenuMusteri.Size = new System.Drawing.Size(183, 45);
            // menü müşteri düğmesi sekme sırasını ayarlar.
            this.btnMenuMusteri.TabIndex = 2;
            // menü müşteri düğmesi görünen metnini ayarlar.
            this.btnMenuMusteri.Text = "Müşteriler";
            // menü müşteri düğmesi için click olayını bağlar.
            this.btnMenuMusteri.Click += new System.EventHandler(this.btnMenuMusteri_Click);
            // 
            // pnlIcerik
            // 
            // müşteriler paneli öğesini içerik paneli içine ekler.
            this.pnlIcerik.Controls.Add(this.pnlMusteriler);
            // hizmetler paneli öğesini içerik paneli içine ekler.
            this.pnlIcerik.Controls.Add(this.pnlHizmetler);
            // randevular paneli öğesini içerik paneli içine ekler.
            this.pnlIcerik.Controls.Add(this.pnlRandevular);
            // içerik paneli yerleşimini ayarlar.
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            // içerik paneli konumunu ayarlar.
            this.pnlIcerik.Location = new System.Drawing.Point(217, 0);
            // içerik paneli adını ayarlar.
            this.pnlIcerik.Name = "pnlIcerik";
            // içerik paneli boyutunu ayarlar.
            this.pnlIcerik.Size = new System.Drawing.Size(903, 640);
            // içerik paneli sekme sırasını ayarlar.
            this.pnlIcerik.TabIndex = 0;
            // 
            // pnlMusteriler
            // 
            // müşteri başlık etiketi öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.lblMusteriBaslik);
            // müşteri ad etiketi öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.lblMusteriAd);
            // müşteri ad metin alanı öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.txtMusteriAd);
            // telefon etiketi öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.lblTelefon);
            // telefon metin alanı öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.txtTelefon);
            // müşteri ekleme düğmesi öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.btnMusteriEkle);
            // müşteri güncelleme düğmesi öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.btnMusteriGuncelle);
            // müşteri silme düğmesi öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.btnMusteriSil);
            // müşteriler tablo öğesini müşteriler paneli içine ekler.
            this.pnlMusteriler.Controls.Add(this.dgvMusteriler);
            // müşteriler paneli yerleşimini ayarlar.
            this.pnlMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            // müşteriler paneli konumunu ayarlar.
            this.pnlMusteriler.Location = new System.Drawing.Point(0, 0);
            // müşteriler paneli adını ayarlar.
            this.pnlMusteriler.Name = "pnlMusteriler";
            // müşteriler paneli boyutunu ayarlar.
            this.pnlMusteriler.Size = new System.Drawing.Size(903, 640);
            // müşteriler paneli sekme sırasını ayarlar.
            this.pnlMusteriler.TabIndex = 0;
            // müşteriler paneli için paint olayını bağlar.
            this.pnlMusteriler.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMusteriler_Paint);
            // 
            // lblMusteriBaslik
            // 
            // müşteri başlık etiketi otomatik boyutunu ayarlar.
            this.lblMusteriBaslik.AutoSize = true;
            // müşteri başlık etiketi yazı tipini ayarlar.
            this.lblMusteriBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // müşteri başlık etiketi konumunu ayarlar.
            this.lblMusteriBaslik.Location = new System.Drawing.Point(29, 21);
            // müşteri başlık etiketi adını ayarlar.
            this.lblMusteriBaslik.Name = "lblMusteriBaslik";
            // müşteri başlık etiketi boyutunu ayarlar.
            this.lblMusteriBaslik.Size = new System.Drawing.Size(210, 32);
            // müşteri başlık etiketi sekme sırasını ayarlar.
            this.lblMusteriBaslik.TabIndex = 0;
            // müşteri başlık etiketi görünen metnini ayarlar.
            this.lblMusteriBaslik.Text = "Müşteri Yönetimi";
            // 
            // lblMusteriAd
            // 
            // müşteri ad etiketi otomatik boyutunu ayarlar.
            this.lblMusteriAd.AutoSize = true;
            // müşteri ad etiketi konumunu ayarlar.
            this.lblMusteriAd.Location = new System.Drawing.Point(29, 75);
            // müşteri ad etiketi adını ayarlar.
            this.lblMusteriAd.Name = "lblMusteriAd";
            // müşteri ad etiketi boyutunu ayarlar.
            this.lblMusteriAd.Size = new System.Drawing.Size(67, 16);
            // müşteri ad etiketi sekme sırasını ayarlar.
            this.lblMusteriAd.TabIndex = 1;
            // müşteri ad etiketi görünen metnini ayarlar.
            this.lblMusteriAd.Text = "Ad Soyad";
            // 
            // txtMusteriAd
            // 
            // müşteri ad metin alanı konumunu ayarlar.
            this.txtMusteriAd.Location = new System.Drawing.Point(29, 98);
            // müşteri ad metin alanı adını ayarlar.
            this.txtMusteriAd.Name = "txtMusteriAd";
            // müşteri ad metin alanı boyutunu ayarlar.
            this.txtMusteriAd.Size = new System.Drawing.Size(274, 22);
            // müşteri ad metin alanı sekme sırasını ayarlar.
            this.txtMusteriAd.TabIndex = 2;
            // 
            // lblTelefon
            // 
            // telefon etiketi otomatik boyutunu ayarlar.
            this.lblTelefon.AutoSize = true;
            // telefon etiketi konumunu ayarlar.
            this.lblTelefon.Location = new System.Drawing.Point(331, 75);
            // telefon etiketi adını ayarlar.
            this.lblTelefon.Name = "lblTelefon";
            // telefon etiketi boyutunu ayarlar.
            this.lblTelefon.Size = new System.Drawing.Size(53, 16);
            // telefon etiketi sekme sırasını ayarlar.
            this.lblTelefon.TabIndex = 3;
            // telefon etiketi görünen metnini ayarlar.
            this.lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            // telefon metin alanı konumunu ayarlar.
            this.txtTelefon.Location = new System.Drawing.Point(331, 98);
            // telefon metin alanı adını ayarlar.
            this.txtTelefon.Name = "txtTelefon";
            // telefon metin alanı boyutunu ayarlar.
            this.txtTelefon.Size = new System.Drawing.Size(228, 22);
            // telefon metin alanı sekme sırasını ayarlar.
            this.txtTelefon.TabIndex = 4;
            // 
            // btnMusteriEkle
            // 
            // müşteri ekleme düğmesi konumunu ayarlar.
            this.btnMusteriEkle.Location = new System.Drawing.Point(29, 144);
            // müşteri ekleme düğmesi adını ayarlar.
            this.btnMusteriEkle.Name = "btnMusteriEkle";
            // müşteri ekleme düğmesi boyutunu ayarlar.
            this.btnMusteriEkle.Size = new System.Drawing.Size(120, 36);
            // müşteri ekleme düğmesi sekme sırasını ayarlar.
            this.btnMusteriEkle.TabIndex = 5;
            // müşteri ekleme düğmesi görünen metnini ayarlar.
            this.btnMusteriEkle.Text = "Ekle";
            // müşteri ekleme düğmesi için click olayını bağlar.
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);
            // 
            // btnMusteriGuncelle
            // 
            // müşteri güncelleme düğmesi konumunu ayarlar.
            this.btnMusteriGuncelle.Location = new System.Drawing.Point(160, 144);
            // müşteri güncelleme düğmesi adını ayarlar.
            this.btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            // müşteri güncelleme düğmesi boyutunu ayarlar.
            this.btnMusteriGuncelle.Size = new System.Drawing.Size(120, 36);
            // müşteri güncelleme düğmesi sekme sırasını ayarlar.
            this.btnMusteriGuncelle.TabIndex = 6;
            // müşteri güncelleme düğmesi görünen metnini ayarlar.
            this.btnMusteriGuncelle.Text = "Güncelle";
            // müşteri güncelleme düğmesi için click olayını bağlar.
            this.btnMusteriGuncelle.Click += new System.EventHandler(this.btnMusteriGuncelle_Click);
            // 
            // btnMusteriSil
            // 
            // müşteri silme düğmesi konumunu ayarlar.
            this.btnMusteriSil.Location = new System.Drawing.Point(291, 144);
            // müşteri silme düğmesi adını ayarlar.
            this.btnMusteriSil.Name = "btnMusteriSil";
            // müşteri silme düğmesi boyutunu ayarlar.
            this.btnMusteriSil.Size = new System.Drawing.Size(120, 36);
            // müşteri silme düğmesi sekme sırasını ayarlar.
            this.btnMusteriSil.TabIndex = 7;
            // müşteri silme düğmesi görünen metnini ayarlar.
            this.btnMusteriSil.Text = "Sil";
            // müşteri silme düğmesi için click olayını bağlar.
            this.btnMusteriSil.Click += new System.EventHandler(this.btnMusteriSil_Click);
            // 
            // dgvMusteriler
            // 
            // müşteriler tablo kenarlara bağlanmasını ayarlar.
            this.dgvMusteriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            // İlgili işlemin devamını belirtir.
            | System.Windows.Forms.AnchorStyles.Left) 
            // İlgili işlemin devamını belirtir.
            | System.Windows.Forms.AnchorStyles.Right)));
            // müşteriler tablo başlık yüksekliğini ayarlar.
            this.dgvMusteriler.ColumnHeadersHeight = 29;
            // müşteriler tablo konumunu ayarlar.
            this.dgvMusteriler.Location = new System.Drawing.Point(29, 203);
            // müşteriler tablo adını ayarlar.
            this.dgvMusteriler.Name = "dgvMusteriler";
            // müşteriler tablo satır başlığı genişliğini ayarlar.
            this.dgvMusteriler.RowHeadersWidth = 51;
            // müşteriler tablo boyutunu ayarlar.
            this.dgvMusteriler.Size = new System.Drawing.Size(1520, 928);
            // müşteriler tablo sekme sırasını ayarlar.
            this.dgvMusteriler.TabIndex = 8;
            // müşteriler tablo için cell click olayını bağlar.
            this.dgvMusteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMusteriler_CellClick);
            // 
            // pnlHizmetler
            // 
            // hizmet başlık etiketi öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.lblHizmetBaslik);
            // hizmet adı etiketi öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.lblHizmetAdi);
            // hizmet adı metin alanı öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.txtHizmetAdi);
            // ücret etiketi öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.lblUcret);
            // ücret metin alanı öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.txtUcret);
            // süre etiketi öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.lblSure);
            // süre metin alanı öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.txtSure);
            // hizmet ekleme düğmesi öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.btnHizmetEkle);
            // hizmet güncelleme düğmesi öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.btnHizmetGuncelle);
            // hizmet silme düğmesi öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.btnHizmetSil);
            // hizmetler tablo öğesini hizmetler paneli içine ekler.
            this.pnlHizmetler.Controls.Add(this.dgvHizmetler);
            // hizmetler paneli yerleşimini ayarlar.
            this.pnlHizmetler.Dock = System.Windows.Forms.DockStyle.Fill;
            // hizmetler paneli konumunu ayarlar.
            this.pnlHizmetler.Location = new System.Drawing.Point(0, 0);
            // hizmetler paneli adını ayarlar.
            this.pnlHizmetler.Name = "pnlHizmetler";
            // hizmetler paneli boyutunu ayarlar.
            this.pnlHizmetler.Size = new System.Drawing.Size(903, 640);
            // hizmetler paneli sekme sırasını ayarlar.
            this.pnlHizmetler.TabIndex = 1;
            // 
            // lblHizmetBaslik
            // 
            // hizmet başlık etiketi otomatik boyutunu ayarlar.
            this.lblHizmetBaslik.AutoSize = true;
            // hizmet başlık etiketi yazı tipini ayarlar.
            this.lblHizmetBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // hizmet başlık etiketi konumunu ayarlar.
            this.lblHizmetBaslik.Location = new System.Drawing.Point(29, 21);
            // hizmet başlık etiketi adını ayarlar.
            this.lblHizmetBaslik.Name = "lblHizmetBaslik";
            // hizmet başlık etiketi boyutunu ayarlar.
            this.lblHizmetBaslik.Size = new System.Drawing.Size(239, 32);
            // hizmet başlık etiketi sekme sırasını ayarlar.
            this.lblHizmetBaslik.TabIndex = 0;
            // hizmet başlık etiketi görünen metnini ayarlar.
            this.lblHizmetBaslik.Text = "Hizmetler & Bakımlar";
            // 
            // lblHizmetAdi
            // 
            // hizmet adı etiketi otomatik boyutunu ayarlar.
            this.lblHizmetAdi.AutoSize = true;
            // hizmet adı etiketi konumunu ayarlar.
            this.lblHizmetAdi.Location = new System.Drawing.Point(29, 75);
            // hizmet adı etiketi adını ayarlar.
            this.lblHizmetAdi.Name = "lblHizmetAdi";
            // hizmet adı etiketi boyutunu ayarlar.
            this.lblHizmetAdi.Size = new System.Drawing.Size(71, 16);
            // hizmet adı etiketi sekme sırasını ayarlar.
            this.lblHizmetAdi.TabIndex = 1;
            // hizmet adı etiketi görünen metnini ayarlar.
            this.lblHizmetAdi.Text = "Hizmet Adı";
            // 
            // txtHizmetAdi
            // 
            // hizmet adı metin alanı konumunu ayarlar.
            this.txtHizmetAdi.Location = new System.Drawing.Point(29, 98);
            // hizmet adı metin alanı adını ayarlar.
            this.txtHizmetAdi.Name = "txtHizmetAdi";
            // hizmet adı metin alanı boyutunu ayarlar.
            this.txtHizmetAdi.Size = new System.Drawing.Size(251, 22);
            // hizmet adı metin alanı sekme sırasını ayarlar.
            this.txtHizmetAdi.TabIndex = 2;
            // 
            // lblUcret
            // 
            // ücret etiketi otomatik boyutunu ayarlar.
            this.lblUcret.AutoSize = true;
            // ücret etiketi konumunu ayarlar.
            this.lblUcret.Location = new System.Drawing.Point(303, 75);
            // ücret etiketi adını ayarlar.
            this.lblUcret.Name = "lblUcret";
            // ücret etiketi boyutunu ayarlar.
            this.lblUcret.Size = new System.Drawing.Size(66, 16);
            // ücret etiketi sekme sırasını ayarlar.
            this.lblUcret.TabIndex = 3;
            // ücret etiketi görünen metnini ayarlar.
            this.lblUcret.Text = "Ücret (TL)";
            // 
            // txtUcret
            // 
            // ücret metin alanı konumunu ayarlar.
            this.txtUcret.Location = new System.Drawing.Point(303, 98);
            // ücret metin alanı adını ayarlar.
            this.txtUcret.Name = "txtUcret";
            // ücret metin alanı boyutunu ayarlar.
            this.txtUcret.Size = new System.Drawing.Size(137, 22);
            // ücret metin alanı sekme sırasını ayarlar.
            this.txtUcret.TabIndex = 4;
            // 
            // lblSure
            // 
            // süre etiketi otomatik boyutunu ayarlar.
            this.lblSure.AutoSize = true;
            // süre etiketi konumunu ayarlar.
            this.lblSure.Location = new System.Drawing.Point(463, 75);
            // süre etiketi adını ayarlar.
            this.lblSure.Name = "lblSure";
            // süre etiketi boyutunu ayarlar.
            this.lblSure.Size = new System.Drawing.Size(63, 16);
            // süre etiketi sekme sırasını ayarlar.
            this.lblSure.TabIndex = 5;
            // süre etiketi görünen metnini ayarlar.
            this.lblSure.Text = "Süre (Dk)";
            // 
            // txtSure
            // 
            // süre metin alanı konumunu ayarlar.
            this.txtSure.Location = new System.Drawing.Point(463, 98);
            // süre metin alanı adını ayarlar.
            this.txtSure.Name = "txtSure";
            // süre metin alanı boyutunu ayarlar.
            this.txtSure.Size = new System.Drawing.Size(125, 22);
            // süre metin alanı sekme sırasını ayarlar.
            this.txtSure.TabIndex = 6;
            // 
            // btnHizmetEkle
            // 
            // hizmet ekleme düğmesi konumunu ayarlar.
            this.btnHizmetEkle.Location = new System.Drawing.Point(29, 144);
            // hizmet ekleme düğmesi adını ayarlar.
            this.btnHizmetEkle.Name = "btnHizmetEkle";
            // hizmet ekleme düğmesi boyutunu ayarlar.
            this.btnHizmetEkle.Size = new System.Drawing.Size(120, 36);
            // hizmet ekleme düğmesi sekme sırasını ayarlar.
            this.btnHizmetEkle.TabIndex = 7;
            // hizmet ekleme düğmesi görünen metnini ayarlar.
            this.btnHizmetEkle.Text = "Ekle";
            // hizmet ekleme düğmesi için click olayını bağlar.
            this.btnHizmetEkle.Click += new System.EventHandler(this.btnHizmetEkle_Click);
            // 
            // btnHizmetGuncelle
            // 
            // hizmet güncelleme düğmesi konumunu ayarlar.
            this.btnHizmetGuncelle.Location = new System.Drawing.Point(160, 144);
            // hizmet güncelleme düğmesi adını ayarlar.
            this.btnHizmetGuncelle.Name = "btnHizmetGuncelle";
            // hizmet güncelleme düğmesi boyutunu ayarlar.
            this.btnHizmetGuncelle.Size = new System.Drawing.Size(120, 36);
            // hizmet güncelleme düğmesi sekme sırasını ayarlar.
            this.btnHizmetGuncelle.TabIndex = 8;
            // hizmet güncelleme düğmesi görünen metnini ayarlar.
            this.btnHizmetGuncelle.Text = "Güncelle";
            // hizmet güncelleme düğmesi için click olayını bağlar.
            this.btnHizmetGuncelle.Click += new System.EventHandler(this.btnHizmetGuncelle_Click);
            // 
            // btnHizmetSil
            // 
            // hizmet silme düğmesi konumunu ayarlar.
            this.btnHizmetSil.Location = new System.Drawing.Point(291, 144);
            // hizmet silme düğmesi adını ayarlar.
            this.btnHizmetSil.Name = "btnHizmetSil";
            // hizmet silme düğmesi boyutunu ayarlar.
            this.btnHizmetSil.Size = new System.Drawing.Size(120, 36);
            // hizmet silme düğmesi sekme sırasını ayarlar.
            this.btnHizmetSil.TabIndex = 9;
            // hizmet silme düğmesi görünen metnini ayarlar.
            this.btnHizmetSil.Text = "Sil";
            // hizmet silme düğmesi için click olayını bağlar.
            this.btnHizmetSil.Click += new System.EventHandler(this.btnHizmetSil_Click);
            // 
            // dgvHizmetler
            // 
            // hizmetler tablo kenarlara bağlanmasını ayarlar.
            this.dgvHizmetler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            // İlgili işlemin devamını belirtir.
            | System.Windows.Forms.AnchorStyles.Left) 
            // İlgili işlemin devamını belirtir.
            | System.Windows.Forms.AnchorStyles.Right)));
            // hizmetler tablo başlık yüksekliğini ayarlar.
            this.dgvHizmetler.ColumnHeadersHeight = 29;
            // hizmetler tablo konumunu ayarlar.
            this.dgvHizmetler.Location = new System.Drawing.Point(29, 203);
            // hizmetler tablo adını ayarlar.
            this.dgvHizmetler.Name = "dgvHizmetler";
            // hizmetler tablo satır başlığı genişliğini ayarlar.
            this.dgvHizmetler.RowHeadersWidth = 51;
            // hizmetler tablo boyutunu ayarlar.
            this.dgvHizmetler.Size = new System.Drawing.Size(1520, 928);
            // hizmetler tablo sekme sırasını ayarlar.
            this.dgvHizmetler.TabIndex = 10;
            // hizmetler tablo için cell click olayını bağlar.
            this.dgvHizmetler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHizmetler_CellClick);
            // 
            // pnlRandevular
            // 
            // randevu başlık etiketi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.lblRandevuBaslik);
            // randevu müşteri etiketi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.lblRandevuMusteri);
            // müşteri seçim kutusu öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.cmbMusteri);
            // randevu hizmet etiketi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.lblRandevuHizmet);
            // hizmet seçim kutusu öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.cmbHizmet);
            // randevu tarih etiketi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.lblRandevuTarih);
            // randevu tarih tarih alanı öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.dtpRandevuTarihi);
            // randevu durum etiketi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.lblRandevuDurum);
            // durum seçim kutusu öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.cmbDurum);
            // randevu ekleme düğmesi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.btnRandevuEkle);
            // randevu güncelleme düğmesi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.btnRandevuGuncelle);
            // randevu silme düğmesi öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.btnRandevuSil);
            // randevular tablo öğesini randevular paneli içine ekler.
            this.pnlRandevular.Controls.Add(this.dgvRandevular);
            // randevular paneli yerleşimini ayarlar.
            this.pnlRandevular.Dock = System.Windows.Forms.DockStyle.Fill;
            // randevular paneli konumunu ayarlar.
            this.pnlRandevular.Location = new System.Drawing.Point(0, 0);
            // randevular paneli adını ayarlar.
            this.pnlRandevular.Name = "pnlRandevular";
            // randevular paneli boyutunu ayarlar.
            this.pnlRandevular.Size = new System.Drawing.Size(903, 640);
            // randevular paneli sekme sırasını ayarlar.
            this.pnlRandevular.TabIndex = 2;
            // 
            // lblRandevuBaslik
            // 
            // randevu başlık etiketi otomatik boyutunu ayarlar.
            this.lblRandevuBaslik.AutoSize = true;
            // randevu başlık etiketi yazı tipini ayarlar.
            this.lblRandevuBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // randevu başlık etiketi konumunu ayarlar.
            this.lblRandevuBaslik.Location = new System.Drawing.Point(29, 21);
            // randevu başlık etiketi adını ayarlar.
            this.lblRandevuBaslik.Name = "lblRandevuBaslik";
            // randevu başlık etiketi boyutunu ayarlar.
            this.lblRandevuBaslik.Size = new System.Drawing.Size(322, 32);
            // randevu başlık etiketi sekme sırasını ayarlar.
            this.lblRandevuBaslik.TabIndex = 0;
            // randevu başlık etiketi görünen metnini ayarlar.
            this.lblRandevuBaslik.Text = "Randevu Takip ve Yönetimi";
            // 
            // lblRandevuMusteri
            // 
            // randevu müşteri etiketi otomatik boyutunu ayarlar.
            this.lblRandevuMusteri.AutoSize = true;
            // randevu müşteri etiketi konumunu ayarlar.
            this.lblRandevuMusteri.Location = new System.Drawing.Point(29, 75);
            // randevu müşteri etiketi adını ayarlar.
            this.lblRandevuMusteri.Name = "lblRandevuMusteri";
            // randevu müşteri etiketi boyutunu ayarlar.
            this.lblRandevuMusteri.Size = new System.Drawing.Size(50, 16);
            // randevu müşteri etiketi sekme sırasını ayarlar.
            this.lblRandevuMusteri.TabIndex = 1;
            // randevu müşteri etiketi görünen metnini ayarlar.
            this.lblRandevuMusteri.Text = "Müşteri";
            // 
            // cmbMusteri
            // 
            // müşteri seçim kutusu seçim biçimini ayarlar.
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // müşteri seçim kutusu konumunu ayarlar.
            this.cmbMusteri.Location = new System.Drawing.Point(29, 98);
            // müşteri seçim kutusu adını ayarlar.
            this.cmbMusteri.Name = "cmbMusteri";
            // müşteri seçim kutusu boyutunu ayarlar.
            this.cmbMusteri.Size = new System.Drawing.Size(239, 24);
            // müşteri seçim kutusu sekme sırasını ayarlar.
            this.cmbMusteri.TabIndex = 2;
            // 
            // lblRandevuHizmet
            // 
            // randevu hizmet etiketi otomatik boyutunu ayarlar.
            this.lblRandevuHizmet.AutoSize = true;
            // randevu hizmet etiketi konumunu ayarlar.
            this.lblRandevuHizmet.Location = new System.Drawing.Point(291, 75);
            // randevu hizmet etiketi adını ayarlar.
            this.lblRandevuHizmet.Name = "lblRandevuHizmet";
            // randevu hizmet etiketi boyutunu ayarlar.
            this.lblRandevuHizmet.Size = new System.Drawing.Size(48, 16);
            // randevu hizmet etiketi sekme sırasını ayarlar.
            this.lblRandevuHizmet.TabIndex = 3;
            // randevu hizmet etiketi görünen metnini ayarlar.
            this.lblRandevuHizmet.Text = "Hizmet";
            // 
            // cmbHizmet
            // 
            // hizmet seçim kutusu seçim biçimini ayarlar.
            this.cmbHizmet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // hizmet seçim kutusu konumunu ayarlar.
            this.cmbHizmet.Location = new System.Drawing.Point(291, 98);
            // hizmet seçim kutusu adını ayarlar.
            this.cmbHizmet.Name = "cmbHizmet";
            // hizmet seçim kutusu boyutunu ayarlar.
            this.cmbHizmet.Size = new System.Drawing.Size(239, 24);
            // hizmet seçim kutusu sekme sırasını ayarlar.
            this.cmbHizmet.TabIndex = 4;
            // 
            // lblRandevuTarih
            // 
            // randevu tarih etiketi otomatik boyutunu ayarlar.
            this.lblRandevuTarih.AutoSize = true;
            // randevu tarih etiketi konumunu ayarlar.
            this.lblRandevuTarih.Location = new System.Drawing.Point(29, 139);
            // randevu tarih etiketi adını ayarlar.
            this.lblRandevuTarih.Name = "lblRandevuTarih";
            // randevu tarih etiketi boyutunu ayarlar.
            this.lblRandevuTarih.Size = new System.Drawing.Size(72, 16);
            // randevu tarih etiketi sekme sırasını ayarlar.
            this.lblRandevuTarih.TabIndex = 5;
            // randevu tarih etiketi görünen metnini ayarlar.
            this.lblRandevuTarih.Text = "Tarih & Saat";
            // 
            // dtpRandevuTarihi
            // 
            // randevu tarih tarih alanı konumunu ayarlar.
            this.dtpRandevuTarihi.Location = new System.Drawing.Point(29, 162);
            // randevu tarih tarih alanı adını ayarlar.
            this.dtpRandevuTarihi.Name = "dtpRandevuTarihi";
            // randevu tarih tarih alanı boyutunu ayarlar.
            this.dtpRandevuTarihi.Size = new System.Drawing.Size(239, 22);
            // randevu tarih tarih alanı sekme sırasını ayarlar.
            this.dtpRandevuTarihi.TabIndex = 6;
            // 
            // lblRandevuDurum
            // 
            // randevu durum etiketi otomatik boyutunu ayarlar.
            this.lblRandevuDurum.AutoSize = true;
            // randevu durum etiketi konumunu ayarlar.
            this.lblRandevuDurum.Location = new System.Drawing.Point(291, 139);
            // randevu durum etiketi adını ayarlar.
            this.lblRandevuDurum.Name = "lblRandevuDurum";
            // randevu durum etiketi boyutunu ayarlar.
            this.lblRandevuDurum.Size = new System.Drawing.Size(46, 16);
            // randevu durum etiketi sekme sırasını ayarlar.
            this.lblRandevuDurum.TabIndex = 7;
            // randevu durum etiketi görünen metnini ayarlar.
            this.lblRandevuDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            // durum seçim kutusu seçim biçimini ayarlar.
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // durum seçim kutusu konumunu ayarlar.
            this.cmbDurum.Location = new System.Drawing.Point(291, 162);
            // durum seçim kutusu adını ayarlar.
            this.cmbDurum.Name = "cmbDurum";
            // durum seçim kutusu boyutunu ayarlar.
            this.cmbDurum.Size = new System.Drawing.Size(239, 24);
            // durum seçim kutusu sekme sırasını ayarlar.
            this.cmbDurum.TabIndex = 8;
            // 
            // btnRandevuEkle
            // 
            // randevu ekleme düğmesi konumunu ayarlar.
            this.btnRandevuEkle.Location = new System.Drawing.Point(29, 208);
            // randevu ekleme düğmesi adını ayarlar.
            this.btnRandevuEkle.Name = "btnRandevuEkle";
            // randevu ekleme düğmesi boyutunu ayarlar.
            this.btnRandevuEkle.Size = new System.Drawing.Size(120, 36);
            // randevu ekleme düğmesi sekme sırasını ayarlar.
            this.btnRandevuEkle.TabIndex = 9;
            // randevu ekleme düğmesi görünen metnini ayarlar.
            this.btnRandevuEkle.Text = "Ekle";
            // randevu ekleme düğmesi için click olayını bağlar.
            this.btnRandevuEkle.Click += new System.EventHandler(this.btnRandevuEkle_Click);
            // 
            // btnRandevuGuncelle
            // 
            // randevu güncelleme düğmesi konumunu ayarlar.
            this.btnRandevuGuncelle.Location = new System.Drawing.Point(160, 208);
            // randevu güncelleme düğmesi adını ayarlar.
            this.btnRandevuGuncelle.Name = "btnRandevuGuncelle";
            // randevu güncelleme düğmesi boyutunu ayarlar.
            this.btnRandevuGuncelle.Size = new System.Drawing.Size(120, 36);
            // randevu güncelleme düğmesi sekme sırasını ayarlar.
            this.btnRandevuGuncelle.TabIndex = 10;
            // randevu güncelleme düğmesi görünen metnini ayarlar.
            this.btnRandevuGuncelle.Text = "Güncelle";
            // randevu güncelleme düğmesi için click olayını bağlar.
            this.btnRandevuGuncelle.Click += new System.EventHandler(this.btnRandevuGuncelle_Click);
            // 
            // btnRandevuSil
            // 
            // randevu silme düğmesi konumunu ayarlar.
            this.btnRandevuSil.Location = new System.Drawing.Point(291, 208);
            // randevu silme düğmesi adını ayarlar.
            this.btnRandevuSil.Name = "btnRandevuSil";
            // randevu silme düğmesi boyutunu ayarlar.
            this.btnRandevuSil.Size = new System.Drawing.Size(120, 36);
            // randevu silme düğmesi sekme sırasını ayarlar.
            this.btnRandevuSil.TabIndex = 11;
            // randevu silme düğmesi görünen metnini ayarlar.
            this.btnRandevuSil.Text = "Sil";
            // randevu silme düğmesi için click olayını bağlar.
            this.btnRandevuSil.Click += new System.EventHandler(this.btnRandevuSil_Click);
            // 
            // dgvRandevular
            // 
            // randevular tablo kenarlara bağlanmasını ayarlar.
            this.dgvRandevular.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            // İlgili işlemin devamını belirtir.
            | System.Windows.Forms.AnchorStyles.Left) 
            // İlgili işlemin devamını belirtir.
            | System.Windows.Forms.AnchorStyles.Right)));
            // randevular tablo başlık yüksekliğini ayarlar.
            this.dgvRandevular.ColumnHeadersHeight = 29;
            // randevular tablo konumunu ayarlar.
            this.dgvRandevular.Location = new System.Drawing.Point(29, 261);
            // randevular tablo adını ayarlar.
            this.dgvRandevular.Name = "dgvRandevular";
            // randevular tablo satır başlığı genişliğini ayarlar.
            this.dgvRandevular.RowHeadersWidth = 51;
            // randevular tablo boyutunu ayarlar.
            this.dgvRandevular.Size = new System.Drawing.Size(1520, 869);
            // randevular tablo sekme sırasını ayarlar.
            this.dgvRandevular.TabIndex = 12;
            // randevular tablo için cell click olayını bağlar.
            this.dgvRandevular.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRandevular_CellClick);
            // 
            // Form1
            // 
            // auto scale dimensions bileşenini oluşturur.
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            // auto scale mode değerini ayarlar.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            // client size bileşenini oluşturur.
            this.ClientSize = new System.Drawing.Size(1120, 640);
            // Öğeyi listeye ekler.
            this.Controls.Add(this.pnlIcerik);
            // Öğeyi listeye ekler.
            this.Controls.Add(this.pnlMenu);
            // name değerini ayarlar.
            this.Name = "Form1";
            // load olayını bağlar.
            this.Load += new System.EventHandler(this.Form1_Load);
            // Yerleşim güncellemelerini sürdürür.
            this.pnlMenu.ResumeLayout(false);
            // Yerleşim güncellemelerini sürdürür.
            this.pnlIcerik.ResumeLayout(false);
            // Yerleşim güncellemelerini sürdürür.
            this.pnlMusteriler.ResumeLayout(false);
            // Bileşenlerin yerleşimini uygular.
            this.pnlMusteriler.PerformLayout();
            // İlgili işlemin devamını belirtir.
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            // Yerleşim güncellemelerini sürdürür.
            this.pnlHizmetler.ResumeLayout(false);
            // Bileşenlerin yerleşimini uygular.
            this.pnlHizmetler.PerformLayout();
            // İlgili işlemin devamını belirtir.
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).EndInit();
            // Yerleşim güncellemelerini sürdürür.
            this.pnlRandevular.ResumeLayout(false);
            // Bileşenlerin yerleşimini uygular.
            this.pnlRandevular.PerformLayout();
            // İlgili işlemin devamını belirtir.
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            // Yerleşim güncellemelerini sürdürür.
            this.ResumeLayout(false);

        }
    }
}