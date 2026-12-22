using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    partial class RandevuPaneli
    {
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.ComboBox cmbHizmet;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.ComboBox cmbDurumFiltre;
        private System.Windows.Forms.DateTimePicker dtpRandevuTarihi;
        private System.Windows.Forms.TableLayoutPanel saatAlani;
        private System.Windows.Forms.ComboBox cmbSaat;
        private System.Windows.Forms.ComboBox cmbDakika;
        private System.Windows.Forms.Label saatAyirici;
        private System.Windows.Forms.DateTimePicker dtpFiltreTarih;
        private System.Windows.Forms.Button btnRandevuEkle;
        private System.Windows.Forms.Button btnRandevuGuncelle;
        private System.Windows.Forms.Button btnRandevuSil;
        private System.Windows.Forms.Button btnRandevuYeni;
        private System.Windows.Forms.Button btnFiltreTemizle;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.CheckBox chkTarihFiltre;
        private System.Windows.Forms.Label lblBugunkuRandevu;
        private System.Windows.Forms.Label lblBekleyenRandevu;
        private System.Windows.Forms.Label lblGunlukCiro;
        private System.Windows.Forms.Label baslik;
        private System.Windows.Forms.Label alanEtiketi0;
        private System.Windows.Forms.Label alanEtiketi1;
        private System.Windows.Forms.Label alanEtiketi2;
        private System.Windows.Forms.Label alanEtiketi3;
        private System.Windows.Forms.Label alanEtiketi4;
        private System.Windows.Forms.DataGridView dgvRandevular;
        private System.Windows.Forms.TableLayoutPanel kok;
        private System.Windows.Forms.TableLayoutPanel alanlar;
        private System.Windows.Forms.FlowLayoutPanel islemler;
        private System.Windows.Forms.FlowLayoutPanel ozet;
        private System.Windows.Forms.FlowLayoutPanel filtreler;

        private void InitializeComponent()
        {
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.cmbHizmet = new System.Windows.Forms.ComboBox();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.cmbDurumFiltre = new System.Windows.Forms.ComboBox();
            this.dtpRandevuTarihi = new System.Windows.Forms.DateTimePicker();
            this.saatAlani = new System.Windows.Forms.TableLayoutPanel();
            this.cmbSaat = new System.Windows.Forms.ComboBox();
            this.cmbDakika = new System.Windows.Forms.ComboBox();
            this.saatAyirici = new System.Windows.Forms.Label();
            this.dtpFiltreTarih = new System.Windows.Forms.DateTimePicker();
            this.btnRandevuEkle = new System.Windows.Forms.Button();
            this.btnRandevuGuncelle = new System.Windows.Forms.Button();
            this.btnRandevuSil = new System.Windows.Forms.Button();
            this.btnRandevuYeni = new System.Windows.Forms.Button();
            this.btnFiltreTemizle = new System.Windows.Forms.Button();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.chkTarihFiltre = new System.Windows.Forms.CheckBox();
            this.lblBugunkuRandevu = new System.Windows.Forms.Label();
            this.lblBekleyenRandevu = new System.Windows.Forms.Label();
            this.lblGunlukCiro = new System.Windows.Forms.Label();
            this.baslik = new System.Windows.Forms.Label();
            this.alanEtiketi0 = new System.Windows.Forms.Label();
            this.alanEtiketi1 = new System.Windows.Forms.Label();
            this.alanEtiketi2 = new System.Windows.Forms.Label();
            this.alanEtiketi3 = new System.Windows.Forms.Label();
            this.alanEtiketi4 = new System.Windows.Forms.Label();
            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.kok = new System.Windows.Forms.TableLayoutPanel();
            this.alanlar = new System.Windows.Forms.TableLayoutPanel();
            this.islemler = new System.Windows.Forms.FlowLayoutPanel();
            this.ozet = new System.Windows.Forms.FlowLayoutPanel();
            this.filtreler = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            this.kok.SuspendLayout();
            this.alanlar.SuspendLayout();
            this.islemler.SuspendLayout();
            this.ozet.SuspendLayout();
            this.filtreler.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.Location = new System.Drawing.Point(3, 28);
            this.cmbMusteri.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(300, 21);
            this.cmbMusteri.TabIndex = 1;
            // 
            // cmbHizmet
            // 
            this.cmbHizmet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbHizmet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHizmet.Location = new System.Drawing.Point(314, 28);
            this.cmbHizmet.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cmbHizmet.Name = "cmbHizmet";
            this.cmbHizmet.Size = new System.Drawing.Size(300, 21);
            this.cmbHizmet.TabIndex = 3;
            // 
            // cmbDurum
            // 
            this.cmbDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(1247, 28);
            this.cmbDurum.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(301, 21);
            this.cmbDurum.TabIndex = 9;
            // 
            // cmbDurumFiltre
            // 
            this.cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurumFiltre.Location = new System.Drawing.Point(139, 3);
            this.cmbDurumFiltre.Name = "cmbDurumFiltre";
            this.cmbDurumFiltre.Size = new System.Drawing.Size(105, 21);
            this.cmbDurumFiltre.TabIndex = 1;
            // 
            // dtpRandevuTarihi
            // 
            this.dtpRandevuTarihi.CustomFormat = "dd.MM.yyyy";
            this.dtpRandevuTarihi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpRandevuTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRandevuTarihi.Location = new System.Drawing.Point(625, 28);
            this.dtpRandevuTarihi.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.dtpRandevuTarihi.Name = "dtpRandevuTarihi";
            this.dtpRandevuTarihi.Size = new System.Drawing.Size(300, 20);
            this.dtpRandevuTarihi.TabIndex = 5;
            // 
            // 
            // 
            // dtpFiltreTarih
            // 
            this.dtpFiltreTarih.CustomFormat = "dd.MM.yyyy";
            this.dtpFiltreTarih.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFiltreTarih.Location = new System.Drawing.Point(306, 3);
            this.dtpFiltreTarih.Name = "dtpFiltreTarih";
            this.dtpFiltreTarih.Size = new System.Drawing.Size(110, 20);
            this.dtpFiltreTarih.TabIndex = 3;
            // 
            // btnRandevuEkle
            // 
            this.btnRandevuEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnRandevuEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRandevuEkle.FlatAppearance.BorderSize = 0;
            this.btnRandevuEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuEkle.ForeColor = System.Drawing.Color.White;
            this.btnRandevuEkle.Location = new System.Drawing.Point(3, 3);
            this.btnRandevuEkle.Name = "btnRandevuEkle";
            this.btnRandevuEkle.Size = new System.Drawing.Size(105, 30);
            this.btnRandevuEkle.TabIndex = 0;
            this.btnRandevuEkle.Text = "Ekle";
            this.btnRandevuEkle.UseVisualStyleBackColor = false;
            // 
            // btnRandevuGuncelle
            // 
            this.btnRandevuGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnRandevuGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRandevuGuncelle.FlatAppearance.BorderSize = 0;
            this.btnRandevuGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnRandevuGuncelle.Location = new System.Drawing.Point(114, 3);
            this.btnRandevuGuncelle.Name = "btnRandevuGuncelle";
            this.btnRandevuGuncelle.Size = new System.Drawing.Size(105, 30);
            this.btnRandevuGuncelle.TabIndex = 1;
            this.btnRandevuGuncelle.Text = "Güncelle";
            this.btnRandevuGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnRandevuSil
            // 
            this.btnRandevuSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnRandevuSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRandevuSil.FlatAppearance.BorderSize = 0;
            this.btnRandevuSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuSil.ForeColor = System.Drawing.Color.White;
            this.btnRandevuSil.Location = new System.Drawing.Point(225, 3);
            this.btnRandevuSil.Name = "btnRandevuSil";
            this.btnRandevuSil.Size = new System.Drawing.Size(105, 30);
            this.btnRandevuSil.TabIndex = 2;
            this.btnRandevuSil.Text = "Sil";
            this.btnRandevuSil.UseVisualStyleBackColor = false;
            // 
            // btnFiltreTemizle
            // 
            this.btnFiltreTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnFiltreTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltreTemizle.FlatAppearance.BorderSize = 0;
            this.btnFiltreTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltreTemizle.ForeColor = System.Drawing.Color.White;
            this.btnFiltreTemizle.Location = new System.Drawing.Point(422, 3);
            this.btnFiltreTemizle.Name = "btnFiltreTemizle";
            this.btnFiltreTemizle.Size = new System.Drawing.Size(105, 30);
            this.btnFiltreTemizle.TabIndex = 4;
            this.btnFiltreTemizle.Text = "Temizle";
            this.btnFiltreTemizle.UseVisualStyleBackColor = false;
            // 
            // txtArama
            // 
            this.txtArama.AccessibleName = "Müşteri adı veya telefon ara";
            this.txtArama.Location = new System.Drawing.Point(3, 3);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(130, 20);
            this.txtArama.TabIndex = 0;
            // 
            // chkTarihFiltre
            // 
            this.chkTarihFiltre.AutoSize = true;
            this.chkTarihFiltre.Location = new System.Drawing.Point(250, 3);
            this.chkTarihFiltre.Name = "chkTarihFiltre";
            this.chkTarihFiltre.Size = new System.Drawing.Size(50, 17);
            this.chkTarihFiltre.TabIndex = 2;
            this.chkTarihFiltre.Text = "Tarih";
            // 
            // lblBugunkuRandevu
            // 
            this.lblBugunkuRandevu.AutoSize = true;
            this.lblBugunkuRandevu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.lblBugunkuRandevu.ForeColor = System.Drawing.Color.White;
            this.lblBugunkuRandevu.Location = new System.Drawing.Point(3, 0);
            this.lblBugunkuRandevu.Name = "lblBugunkuRandevu";
            this.lblBugunkuRandevu.Padding = new System.Windows.Forms.Padding(7, 4, 7, 4);
            this.lblBugunkuRandevu.Size = new System.Drawing.Size(14, 21);
            this.lblBugunkuRandevu.TabIndex = 0;
            // 
            // lblBekleyenRandevu
            // 
            this.lblBekleyenRandevu.AutoSize = true;
            this.lblBekleyenRandevu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.lblBekleyenRandevu.ForeColor = System.Drawing.Color.White;
            this.lblBekleyenRandevu.Location = new System.Drawing.Point(23, 0);
            this.lblBekleyenRandevu.Name = "lblBekleyenRandevu";
            this.lblBekleyenRandevu.Padding = new System.Windows.Forms.Padding(7, 4, 7, 4);
            this.lblBekleyenRandevu.Size = new System.Drawing.Size(14, 21);
            this.lblBekleyenRandevu.TabIndex = 1;
            // 
            // lblGunlukCiro
            // 
            this.lblGunlukCiro.AutoSize = true;
            this.lblGunlukCiro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.lblGunlukCiro.ForeColor = System.Drawing.Color.White;
            this.lblGunlukCiro.Location = new System.Drawing.Point(43, 0);
            this.lblGunlukCiro.Name = "lblGunlukCiro";
            this.lblGunlukCiro.Padding = new System.Windows.Forms.Padding(7, 4, 7, 4);
            this.lblGunlukCiro.Size = new System.Drawing.Size(14, 21);
            this.lblGunlukCiro.TabIndex = 2;
            // 
            // baslik
            // 
            this.baslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.baslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.baslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(24)))), ((int)(((byte)(44)))));
            this.baslik.Location = new System.Drawing.Point(21, 18);
            this.baslik.Name = "baslik";
            this.baslik.Size = new System.Drawing.Size(1550, 48);
            this.baslik.TabIndex = 0;
            this.baslik.Text = "Randevular";
            this.baslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // alanEtiketi0
            // 
            this.alanEtiketi0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi0.Location = new System.Drawing.Point(3, 0);
            this.alanEtiketi0.Name = "alanEtiketi0";
            this.alanEtiketi0.Size = new System.Drawing.Size(305, 25);
            this.alanEtiketi0.TabIndex = 0;
            this.alanEtiketi0.Text = "Müşteri";
            this.alanEtiketi0.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // alanEtiketi1
            // 
            this.alanEtiketi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi1.Location = new System.Drawing.Point(314, 0);
            this.alanEtiketi1.Name = "alanEtiketi1";
            this.alanEtiketi1.Size = new System.Drawing.Size(305, 25);
            this.alanEtiketi1.TabIndex = 2;
            this.alanEtiketi1.Text = "Hizmet";
            this.alanEtiketi1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // alanEtiketi2
            // 
            this.alanEtiketi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi2.Location = new System.Drawing.Point(625, 0);
            this.alanEtiketi2.Name = "alanEtiketi2";
            this.alanEtiketi2.Size = new System.Drawing.Size(305, 25);
            this.alanEtiketi2.TabIndex = 4;
            this.alanEtiketi2.Text = "Tarih";
            this.alanEtiketi2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // alanEtiketi3
            // 
            this.alanEtiketi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi3.Location = new System.Drawing.Point(936, 0);
            this.alanEtiketi3.Name = "alanEtiketi3";
            this.alanEtiketi3.Size = new System.Drawing.Size(305, 25);
            this.alanEtiketi3.TabIndex = 6;
            this.alanEtiketi3.Text = "Saat";
            this.alanEtiketi3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // alanEtiketi4
            // 
            this.alanEtiketi4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi4.Location = new System.Drawing.Point(1247, 0);
            this.alanEtiketi4.Name = "alanEtiketi4";
            this.alanEtiketi4.Size = new System.Drawing.Size(306, 25);
            this.alanEtiketi4.TabIndex = 8;
            this.alanEtiketi4.Text = "Durum";
            this.alanEtiketi4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dgvRandevular
            // 
            this.dgvRandevular.AllowUserToAddRows = false;
            this.dgvRandevular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRandevular.Location = new System.Drawing.Point(21, 246);
            this.dgvRandevular.Name = "dgvRandevular";
            this.dgvRandevular.ReadOnly = true;
            this.dgvRandevular.Size = new System.Drawing.Size(1550, 535);
            this.dgvRandevular.TabIndex = 5;
            // 
            // kok
            // 
            this.kok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.kok.ColumnCount = 1;
            this.kok.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kok.Controls.Add(this.baslik, 0, 0);
            this.kok.Controls.Add(this.alanlar, 0, 1);
            this.kok.Controls.Add(this.islemler, 0, 2);
            this.kok.Controls.Add(this.ozet, 0, 3);
            this.kok.Controls.Add(this.filtreler, 0, 4);
            this.kok.Controls.Add(this.dgvRandevular, 0, 5);
            this.kok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kok.Location = new System.Drawing.Point(0, 0);
            this.kok.Name = "kok";
            this.kok.Padding = new System.Windows.Forms.Padding(18);
            this.kok.RowCount = 6;
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kok.Size = new System.Drawing.Size(1592, 802);
            this.kok.TabIndex = 0;
            // 
            // alanlar
            // 
            this.alanlar.ColumnCount = 5;
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.alanlar.Controls.Add(this.alanEtiketi0, 0, 0);
            this.alanlar.Controls.Add(this.cmbMusteri, 0, 1);
            this.alanlar.Controls.Add(this.alanEtiketi1, 1, 0);
            this.alanlar.Controls.Add(this.cmbHizmet, 1, 1);
            this.alanlar.Controls.Add(this.alanEtiketi2, 2, 0);
            this.alanlar.Controls.Add(this.dtpRandevuTarihi, 2, 1);
            this.alanlar.Controls.Add(this.alanEtiketi3, 3, 0);
            this.saatAlani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.saatAlani.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.saatAlani.ColumnCount = 3;
            this.saatAlani.RowCount = 1;
            this.saatAlani.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.saatAlani.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.saatAlani.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.cmbSaat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbSaat.Margin = System.Windows.Forms.Padding.Empty;
            this.cmbSaat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSaat.AccessibleName = "Saat";
            this.cmbDakika.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbDakika.Margin = System.Windows.Forms.Padding.Empty;
            this.cmbDakika.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDakika.AccessibleName = "Dakika";
            this.saatAyirici.Text = ":";
            this.saatAyirici.Dock = System.Windows.Forms.DockStyle.Fill;
            this.saatAyirici.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.saatAlani.Controls.Add(this.cmbSaat, 0, 0);
            this.saatAlani.Controls.Add(this.saatAyirici, 1, 0);
            this.saatAlani.Controls.Add(this.cmbDakika, 2, 0);
            this.alanlar.Controls.Add(this.saatAlani, 3, 1);
            this.alanlar.Controls.Add(this.alanEtiketi4, 4, 0);
            this.alanlar.Controls.Add(this.cmbDurum, 4, 1);
            this.alanlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanlar.Location = new System.Drawing.Point(18, 66);
            this.alanlar.Margin = new System.Windows.Forms.Padding(0);
            this.alanlar.Name = "alanlar";
            this.alanlar.RowCount = 2;
            this.alanlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.alanlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.alanlar.Size = new System.Drawing.Size(1556, 65);
            this.alanlar.TabIndex = 1;
            // 
            // islemler
            // 
            this.islemler.AutoScroll = true;
            this.islemler.Controls.Add(this.btnRandevuEkle);
            this.islemler.Controls.Add(this.btnRandevuGuncelle);
            this.btnRandevuYeni.Text = "Yeni kayıt";
            this.btnRandevuYeni.Size = new System.Drawing.Size(105, 30);
            this.btnRandevuYeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevuYeni.FlatAppearance.BorderSize = 0;
            this.btnRandevuYeni.BackColor = System.Drawing.Color.FromArgb(120, 42, 76);
            this.btnRandevuYeni.ForeColor = System.Drawing.Color.White;
            this.islemler.Controls.Add(this.btnRandevuSil);
            this.islemler.Controls.Add(this.btnRandevuYeni);
            this.islemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.islemler.Location = new System.Drawing.Point(18, 131);
            this.islemler.Margin = new System.Windows.Forms.Padding(0);
            this.islemler.Name = "islemler";
            this.islemler.Size = new System.Drawing.Size(1556, 40);
            this.islemler.TabIndex = 2;
            this.islemler.WrapContents = false;
            // 
            // ozet
            // 
            this.ozet.AutoScroll = true;
            this.ozet.Controls.Add(this.lblBugunkuRandevu);
            this.ozet.Controls.Add(this.lblBekleyenRandevu);
            this.ozet.Controls.Add(this.lblGunlukCiro);
            this.ozet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ozet.Location = new System.Drawing.Point(18, 171);
            this.ozet.Margin = new System.Windows.Forms.Padding(0);
            this.ozet.Name = "ozet";
            this.ozet.Size = new System.Drawing.Size(1556, 32);
            this.ozet.TabIndex = 3;
            this.ozet.WrapContents = false;
            // 
            // filtreler
            // 
            this.filtreler.AutoScroll = true;
            this.filtreler.Controls.Add(this.txtArama);
            this.filtreler.Controls.Add(this.cmbDurumFiltre);
            this.filtreler.Controls.Add(this.chkTarihFiltre);
            this.filtreler.Controls.Add(this.dtpFiltreTarih);
            this.filtreler.Controls.Add(this.btnFiltreTemizle);
            this.filtreler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filtreler.Location = new System.Drawing.Point(18, 203);
            this.filtreler.Margin = new System.Windows.Forms.Padding(0);
            this.filtreler.Name = "filtreler";
            this.filtreler.Size = new System.Drawing.Size(1556, 40);
            this.filtreler.TabIndex = 4;
            this.filtreler.WrapContents = false;
            // 
            // RandevuPaneli
            // 
            this.Controls.Add(this.kok);
            this.Name = "RandevuPaneli";
            this.Size = new System.Drawing.Size(1592, 802);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            this.kok.ResumeLayout(false);
            this.alanlar.ResumeLayout(false);
            this.islemler.ResumeLayout(false);
            this.ozet.ResumeLayout(false);
            this.ozet.PerformLayout();
            this.filtreler.ResumeLayout(false);
            this.filtreler.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
