using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    partial class HizmetPaneli
    {
        private System.Windows.Forms.TextBox txtHizmetAdi;
        private System.Windows.Forms.TextBox txtUcret;
        private System.Windows.Forms.TextBox txtSure;
        private System.Windows.Forms.Button btnHizmetEkle;
        private System.Windows.Forms.Button btnHizmetGuncelle;
        private System.Windows.Forms.Button btnHizmetSil;
        private System.Windows.Forms.DataGridView dgvHizmetler;
        private System.Windows.Forms.TableLayoutPanel kok;
        private System.Windows.Forms.TableLayoutPanel alanlar;
        private System.Windows.Forms.FlowLayoutPanel islemler;
        private System.Windows.Forms.Label baslik;
        private System.Windows.Forms.Label alanEtiketi0;
        private System.Windows.Forms.Label alanEtiketi1;
        private System.Windows.Forms.Label alanEtiketi2;

        private void InitializeComponent()
        {
            this.txtHizmetAdi = new System.Windows.Forms.TextBox();
            this.txtUcret = new System.Windows.Forms.TextBox();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.btnHizmetEkle = new System.Windows.Forms.Button();
            this.btnHizmetGuncelle = new System.Windows.Forms.Button();
            this.btnHizmetSil = new System.Windows.Forms.Button();
            this.dgvHizmetler = new System.Windows.Forms.DataGridView();
            this.kok = new System.Windows.Forms.TableLayoutPanel();
            this.baslik = new System.Windows.Forms.Label();
            this.alanlar = new System.Windows.Forms.TableLayoutPanel();
            this.alanEtiketi0 = new System.Windows.Forms.Label();
            this.alanEtiketi1 = new System.Windows.Forms.Label();
            this.alanEtiketi2 = new System.Windows.Forms.Label();
            this.islemler = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).BeginInit();
            this.kok.SuspendLayout();
            this.alanlar.SuspendLayout();
            this.islemler.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtHizmetAdi
            // 
            this.txtHizmetAdi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHizmetAdi.Location = new System.Drawing.Point(3, 28);
            this.txtHizmetAdi.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.txtHizmetAdi.Name = "txtHizmetAdi";
            this.txtHizmetAdi.Size = new System.Drawing.Size(507, 20);
            this.txtHizmetAdi.TabIndex = 1;
            // 
            // txtUcret
            // 
            this.txtUcret.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUcret.Location = new System.Drawing.Point(521, 28);
            this.txtUcret.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.txtUcret.Name = "txtUcret";
            this.txtUcret.Size = new System.Drawing.Size(507, 20);
            this.txtUcret.TabIndex = 3;
            // 
            // txtSure
            // 
            this.txtSure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSure.Location = new System.Drawing.Point(1039, 28);
            this.txtSure.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.txtSure.Name = "txtSure";
            this.txtSure.Size = new System.Drawing.Size(509, 20);
            this.txtSure.TabIndex = 5;
            // 
            // btnHizmetEkle
            // 
            this.btnHizmetEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnHizmetEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHizmetEkle.FlatAppearance.BorderSize = 0;
            this.btnHizmetEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHizmetEkle.ForeColor = System.Drawing.Color.White;
            this.btnHizmetEkle.Location = new System.Drawing.Point(3, 3);
            this.btnHizmetEkle.Name = "btnHizmetEkle";
            this.btnHizmetEkle.Size = new System.Drawing.Size(105, 30);
            this.btnHizmetEkle.TabIndex = 0;
            this.btnHizmetEkle.Text = "Ekle";
            this.btnHizmetEkle.UseVisualStyleBackColor = false;
            // 
            // btnHizmetGuncelle
            // 
            this.btnHizmetGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnHizmetGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHizmetGuncelle.FlatAppearance.BorderSize = 0;
            this.btnHizmetGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHizmetGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnHizmetGuncelle.Location = new System.Drawing.Point(114, 3);
            this.btnHizmetGuncelle.Name = "btnHizmetGuncelle";
            this.btnHizmetGuncelle.Size = new System.Drawing.Size(105, 30);
            this.btnHizmetGuncelle.TabIndex = 1;
            this.btnHizmetGuncelle.Text = "Güncelle";
            this.btnHizmetGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnHizmetSil
            // 
            this.btnHizmetSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(42)))), ((int)(((byte)(76)))));
            this.btnHizmetSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHizmetSil.FlatAppearance.BorderSize = 0;
            this.btnHizmetSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHizmetSil.ForeColor = System.Drawing.Color.White;
            this.btnHizmetSil.Location = new System.Drawing.Point(225, 3);
            this.btnHizmetSil.Name = "btnHizmetSil";
            this.btnHizmetSil.Size = new System.Drawing.Size(105, 30);
            this.btnHizmetSil.TabIndex = 2;
            this.btnHizmetSil.Text = "Sil";
            this.btnHizmetSil.UseVisualStyleBackColor = false;
            // 
            // dgvHizmetler
            // 
            this.dgvHizmetler.AllowUserToAddRows = false;
            this.dgvHizmetler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHizmetler.Location = new System.Drawing.Point(21, 174);
            this.dgvHizmetler.Name = "dgvHizmetler";
            this.dgvHizmetler.ReadOnly = true;
            this.dgvHizmetler.Size = new System.Drawing.Size(1550, 607);
            this.dgvHizmetler.TabIndex = 3;
            // 
            // kok
            // 
            this.kok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.kok.ColumnCount = 1;
            this.kok.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kok.Controls.Add(this.baslik, 0, 0);
            this.kok.Controls.Add(this.alanlar, 0, 1);
            this.kok.Controls.Add(this.islemler, 0, 2);
            this.kok.Controls.Add(this.dgvHizmetler, 0, 3);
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
            this.baslik.Text = "Hizmetler";
            this.baslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // alanlar
            // 
            this.alanlar.ColumnCount = 3;
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.alanlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.alanlar.Controls.Add(this.alanEtiketi0, 0, 0);
            this.alanlar.Controls.Add(this.txtHizmetAdi, 0, 1);
            this.alanlar.Controls.Add(this.alanEtiketi1, 1, 0);
            this.alanlar.Controls.Add(this.txtUcret, 1, 1);
            this.alanlar.Controls.Add(this.alanEtiketi2, 2, 0);
            this.alanlar.Controls.Add(this.txtSure, 2, 1);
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
            this.alanEtiketi0.Size = new System.Drawing.Size(512, 25);
            this.alanEtiketi0.TabIndex = 0;
            this.alanEtiketi0.Text = "Hizmet adı";
            this.alanEtiketi0.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // alanEtiketi1
            // 
            this.alanEtiketi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi1.Location = new System.Drawing.Point(521, 0);
            this.alanEtiketi1.Name = "alanEtiketi1";
            this.alanEtiketi1.Size = new System.Drawing.Size(512, 25);
            this.alanEtiketi1.TabIndex = 2;
            this.alanEtiketi1.Text = "Ücret (₺)";
            this.alanEtiketi1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // alanEtiketi2
            // 
            this.alanEtiketi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alanEtiketi2.Location = new System.Drawing.Point(1039, 0);
            this.alanEtiketi2.Name = "alanEtiketi2";
            this.alanEtiketi2.Size = new System.Drawing.Size(514, 25);
            this.alanEtiketi2.TabIndex = 4;
            this.alanEtiketi2.Text = "Süre (dk)";
            this.alanEtiketi2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // islemler
            // 
            this.islemler.AutoScroll = true;
            this.islemler.Controls.Add(this.btnHizmetEkle);
            this.islemler.Controls.Add(this.btnHizmetGuncelle);
            this.islemler.Controls.Add(this.btnHizmetSil);
            this.islemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.islemler.Location = new System.Drawing.Point(18, 131);
            this.islemler.Margin = new System.Windows.Forms.Padding(0);
            this.islemler.Name = "islemler";
            this.islemler.Size = new System.Drawing.Size(1556, 40);
            this.islemler.TabIndex = 2;
            this.islemler.WrapContents = false;
            // 
            // HizmetPaneli
            // 
            this.Controls.Add(this.kok);
            this.Name = "HizmetPaneli";
            this.Size = new System.Drawing.Size(1592, 802);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).EndInit();
            this.kok.ResumeLayout(false);
            this.alanlar.ResumeLayout(false);
            this.alanlar.PerformLayout();
            this.islemler.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
