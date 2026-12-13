using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlMenu;
        private Panel pnlIcerik;
        private Panel pnlMusteriler;
        private Panel pnlHizmetler;
        private Panel pnlRandevular;

        private Button btnMenuMusteri;
        private Button btnMenuHizmet;
        private Button btnMenuRandevu;

        private Label lblMusteriBaslik;
        private Label lblMusteriAd;
        private Label lblTelefon;
        private TextBox txtMusteriAd;
        private TextBox txtTelefon;
        private Button btnMusteriEkle;
        private Button btnMusteriGuncelle;
        private Button btnMusteriSil;
        private DataGridView dgvMusteriler;

        private Label lblHizmetBaslik;
        private Label lblHizmetAdi;
        private Label lblUcret;
        private Label lblSure;
        private TextBox txtHizmetAdi;
        private TextBox txtUcret;
        private TextBox txtSure;
        private Button btnHizmetEkle;
        private Button btnHizmetGuncelle;
        private Button btnHizmetSil;
        private DataGridView dgvHizmetler;

        private Label lblRandevuBaslik;
        private Label lblRandevuMusteri;
        private Label lblRandevuHizmet;
        private Label lblRandevuTarih;
        private Label lblRandevuDurum;
        private ComboBox cmbMusteri;
        private ComboBox cmbHizmet;
        private DateTimePicker dtpRandevuTarihi;
        private ComboBox cmbDurum;
        private Button btnRandevuEkle;
        private Button btnRandevuGuncelle;
        private Button btnRandevuSil;
        private DataGridView dgvRandevular;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnMenuRandevu = new System.Windows.Forms.Button();
            this.btnMenuHizmet = new System.Windows.Forms.Button();
            this.btnMenuMusteri = new System.Windows.Forms.Button();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlMusteriler = new System.Windows.Forms.Panel();
            this.lblMusteriBaslik = new System.Windows.Forms.Label();
            this.lblMusteriAd = new System.Windows.Forms.Label();
            this.txtMusteriAd = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.btnMusteriEkle = new System.Windows.Forms.Button();
            this.btnMusteriGuncelle = new System.Windows.Forms.Button();
            this.btnMusteriSil = new System.Windows.Forms.Button();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.pnlHizmetler = new System.Windows.Forms.Panel();
            this.lblHizmetBaslik = new System.Windows.Forms.Label();
            this.lblHizmetAdi = new System.Windows.Forms.Label();
            this.txtHizmetAdi = new System.Windows.Forms.TextBox();
            this.lblUcret = new System.Windows.Forms.Label();
            this.txtUcret = new System.Windows.Forms.TextBox();
            this.lblSure = new System.Windows.Forms.Label();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.btnHizmetEkle = new System.Windows.Forms.Button();
            this.btnHizmetGuncelle = new System.Windows.Forms.Button();
            this.btnHizmetSil = new System.Windows.Forms.Button();
            this.dgvHizmetler = new System.Windows.Forms.DataGridView();
            this.pnlRandevular = new System.Windows.Forms.Panel();
            this.lblRandevuBaslik = new System.Windows.Forms.Label();
            this.lblRandevuMusteri = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblRandevuHizmet = new System.Windows.Forms.Label();
            this.cmbHizmet = new System.Windows.Forms.ComboBox();
            this.lblRandevuTarih = new System.Windows.Forms.Label();
            this.dtpRandevuTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblRandevuDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.btnRandevuEkle = new System.Windows.Forms.Button();
            this.btnRandevuGuncelle = new System.Windows.Forms.Button();
            this.btnRandevuSil = new System.Windows.Forms.Button();
            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.pnlMenu.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlMusteriler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.pnlHizmetler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).BeginInit();
            this.pnlRandevular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.Controls.Add(this.btnMenuRandevu);
            this.pnlMenu.Controls.Add(this.btnMenuHizmet);
            this.pnlMenu.Controls.Add(this.btnMenuMusteri);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(217, 640);
            this.pnlMenu.TabIndex = 1;
            // 
            // btnMenuRandevu
            // 
            this.btnMenuRandevu.Location = new System.Drawing.Point(17, 160);
            this.btnMenuRandevu.Name = "btnMenuRandevu";
            this.btnMenuRandevu.Size = new System.Drawing.Size(183, 45);
            this.btnMenuRandevu.TabIndex = 0;
            this.btnMenuRandevu.Text = "Randevular";
            this.btnMenuRandevu.Click += new System.EventHandler(this.btnMenuRandevu_Click);
            // 
            // btnMenuHizmet
            // 
            this.btnMenuHizmet.Location = new System.Drawing.Point(17, 101);
            this.btnMenuHizmet.Name = "btnMenuHizmet";
            this.btnMenuHizmet.Size = new System.Drawing.Size(183, 45);
            this.btnMenuHizmet.TabIndex = 1;
            this.btnMenuHizmet.Text = "Hizmetler";
            this.btnMenuHizmet.Click += new System.EventHandler(this.btnMenuHizmet_Click);
            // 
            // btnMenuMusteri
            // 
            this.btnMenuMusteri.Location = new System.Drawing.Point(17, 43);
            this.btnMenuMusteri.Name = "btnMenuMusteri";
            this.btnMenuMusteri.Size = new System.Drawing.Size(183, 45);
            this.btnMenuMusteri.TabIndex = 2;
            this.btnMenuMusteri.Text = "Müşteriler";
            this.btnMenuMusteri.Click += new System.EventHandler(this.btnMenuMusteri_Click);
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.Controls.Add(this.pnlMusteriler);
            this.pnlIcerik.Controls.Add(this.pnlHizmetler);
            this.pnlIcerik.Controls.Add(this.pnlRandevular);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(217, 0);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(903, 640);
            this.pnlIcerik.TabIndex = 0;
            // 
            // pnlMusteriler
            // 
            this.pnlMusteriler.Controls.Add(this.lblMusteriBaslik);
            this.pnlMusteriler.Controls.Add(this.lblMusteriAd);
            this.pnlMusteriler.Controls.Add(this.txtMusteriAd);
            this.pnlMusteriler.Controls.Add(this.lblTelefon);
            this.pnlMusteriler.Controls.Add(this.txtTelefon);
            this.pnlMusteriler.Controls.Add(this.btnMusteriEkle);
            this.pnlMusteriler.Controls.Add(this.btnMusteriGuncelle);
            this.pnlMusteriler.Controls.Add(this.btnMusteriSil);
            this.pnlMusteriler.Controls.Add(this.dgvMusteriler);
            this.pnlMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMusteriler.Location = new System.Drawing.Point(0, 0);
            this.pnlMusteriler.Name = "pnlMusteriler";
            this.pnlMusteriler.Size = new System.Drawing.Size(903, 640);
            this.pnlMusteriler.TabIndex = 0;
            this.pnlMusteriler.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMusteriler_Paint);
            // 
            // lblMusteriBaslik
            // 
            this.lblMusteriBaslik.AutoSize = true;
            this.lblMusteriBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMusteriBaslik.Location = new System.Drawing.Point(29, 21);
            this.lblMusteriBaslik.Name = "lblMusteriBaslik";
            this.lblMusteriBaslik.Size = new System.Drawing.Size(210, 32);
            this.lblMusteriBaslik.TabIndex = 0;
            this.lblMusteriBaslik.Text = "Müşteri Yönetimi";
            // 
            // lblMusteriAd
            // 
            this.lblMusteriAd.AutoSize = true;
            this.lblMusteriAd.Location = new System.Drawing.Point(29, 75);
            this.lblMusteriAd.Name = "lblMusteriAd";
            this.lblMusteriAd.Size = new System.Drawing.Size(67, 16);
            this.lblMusteriAd.TabIndex = 1;
            this.lblMusteriAd.Text = "Ad Soyad";
            // 
            // txtMusteriAd
            // 
            this.txtMusteriAd.Location = new System.Drawing.Point(29, 98);
            this.txtMusteriAd.Name = "txtMusteriAd";
            this.txtMusteriAd.Size = new System.Drawing.Size(274, 22);
            this.txtMusteriAd.TabIndex = 2;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(331, 75);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(53, 16);
            this.lblTelefon.TabIndex = 3;
            this.lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(331, 98);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(228, 22);
            this.txtTelefon.TabIndex = 4;
            // 
            // btnMusteriEkle
            // 
            this.btnMusteriEkle.Location = new System.Drawing.Point(29, 144);
            this.btnMusteriEkle.Name = "btnMusteriEkle";
            this.btnMusteriEkle.Size = new System.Drawing.Size(120, 36);
            this.btnMusteriEkle.TabIndex = 5;
            this.btnMusteriEkle.Text = "Ekle";
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);
            // 
            // btnMusteriGuncelle
            // 
            this.btnMusteriGuncelle.Location = new System.Drawing.Point(160, 144);
            this.btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            this.btnMusteriGuncelle.Size = new System.Drawing.Size(120, 36);
            this.btnMusteriGuncelle.TabIndex = 6;
            this.btnMusteriGuncelle.Text = "Güncelle";
            this.btnMusteriGuncelle.Click += new System.EventHandler(this.btnMusteriGuncelle_Click);
            // 
            // btnMusteriSil
            // 
            this.btnMusteriSil.Location = new System.Drawing.Point(291, 144);
            this.btnMusteriSil.Name = "btnMusteriSil";
            this.btnMusteriSil.Size = new System.Drawing.Size(120, 36);
            this.btnMusteriSil.TabIndex = 7;
            this.btnMusteriSil.Text = "Sil";
            this.btnMusteriSil.Click += new System.EventHandler(this.btnMusteriSil_Click);
            // 
            // dgvMusteriler
            // 
            this.dgvMusteriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMusteriler.ColumnHeadersHeight = 29;
            this.dgvMusteriler.Location = new System.Drawing.Point(29, 203);
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.RowHeadersWidth = 51;
            this.dgvMusteriler.Size = new System.Drawing.Size(1520, 928);
            this.dgvMusteriler.TabIndex = 8;
            this.dgvMusteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMusteriler_CellClick);
            // 
            // pnlHizmetler
            // 
            this.pnlHizmetler.Controls.Add(this.lblHizmetBaslik);
            this.pnlHizmetler.Controls.Add(this.lblHizmetAdi);
            this.pnlHizmetler.Controls.Add(this.txtHizmetAdi);
            this.pnlHizmetler.Controls.Add(this.lblUcret);
            this.pnlHizmetler.Controls.Add(this.txtUcret);
            this.pnlHizmetler.Controls.Add(this.lblSure);
            this.pnlHizmetler.Controls.Add(this.txtSure);
            this.pnlHizmetler.Controls.Add(this.btnHizmetEkle);
            this.pnlHizmetler.Controls.Add(this.btnHizmetGuncelle);
            this.pnlHizmetler.Controls.Add(this.btnHizmetSil);
            this.pnlHizmetler.Controls.Add(this.dgvHizmetler);
            this.pnlHizmetler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHizmetler.Location = new System.Drawing.Point(0, 0);
            this.pnlHizmetler.Name = "pnlHizmetler";
            this.pnlHizmetler.Size = new System.Drawing.Size(903, 640);
            this.pnlHizmetler.TabIndex = 1;
            // 
            // lblHizmetBaslik
            // 
            this.lblHizmetBaslik.AutoSize = true;
            this.lblHizmetBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHizmetBaslik.Location = new System.Drawing.Point(29, 21);
            this.lblHizmetBaslik.Name = "lblHizmetBaslik";
            this.lblHizmetBaslik.Size = new System.Drawing.Size(239, 32);
            this.lblHizmetBaslik.TabIndex = 0;
            this.lblHizmetBaslik.Text = "Hizmetler & Bakımlar";
            // 
            // lblHizmetAdi
            // 
            this.lblHizmetAdi.AutoSize = true;
            this.lblHizmetAdi.Location = new System.Drawing.Point(29, 75);
            this.lblHizmetAdi.Name = "lblHizmetAdi";
            this.lblHizmetAdi.Size = new System.Drawing.Size(71, 16);
            this.lblHizmetAdi.TabIndex = 1;
            this.lblHizmetAdi.Text = "Hizmet Adı";
            // 
            // txtHizmetAdi
            // 
            this.txtHizmetAdi.Location = new System.Drawing.Point(29, 98);
            this.txtHizmetAdi.Name = "txtHizmetAdi";
            this.txtHizmetAdi.Size = new System.Drawing.Size(251, 22);
            this.txtHizmetAdi.TabIndex = 2;
            // 
            // lblUcret
            // 
            this.lblUcret.AutoSize = true;
            this.lblUcret.Location = new System.Drawing.Point(303, 75);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.Size = new System.Drawing.Size(66, 16);
            this.lblUcret.TabIndex = 3;
            this.lblUcret.Text = "Ücret (TL)";
            // 
            // txtUcret
            // 
            this.txtUcret.Location = new System.Drawing.Point(303, 98);
            this.txtUcret.Name = "txtUcret";
            this.txtUcret.Size = new System.Drawing.Size(137, 22);
            this.txtUcret.TabIndex = 4;
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Location = new System.Drawing.Point(463, 75);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(63, 16);
            this.lblSure.TabIndex = 5;
            this.lblSure.Text = "Süre (Dk)";
            // 
            // txtSure
            // 
            this.txtSure.Location = new System.Drawing.Point(463, 98);
            this.txtSure.Name = "txtSure";
            this.txtSure.Size = new System.Drawing.Size(125, 22);
            this.txtSure.TabIndex = 6;
            // 
            // btnHizmetEkle
            // 
            this.btnHizmetEkle.Location = new System.Drawing.Point(29, 144);
            this.btnHizmetEkle.Name = "btnHizmetEkle";
            this.btnHizmetEkle.Size = new System.Drawing.Size(120, 36);
            this.btnHizmetEkle.TabIndex = 7;
            this.btnHizmetEkle.Text = "Ekle";
            this.btnHizmetEkle.Click += new System.EventHandler(this.btnHizmetEkle_Click);
            // 
            // btnHizmetGuncelle
            // 
            this.btnHizmetGuncelle.Location = new System.Drawing.Point(160, 144);
            this.btnHizmetGuncelle.Name = "btnHizmetGuncelle";
            this.btnHizmetGuncelle.Size = new System.Drawing.Size(120, 36);
            this.btnHizmetGuncelle.TabIndex = 8;
            this.btnHizmetGuncelle.Text = "Güncelle";
            this.btnHizmetGuncelle.Click += new System.EventHandler(this.btnHizmetGuncelle_Click);
            // 
            // btnHizmetSil
            // 
            this.btnHizmetSil.Location = new System.Drawing.Point(291, 144);
            this.btnHizmetSil.Name = "btnHizmetSil";
            this.btnHizmetSil.Size = new System.Drawing.Size(120, 36);
            this.btnHizmetSil.TabIndex = 9;
            this.btnHizmetSil.Text = "Sil";
            this.btnHizmetSil.Click += new System.EventHandler(this.btnHizmetSil_Click);
            // 
            // dgvHizmetler
            // 
            this.dgvHizmetler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHizmetler.ColumnHeadersHeight = 29;
            this.dgvHizmetler.Location = new System.Drawing.Point(29, 203);
            this.dgvHizmetler.Name = "dgvHizmetler";
            this.dgvHizmetler.RowHeadersWidth = 51;
            this.dgvHizmetler.Size = new System.Drawing.Size(1520, 928);
            this.dgvHizmetler.TabIndex = 10;
            this.dgvHizmetler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHizmetler_CellClick);
            // 
            // pnlRandevular
            // 
            this.pnlRandevular.Controls.Add(this.lblRandevuBaslik);
            this.pnlRandevular.Controls.Add(this.lblRandevuMusteri);
            this.pnlRandevular.Controls.Add(this.cmbMusteri);
            this.pnlRandevular.Controls.Add(this.lblRandevuHizmet);
            this.pnlRandevular.Controls.Add(this.cmbHizmet);
            this.pnlRandevular.Controls.Add(this.lblRandevuTarih);
            this.pnlRandevular.Controls.Add(this.dtpRandevuTarihi);
            this.pnlRandevular.Controls.Add(this.lblRandevuDurum);
            this.pnlRandevular.Controls.Add(this.cmbDurum);
            this.pnlRandevular.Controls.Add(this.btnRandevuEkle);
            this.pnlRandevular.Controls.Add(this.btnRandevuGuncelle);
            this.pnlRandevular.Controls.Add(this.btnRandevuSil);
            this.pnlRandevular.Controls.Add(this.dgvRandevular);
            this.pnlRandevular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRandevular.Location = new System.Drawing.Point(0, 0);
            this.pnlRandevular.Name = "pnlRandevular";
            this.pnlRandevular.Size = new System.Drawing.Size(903, 640);
            this.pnlRandevular.TabIndex = 2;
            // 
            // lblRandevuBaslik
            // 
            this.lblRandevuBaslik.AutoSize = true;
            this.lblRandevuBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblRandevuBaslik.Location = new System.Drawing.Point(29, 21);
            this.lblRandevuBaslik.Name = "lblRandevuBaslik";
            this.lblRandevuBaslik.Size = new System.Drawing.Size(322, 32);
            this.lblRandevuBaslik.TabIndex = 0;
            this.lblRandevuBaslik.Text = "Randevu Takip ve Yönetimi";
            // 
            // lblRandevuMusteri
            // 
            this.lblRandevuMusteri.AutoSize = true;
            this.lblRandevuMusteri.Location = new System.Drawing.Point(29, 75);
            this.lblRandevuMusteri.Name = "lblRandevuMusteri";
            this.lblRandevuMusteri.Size = new System.Drawing.Size(50, 16);
            this.lblRandevuMusteri.TabIndex = 1;
            this.lblRandevuMusteri.Text = "Müşteri";
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.Location = new System.Drawing.Point(29, 98);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(239, 24);
            this.cmbMusteri.TabIndex = 2;
            // 
            // lblRandevuHizmet
            // 
            this.lblRandevuHizmet.AutoSize = true;
            this.lblRandevuHizmet.Location = new System.Drawing.Point(291, 75);
            this.lblRandevuHizmet.Name = "lblRandevuHizmet";
            this.lblRandevuHizmet.Size = new System.Drawing.Size(48, 16);
            this.lblRandevuHizmet.TabIndex = 3;
            this.lblRandevuHizmet.Text = "Hizmet";
            // 
            // cmbHizmet
            // 
            this.cmbHizmet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHizmet.Location = new System.Drawing.Point(291, 98);
            this.cmbHizmet.Name = "cmbHizmet";
            this.cmbHizmet.Size = new System.Drawing.Size(239, 24);
            this.cmbHizmet.TabIndex = 4;
            // 
            // lblRandevuTarih
            // 
            this.lblRandevuTarih.AutoSize = true;
            this.lblRandevuTarih.Location = new System.Drawing.Point(29, 139);
            this.lblRandevuTarih.Name = "lblRandevuTarih";
            this.lblRandevuTarih.Size = new System.Drawing.Size(72, 16);
            this.lblRandevuTarih.TabIndex = 5;
            this.lblRandevuTarih.Text = "Tarih & Saat";
            // 
            // dtpRandevuTarihi
            // 
            this.dtpRandevuTarihi.Location = new System.Drawing.Point(29, 162);
            this.dtpRandevuTarihi.Name = "dtpRandevuTarihi";
            this.dtpRandevuTarihi.Size = new System.Drawing.Size(239, 22);
            this.dtpRandevuTarihi.TabIndex = 6;
            // 
            // lblRandevuDurum
            // 
            this.lblRandevuDurum.AutoSize = true;
            this.lblRandevuDurum.Location = new System.Drawing.Point(291, 139);
            this.lblRandevuDurum.Name = "lblRandevuDurum";
            this.lblRandevuDurum.Size = new System.Drawing.Size(46, 16);
            this.lblRandevuDurum.TabIndex = 7;
            this.lblRandevuDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(291, 162);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(239, 24);
            this.cmbDurum.TabIndex = 8;
            // 
            // btnRandevuEkle
            // 
            this.btnRandevuEkle.Location = new System.Drawing.Point(29, 208);
            this.btnRandevuEkle.Name = "btnRandevuEkle";
            this.btnRandevuEkle.Size = new System.Drawing.Size(120, 36);
            this.btnRandevuEkle.TabIndex = 9;
            this.btnRandevuEkle.Text = "Ekle";
            this.btnRandevuEkle.Click += new System.EventHandler(this.btnRandevuEkle_Click);
            // 
            // btnRandevuGuncelle
            // 
            this.btnRandevuGuncelle.Location = new System.Drawing.Point(160, 208);
            this.btnRandevuGuncelle.Name = "btnRandevuGuncelle";
            this.btnRandevuGuncelle.Size = new System.Drawing.Size(120, 36);
            this.btnRandevuGuncelle.TabIndex = 10;
            this.btnRandevuGuncelle.Text = "Güncelle";
            this.btnRandevuGuncelle.Click += new System.EventHandler(this.btnRandevuGuncelle_Click);
            // 
            // btnRandevuSil
            // 
            this.btnRandevuSil.Location = new System.Drawing.Point(291, 208);
            this.btnRandevuSil.Name = "btnRandevuSil";
            this.btnRandevuSil.Size = new System.Drawing.Size(120, 36);
            this.btnRandevuSil.TabIndex = 11;
            this.btnRandevuSil.Text = "Sil";
            this.btnRandevuSil.Click += new System.EventHandler(this.btnRandevuSil_Click);
            // 
            // dgvRandevular
            // 
            this.dgvRandevular.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRandevular.ColumnHeadersHeight = 29;
            this.dgvRandevular.Location = new System.Drawing.Point(29, 261);
            this.dgvRandevular.Name = "dgvRandevular";
            this.dgvRandevular.RowHeadersWidth = 51;
            this.dgvRandevular.Size = new System.Drawing.Size(1520, 869);
            this.dgvRandevular.TabIndex = 12;
            this.dgvRandevular.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRandevular_CellClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 640);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlMenu);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlIcerik.ResumeLayout(false);
            this.pnlMusteriler.ResumeLayout(false);
            this.pnlMusteriler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.pnlHizmetler.ResumeLayout(false);
            this.pnlHizmetler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).EndInit();
            this.pnlRandevular.ResumeLayout(false);
            this.pnlRandevular.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            this.ResumeLayout(false);

        }
    }
}