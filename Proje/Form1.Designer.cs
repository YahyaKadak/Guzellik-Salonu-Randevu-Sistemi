using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    partial class Form1
    {
        private Panel pnlMenu;
        private Panel pnlIcerik;
        private FlowLayoutPanel menu;
        private Label logo;
        private Button btnMenuMusteri;
        private Button btnMenuHizmet;
        private Button btnMenuRandevu;

        private void InitializeComponent()
        {
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.menu = new System.Windows.Forms.FlowLayoutPanel();
            this.logo = new System.Windows.Forms.Label();
            this.btnMenuRandevu = new System.Windows.Forms.Button();
            this.btnMenuMusteri = new System.Windows.Forms.Button();
            this.btnMenuHizmet = new System.Windows.Forms.Button();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.menu.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlMenu
            //
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(24)))), ((int)(((byte)(44)))));
            this.pnlMenu.Controls.Add(this.menu);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(12);
            this.pnlMenu.Size = new System.Drawing.Size(180, 700);
            this.pnlMenu.TabIndex = 1;
            //
            // menu
            //
            this.menu.Controls.Add(this.logo);
            this.menu.Controls.Add(this.btnMenuRandevu);
            this.menu.Controls.Add(this.btnMenuMusteri);
            this.menu.Controls.Add(this.btnMenuHizmet);
            this.menu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.menu.Location = new System.Drawing.Point(12, 12);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(156, 676);
            this.menu.TabIndex = 0;
            this.menu.WrapContents = false;
            //
            // logo
            //
            this.logo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.logo.ForeColor = System.Drawing.Color.White;
            this.logo.Location = new System.Drawing.Point(3, 0);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(150, 52);
            this.logo.TabIndex = 0;
            this.logo.Text = "VENÜS";
            this.logo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnMenuRandevu
            //
            this.btnMenuRandevu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            this.btnMenuRandevu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuRandevu.FlatAppearance.BorderSize = 0;
            this.btnMenuRandevu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuRandevu.ForeColor = System.Drawing.Color.White;
            this.btnMenuRandevu.Location = new System.Drawing.Point(3, 55);
            this.btnMenuRandevu.Name = "btnMenuRandevu";
            this.btnMenuRandevu.Size = new System.Drawing.Size(148, 38);
            this.btnMenuRandevu.TabIndex = 1;
            this.btnMenuRandevu.Text = "Randevular";
            this.btnMenuRandevu.UseVisualStyleBackColor = false;
            //
            // btnMenuMusteri
            //
            this.btnMenuMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            this.btnMenuMusteri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuMusteri.FlatAppearance.BorderSize = 0;
            this.btnMenuMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuMusteri.ForeColor = System.Drawing.Color.White;
            this.btnMenuMusteri.Location = new System.Drawing.Point(3, 99);
            this.btnMenuMusteri.Name = "btnMenuMusteri";
            this.btnMenuMusteri.Size = new System.Drawing.Size(148, 38);
            this.btnMenuMusteri.TabIndex = 2;
            this.btnMenuMusteri.Text = "Müşteriler";
            this.btnMenuMusteri.UseVisualStyleBackColor = false;
            //
            // btnMenuHizmet
            //
            this.btnMenuHizmet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(36)))), ((int)(((byte)(62)))));
            this.btnMenuHizmet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuHizmet.FlatAppearance.BorderSize = 0;
            this.btnMenuHizmet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuHizmet.ForeColor = System.Drawing.Color.White;
            this.btnMenuHizmet.Location = new System.Drawing.Point(3, 143);
            this.btnMenuHizmet.Name = "btnMenuHizmet";
            this.btnMenuHizmet.Size = new System.Drawing.Size(148, 38);
            this.btnMenuHizmet.TabIndex = 3;
            this.btnMenuHizmet.Text = "Hizmetler";
            this.btnMenuHizmet.UseVisualStyleBackColor = false;
            //
            // pnlIcerik
            //
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(180, 0);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(920, 700);
            this.pnlIcerik.TabIndex = 0;
            this.pnlIcerik.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlIcerik_Paint);
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 550);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VENÜS Güzellik Salonu - Randevu Takip Sistemi";
            this.pnlMenu.ResumeLayout(false);
            this.menu.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
