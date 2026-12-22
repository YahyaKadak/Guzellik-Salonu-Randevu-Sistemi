using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    partial class MusteriPaneli
    {
        private System.Windows.Forms.TextBox txtMusteriAd;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Button btnMusteriEkle;
        private System.Windows.Forms.Button btnMusteriGuncelle;
        private System.Windows.Forms.Button btnMusteriSil;
        private System.Windows.Forms.DataGridView dgvMusteriler;
        private System.Windows.Forms.TableLayoutPanel kok;
        private System.Windows.Forms.TableLayoutPanel alanlar;
        private System.Windows.Forms.FlowLayoutPanel islemler;
        private System.Windows.Forms.Label baslik;
        private System.Windows.Forms.Label alanEtiketi0;
        private System.Windows.Forms.Label alanEtiketi1;

        private void InitializeComponent()
        {
            this.txtMusteriAd = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.btnMusteriEkle = new System.Windows.Forms.Button();
            this.btnMusteriGuncelle = new System.Windows.Forms.Button();
            this.btnMusteriSil = new System.Windows.Forms.Button();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.kok = new System.Windows.Forms.TableLayoutPanel();
            this.baslik = new System.Windows.Forms.Label();
            this.alanlar = new System.Windows.Forms.TableLayoutPanel();
            this.alanEtiketi0 = new System.Windows.Forms.Label();
            this.alanEtiketi1 = new System.Windows.Forms.Label();
            this.islemler = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.kok.SuspendLayout();
            this.alanlar.SuspendLayout();
            this.islemler.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtMusteriAd
            // 
            this.txtMusteriAd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMusteriAd.Location = new System.Drawing.Point(3, 28);
            this.txtMusteriAd.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.txtMusteriAd.Name = "txtMusteriAd";
            this.txtMusteriAd.Size = new System.Drawing.Size(767, 20);
            this.txtMusteriAd.TabIndex = 1;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTelefon.Location = new System.Drawing.Point(781, 28);
            this.txtTelefon.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(767, 20);
            this.txtTelefon.TabIndex = 3;
            // 
            // btnMusteriEkle
            // 
            this.btnMusteriEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnMusteriEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMusteriEkle.FlatAppearance.BorderSize = 0;
            this.btnMusteriEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriEkle.ForeColor = System.Drawing.Color.White;
            this.btnMusteriEkle.Location = new System.Drawing.Point(3, 3);
            this.btnMusteriEkle.Name = "btnMusteriEkle";
            this.btnMusteriEkle.Size = new System.Drawing.Size(105, 30);
            this.btnMusteriEkle.TabIndex = 0;
            this.btnMusteriEkle.Text = "Ekle";
            this.btnMusteriEkle.UseVisualStyleBackColor = false;
            // 
            // btnMusteriGuncelle
            // 
            this.btnMusteriGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnMusteriGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMusteriGuncelle.FlatAppearance.BorderSize = 0;
            this.btnMusteriGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnMusteriGuncelle.Location = new System.Drawing.Point(114, 3);
            this.btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            this.btnMusteriGuncelle.Size = new System.Drawing.Size(105, 30);
            this.btnMusteriGuncelle.TabIndex = 1;
            this.btnMusteriGuncelle.Text = "Güncelle";
            this.btnMusteriGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnMusteriSil
            // 
            this.btnMusteriSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnMusteriSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMusteriSil.FlatAppearance.BorderSize = 0;
            this.btnMusteriSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriSil.ForeColor = System.Drawing.Color.White;
            this.btnMusteriSil.Location = new System.Drawing.Point(225, 3);
            this.btnMusteriSil.Name = "btnMusteriSil";
            this.btnMusteriSil.Size = new System.Drawing.Size(105, 30);
            this.btnMusteriSil.TabIndex = 2;
            this.btnMusteriSil.Text = "Sil";
            this.btnMusteriSil.UseVisualStyleBackColor = false;
            // 
            // dgvMusteriler
            // 
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMusteriler.Location = new System.Drawing.Point(21, 174);
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.Size = new System.Drawing.Size(1550, 607);
            this.dgvMusteriler.TabIndex = 3;
            // 
            // kok
            // 
            this.kok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.kok.ColumnCount = 1;
            this.kok.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kok.Controls.Add(this.baslik, 0, 0);
            this.kok.Controls.Add(this.alanlar, 0, 1);
            this.kok.Controls.Add(this.islemler, 0, 2);
            this.kok.Controls.Add(this.dgvMusteriler, 0, 3);
            this.kok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kok.Location = new System.Drawing.Point(0, 0);
            this.kok.Name = "kok";
            this.kok.Padding = new System.Windows.Forms.Padding(18);
            this.kok.RowCount = 4;
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.kok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kok.Size = new System.Drawing.Size(1592, 802);
            this.kok.TabIndex = 0;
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
            this.baslik.Text = "Müşteriler";
            this.baslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // alanlar
            // 
            this.alanlar.ColumnCount = 2;
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.alanlar.Controls.Add(this.alanEtiketi0, 0, 0);
            this.alanlar.Controls.Add(this.txtMusteriAd, 0, 1);
            this.alanlar.Controls.Add(this.alanEtiketi1, 1, 0);
            this.alanlar.Controls.Add(this.txtTelefon, 1, 1);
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
            // alanEtiketi0
            // 
            this.alanEtiketi0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi0.Location = new System.Drawing.Point(3, 0);
            this.alanEtiketi0.Name = "alanEtiketi0";
            this.alanEtiketi0.Size = new System.Drawing.Size(772, 25);
            this.alanEtiketi0.TabIndex = 0;
            this.alanEtiketi0.Text = "Ad soyad";
            this.alanEtiketi0.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // alanEtiketi1
            // 
            this.alanEtiketi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi1.Location = new System.Drawing.Point(781, 0);
            this.alanEtiketi1.Name = "alanEtiketi1";
            this.alanEtiketi1.Size = new System.Drawing.Size(772, 25);
            this.alanEtiketi1.TabIndex = 2;
            this.alanEtiketi1.Text = "Telefon";
            this.alanEtiketi1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // islemler
            // 
            this.islemler.AutoScroll = true;
            this.islemler.Controls.Add(this.btnMusteriEkle);
            this.islemler.Controls.Add(this.btnMusteriGuncelle);
            this.islemler.Controls.Add(this.btnMusteriSil);
            this.islemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.islemler.Location = new System.Drawing.Point(18, 131);
            this.islemler.Margin = new System.Windows.Forms.Padding(0);
            this.islemler.Name = "islemler";
            this.islemler.Size = new System.Drawing.Size(1556, 40);
            this.islemler.TabIndex = 2;
            this.islemler.WrapContents = false;
            // 
            // MusteriPaneli
            // 
            this.Controls.Add(this.kok);
            this.Name = "MusteriPaneli";
            this.Size = new System.Drawing.Size(1592, 802);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.kok.ResumeLayout(false);
            this.alanlar.ResumeLayout(false);
            this.alanlar.PerformLayout();
            this.islemler.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
