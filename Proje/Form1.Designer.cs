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
            this.pnlMenu = new Panel();
            this.btnMenuRandevu = new Button();
            this.btnMenuHizmet = new Button();
            this.btnMenuMusteri = new Button();

            this.pnlIcerik = new Panel();
            this.pnlMusteriler = new Panel();
            this.dgvMusteriler = new DataGridView();
            this.btnMusteriSil = new Button();
            this.btnMusteriGuncelle = new Button();
            this.btnMusteriEkle = new Button();
            this.txtTelefon = new TextBox();
            this.txtMusteriAd = new TextBox();
            this.lblTelefon = new Label();
            this.lblMusteriAd = new Label();
            this.lblMusteriBaslik = new Label();

            this.pnlHizmetler = new Panel();
            this.dgvHizmetler = new DataGridView();
            this.btnHizmetSil = new Button();
            this.btnHizmetGuncelle = new Button();
            this.btnHizmetEkle = new Button();
            this.txtSure = new TextBox();
            this.txtUcret = new TextBox();
            this.txtHizmetAdi = new TextBox();
            this.lblSure = new Label();
            this.lblUcret = new Label();
            this.lblHizmetAdi = new Label();
            this.lblHizmetBaslik = new Label();

            this.pnlRandevular = new Panel();
            this.dgvRandevular = new DataGridView();
            this.btnRandevuSil = new Button();
            this.btnRandevuGuncelle = new Button();
            this.btnRandevuEkle = new Button();
            this.cmbDurum = new ComboBox();
            this.dtpRandevuTarihi = new DateTimePicker();
            this.cmbHizmet = new ComboBox();
            this.cmbMusteri = new ComboBox();
            this.lblRandevuDurum = new Label();
            this.lblRandevuTarih = new Label();
            this.lblRandevuHizmet = new Label();
            this.lblRandevuMusteri = new Label();
            this.lblRandevuBaslik = new Label();

            this.pnlMenu.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlMusteriler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.pnlHizmetler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).BeginInit();
            this.pnlRandevular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            this.SuspendLayout();

            // pnlMenu (Sol menü)
            this.pnlMenu.Dock = DockStyle.Left;
            this.pnlMenu.Size = new Size(190, 620);
            this.pnlMenu.Controls.Add(this.btnMenuRandevu);
            this.pnlMenu.Controls.Add(this.btnMenuHizmet);
            this.pnlMenu.Controls.Add(this.btnMenuMusteri);

            // Menü Butonları
            this.btnMenuMusteri.Location = new Point(15, 40);
            this.btnMenuMusteri.Size = new Size(160, 42);
            this.btnMenuMusteri.Text = "Müşteriler";
            this.btnMenuMusteri.Click += new EventHandler(this.btnMenuMusteri_Click);

            this.btnMenuHizmet.Location = new Point(15, 95);
            this.btnMenuHizmet.Size = new Size(160, 42);
            this.btnMenuHizmet.Text = "Hizmetler";
            this.btnMenuHizmet.Click += new EventHandler(this.btnMenuHizmet_Click);

            this.btnMenuRandevu.Location = new Point(15, 150);
            this.btnMenuRandevu.Size = new Size(160, 42);
            this.btnMenuRandevu.Text = "Randevular";
            this.btnMenuRandevu.Click += new EventHandler(this.btnMenuRandevu_Click);

            // pnlIcerik (Sağ alan)
            this.pnlIcerik.Dock = DockStyle.Fill;
            this.pnlIcerik.Controls.Add(this.pnlMusteriler);
            this.pnlIcerik.Controls.Add(this.pnlHizmetler);
            this.pnlIcerik.Controls.Add(this.pnlRandevular);

            // pnlMusteriler
            this.pnlMusteriler.Dock = DockStyle.Fill;
            this.pnlMusteriler.Controls.Add(this.lblMusteriBaslik);
            this.pnlMusteriler.Controls.Add(this.lblMusteriAd);
            this.pnlMusteriler.Controls.Add(this.txtMusteriAd);
            this.pnlMusteriler.Controls.Add(this.lblTelefon);
            this.pnlMusteriler.Controls.Add(this.txtTelefon);
            this.pnlMusteriler.Controls.Add(this.btnMusteriEkle);
            this.pnlMusteriler.Controls.Add(this.btnMusteriGuncelle);
            this.pnlMusteriler.Controls.Add(this.btnMusteriSil);
            this.pnlMusteriler.Controls.Add(this.dgvMusteriler);

            this.lblMusteriBaslik.Location = new Point(25, 20);
            this.lblMusteriBaslik.AutoSize = true;
            this.lblMusteriBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblMusteriBaslik.Text = "Müşteri Yönetimi";

            this.lblMusteriAd.Location = new Point(25, 70);
            this.lblMusteriAd.AutoSize = true;
            this.lblMusteriAd.Text = "Ad Soyad";

            this.txtMusteriAd.Location = new Point(25, 92);
            this.txtMusteriAd.Size = new Size(240, 25);

            this.lblTelefon.Location = new Point(290, 70);
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Text = "Telefon";

            this.txtTelefon.Location = new Point(290, 92);
            this.txtTelefon.Size = new Size(200, 25);

            this.btnMusteriEkle.Location = new Point(25, 135);
            this.btnMusteriEkle.Size = new Size(105, 34);
            this.btnMusteriEkle.Text = "Ekle";
            this.btnMusteriEkle.Click += new EventHandler(this.btnMusteriEkle_Click);

            this.btnMusteriGuncelle.Location = new Point(140, 135);
            this.btnMusteriGuncelle.Size = new Size(105, 34);
            this.btnMusteriGuncelle.Text = "Güncelle";
            this.btnMusteriGuncelle.Click += new EventHandler(this.btnMusteriGuncelle_Click);

            this.btnMusteriSil.Location = new Point(255, 135);
            this.btnMusteriSil.Size = new Size(105, 34);
            this.btnMusteriSil.Text = "Sil";
            this.btnMusteriSil.Click += new EventHandler(this.btnMusteriSil_Click);

            this.dgvMusteriler.Location = new Point(25, 190);
            this.dgvMusteriler.Size = new Size(740, 370);
            this.dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvMusteriler.CellClick += new DataGridViewCellEventHandler(this.dgvMusteriler_CellClick);

            // pnlHizmetler
            this.pnlHizmetler.Dock = DockStyle.Fill;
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

            this.lblHizmetBaslik.Location = new Point(25, 20);
            this.lblHizmetBaslik.AutoSize = true;
            this.lblHizmetBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblHizmetBaslik.Text = "Hizmetler & Bakımlar";

            this.lblHizmetAdi.Location = new Point(25, 70);
            this.lblHizmetAdi.AutoSize = true;
            this.lblHizmetAdi.Text = "Hizmet Adı";

            this.txtHizmetAdi.Location = new Point(25, 92);
            this.txtHizmetAdi.Size = new Size(220, 25);

            this.lblUcret.Location = new Point(265, 70);
            this.lblUcret.AutoSize = true;
            this.lblUcret.Text = "Ücret (TL)";

            this.txtUcret.Location = new Point(265, 92);
            this.txtUcret.Size = new Size(120, 25);

            this.lblSure.Location = new Point(405, 70);
            this.lblSure.AutoSize = true;
            this.lblSure.Text = "Süre (Dk)";

            this.txtSure.Location = new Point(405, 92);
            this.txtSure.Size = new Size(110, 25);

            this.btnHizmetEkle.Location = new Point(25, 135);
            this.btnHizmetEkle.Size = new Size(105, 34);
            this.btnHizmetEkle.Text = "Ekle";
            this.btnHizmetEkle.Click += new EventHandler(this.btnHizmetEkle_Click);

            this.btnHizmetGuncelle.Location = new Point(140, 135);
            this.btnHizmetGuncelle.Size = new Size(105, 34);
            this.btnHizmetGuncelle.Text = "Güncelle";
            this.btnHizmetGuncelle.Click += new EventHandler(this.btnHizmetGuncelle_Click);

            this.btnHizmetSil.Location = new Point(255, 135);
            this.btnHizmetSil.Size = new Size(105, 34);
            this.btnHizmetSil.Text = "Sil";
            this.btnHizmetSil.Click += new EventHandler(this.btnHizmetSil_Click);

            this.dgvHizmetler.Location = new Point(25, 190);
            this.dgvHizmetler.Size = new Size(740, 370);
            this.dgvHizmetler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvHizmetler.CellClick += new DataGridViewCellEventHandler(this.dgvHizmetler_CellClick);

            // pnlRandevular
            this.pnlRandevular.Dock = DockStyle.Fill;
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

            this.lblRandevuBaslik.Location = new Point(25, 20);
            this.lblRandevuBaslik.AutoSize = true;
            this.lblRandevuBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblRandevuBaslik.Text = "Randevu Takip ve Yönetimi";

            this.lblRandevuMusteri.Location = new Point(25, 70);
            this.lblRandevuMusteri.AutoSize = true;
            this.lblRandevuMusteri.Text = "Müşteri";

            this.cmbMusteri.Location = new Point(25, 92);
            this.cmbMusteri.Size = new Size(210, 25);
            this.cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblRandevuHizmet.Location = new Point(255, 70);
            this.lblRandevuHizmet.AutoSize = true;
            this.lblRandevuHizmet.Text = "Hizmet";

            this.cmbHizmet.Location = new Point(255, 92);
            this.cmbHizmet.Size = new Size(210, 25);
            this.cmbHizmet.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblRandevuTarih.Location = new Point(25, 130);
            this.lblRandevuTarih.AutoSize = true;
            this.lblRandevuTarih.Text = "Tarih & Saat";

            this.dtpRandevuTarihi.Location = new Point(25, 152);
            this.dtpRandevuTarihi.Size = new Size(210, 25);

            this.lblRandevuDurum.Location = new Point(255, 130);
            this.lblRandevuDurum.AutoSize = true;
            this.lblRandevuDurum.Text = "Durum";

            this.cmbDurum.Location = new Point(255, 152);
            this.cmbDurum.Size = new Size(210, 25);
            this.cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnRandevuEkle.Location = new Point(25, 195);
            this.btnRandevuEkle.Size = new Size(105, 34);
            this.btnRandevuEkle.Text = "Ekle";
            this.btnRandevuEkle.Click += new EventHandler(this.btnRandevuEkle_Click);

            this.btnRandevuGuncelle.Location = new Point(140, 195);
            this.btnRandevuGuncelle.Size = new Size(105, 34);
            this.btnRandevuGuncelle.Text = "Güncelle";
            this.btnRandevuGuncelle.Click += new EventHandler(this.btnRandevuGuncelle_Click);

            this.btnRandevuSil.Location = new Point(255, 195);
            this.btnRandevuSil.Size = new Size(105, 34);
            this.btnRandevuSil.Text = "Sil";
            this.btnRandevuSil.Click += new EventHandler(this.btnRandevuSil_Click);

            this.dgvRandevular.Location = new Point(25, 245);
            this.dgvRandevular.Size = new Size(740, 315);
            this.dgvRandevular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvRandevular.CellClick += new DataGridViewCellEventHandler(this.dgvRandevular_CellClick);

            // Form1
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(980, 600);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlMenu);
            this.Name = "Form1";
            this.Load += new EventHandler(this.Form1_Load);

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