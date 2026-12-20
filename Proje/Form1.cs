using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Proje
{
    public partial class Form1 : Form
    {
        private MusteriService musteriService = new MusteriService(); // Müşteri servisi
        private HizmetService hizmetService = new HizmetService(); // Hizmet servisi
        private RandevuService randevuService = new RandevuService(); // Randevu servisi

        private int seciliMusteriId = 0; // Seçili müşteri ID
        private int seciliHizmetId = 0; // Seçili hizmet ID
        private int seciliRandevuId = 0; // Seçili randevu ID

        public Form1()
        {
            InitializeComponent(); // Tasarım bileşenlerini yükler
            Text = "VENÜS Güzellik Salonu - Randevu Takip Sistemi"; // Form başlığı
        }

        private readonly TextBox txtArama = new TextBox();
        private readonly ComboBox cmbDurumFiltre = new ComboBox();
        private readonly CheckBox chkTarihFiltre = new CheckBox();
        private readonly DateTimePicker dtpFiltreTarih = new DateTimePicker();
        private readonly Label lblBugunkuRandevu = new Label();
        private readonly Label lblBekleyenRandevu = new Label();
        private readonly Label lblGunlukCiro = new Label();
        private readonly System.Windows.Forms.Timer aramaZamanlayici = new System.Windows.Forms.Timer();
        private bool filtreHazir;

        private void FiltreleriHazirla()
        {
            var kartlar = new FlowLayoutPanel { Location = new Point(29, 250), Height = 38,
                Width = Math.Max(300, pnlRandevular.ClientSize.Width - 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = false };
            foreach (var etiket in new[] { lblBugunkuRandevu, lblBekleyenRandevu, lblGunlukCiro })
            {
                etiket.AutoSize = false;
                etiket.Size = new Size(215, 32);
                etiket.TextAlign = ContentAlignment.MiddleCenter;
                etiket.BackColor = Color.FromArgb(120, 42, 76);
                etiket.ForeColor = Color.White;
                kartlar.Controls.Add(etiket);
            }
            var cubuk = new FlowLayoutPanel { Location = new Point(29, 291), Height = 38,
                Width = Math.Max(300, pnlRandevular.ClientSize.Width - 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = false };
            txtArama.Width = 145;
            txtArama.AccessibleName = "Müşteri adı veya telefon ara";
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.Width = 110;
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" });
            cmbDurumFiltre.SelectedIndex = 0;
            chkTarihFiltre.Text = "Tarih";
            chkTarihFiltre.AutoSize = true;
            dtpFiltreTarih.Format = DateTimePickerFormat.Short;
            dtpFiltreTarih.Width = 105;
            dtpFiltreTarih.Enabled = false;
            var temizle = new Button { Text = "Filtreyi temizle", AutoSize = true };
            cubuk.Controls.Add(new Label { Text = "Ara", AutoSize = true, Margin = new Padding(3, 7, 3, 3) });
            cubuk.Controls.Add(txtArama);
            cubuk.Controls.Add(cmbDurumFiltre);
            cubuk.Controls.Add(chkTarihFiltre);
            cubuk.Controls.Add(dtpFiltreTarih);
            cubuk.Controls.Add(temizle);
            pnlRandevular.Controls.Add(kartlar);
            pnlRandevular.Controls.Add(cubuk);
            dgvRandevular.Dock = DockStyle.None;
            dgvRandevular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRandevular.SetBounds(29, 335, Math.Max(100, pnlRandevular.ClientSize.Width - 58),
                Math.Max(100, pnlRandevular.ClientSize.Height - 350));
            dgvRandevular.ReadOnly = true;
            dgvRandevular.AllowUserToAddRows = false;
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevular.MultiSelect = false;
            aramaZamanlayici.Interval = 350;
            aramaZamanlayici.Tick += (s, e) => { aramaZamanlayici.Stop(); RandevulariYukle(); };
            txtArama.TextChanged += (s, e) => {
                if (filtreHazir) { aramaZamanlayici.Stop(); aramaZamanlayici.Start(); }
            };
            cmbDurumFiltre.SelectedIndexChanged += (s, e) => { if (filtreHazir) RandevulariYukle(); };
            chkTarihFiltre.CheckedChanged += (s, e) => {
                dtpFiltreTarih.Enabled = chkTarihFiltre.Checked;
                if (filtreHazir) RandevulariYukle();
            };
            dtpFiltreTarih.ValueChanged += (s, e) => { if (filtreHazir && chkTarihFiltre.Checked) RandevulariYukle(); };
            temizle.Click += (s, e) => {
                filtreHazir = false;
                aramaZamanlayici.Stop();
                txtArama.Clear();
                cmbDurumFiltre.SelectedIndex = 0;
                chkTarihFiltre.Checked = false;
                dtpFiltreTarih.Value = DateTime.Today;
                filtreHazir = true;
                RandevulariYukle();
            };
            FormClosed += (s, e) => aramaZamanlayici.Dispose();
            filtreHazir = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FiltreleriHazirla();
            TemayiAyarla(); // Görseldeki mürdüm-krem tonları uygular

            cmbDurum.Items.Clear(); // Durum listesini temizler
            cmbDurum.Items.AddRange(new object[] { "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" }); // Durum seçenekleri
            cmbDurum.SelectedIndex = 0; // İlk durum seçili başlar

            dtpRandevuTarihi.Format = DateTimePickerFormat.Custom; // Özel tarih-saat formatı
            dtpRandevuTarihi.CustomFormat = "dd.MM.yyyy HH:mm"; // Tarih ve saat görünümü

            PanelAc(pnlRandevular, btnMenuRandevu); // Açılışta randevu ekranı gelir
            try
            {
                MusterileriYukle();
                HizmetleriYukle();
                RandevulariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message);
            }

        }

        private void TemayiAyarla()
        {
            BackColor = Color.FromArgb(248, 238, 240); // Hafif pudra-krem arka plan
            pnlMenu.BackColor = Color.FromArgb(66, 24, 44); // Sol menü koyu mürdüm
            pnlIcerik.BackColor = Color.FromArgb(248, 238, 240); // Sağ çalışma alanı

            ButonStili(btnMenuMusteri, Color.FromArgb(92, 36, 62), Color.White); // Menü butonu
            ButonStili(btnMenuHizmet, Color.FromArgb(92, 36, 62), Color.White); // Menü butonu
            ButonStili(btnMenuRandevu, Color.FromArgb(165, 56, 102), Color.White); // Menü butonu

            ButonStili(btnMusteriEkle, Color.FromArgb(165, 56, 102), Color.White); // Ekle butonu
            ButonStili(btnMusteriGuncelle, Color.FromArgb(214, 132, 165), Color.White); // Güncelle butonu
            ButonStili(btnMusteriSil, Color.FromArgb(196, 69, 105), Color.White); // Sil butonu

            ButonStili(btnHizmetEkle, Color.FromArgb(165, 56, 102), Color.White); // Ekle butonu
            ButonStili(btnHizmetGuncelle, Color.FromArgb(214, 132, 165), Color.White); // Güncelle butonu
            ButonStili(btnHizmetSil, Color.FromArgb(196, 69, 105), Color.White); // Sil butonu

            ButonStili(btnRandevuEkle, Color.FromArgb(165, 56, 102), Color.White); // Ekle butonu
            ButonStili(btnRandevuGuncelle, Color.FromArgb(214, 132, 165), Color.White); // Güncelle butonu
            ButonStili(btnRandevuSil, Color.FromArgb(196, 69, 105), Color.White); // Sil butonu

            TabloStili(dgvMusteriler); // Müşteri tablosu stili
            TabloStili(dgvHizmetler); // Hizmet tablosu stili
            TabloStili(dgvRandevular); // Randevu tablosu stili
        }

        private void ButonStili(Button btn, Color arkaRenk, Color yaziRenk)
        {
            btn.BackColor = arkaRenk; // Buton rengi
            btn.ForeColor = yaziRenk; // Yazı rengi
            btn.FlatStyle = FlatStyle.Flat; // Düz modern görünüm
            btn.FlatAppearance.BorderSize = 0; // Kenarlık çizgisini kaldırır
            btn.Cursor = Cursors.Hand; // Üzerine gelince el işareti yapar
        }

        private void TabloStili(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White; // Tablo arka planı
            dgv.BorderStyle = BorderStyle.None; // Dış kenarlık yok
            dgv.EnableHeadersVisualStyles = false; // Başlık rengini kendimiz veririz
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(120, 42, 76); // Başlık mürdüm
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // Başlık beyaz yazı
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 215, 226); // Seçili satır pudra
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(45, 20, 32); // Seçili satır yazı rengi
            dgv.RowHeadersVisible = false; // Sol boş sütunu gizler
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Sütunları genişliğe yayar
        }

        private void PanelAc(Panel aktifPanel, Button aktifMenuButonu)
        {
            aktifPanel.BringToFront(); // Seçilen paneli öne getirir

            btnMenuMusteri.BackColor = Color.FromArgb(92, 36, 62); // Pasif menü rengi
            btnMenuHizmet.BackColor = Color.FromArgb(92, 36, 62); // Pasif menü rengi
            btnMenuRandevu.BackColor = Color.FromArgb(92, 36, 62); // Pasif menü rengi

            aktifMenuButonu.BackColor = Color.FromArgb(165, 56, 102); // Aktif menü rengi
        }

        private void btnMenuMusteri_Click(object sender, EventArgs e)
        {
            PanelAc(pnlMusteriler, btnMenuMusteri); // Müşteri panelini açar
            MusterileriYukle(); // Listeyi tazeler
        }

        private void btnMenuHizmet_Click(object sender, EventArgs e)
        {
            PanelAc(pnlHizmetler, btnMenuHizmet); // Hizmet panelini açar
            HizmetleriYukle(); // Listeyi tazeler
        }

        private void btnMenuRandevu_Click(object sender, EventArgs e)
        {
            PanelAc(pnlRandevular, btnMenuRandevu); // Randevu panelini açar
            MusterileriYukle(); // Güncel müşteriler combobox'a gelsin
            HizmetleriYukle(); // Güncel hizmetler combobox'a gelsin
            RandevulariYukle(); // Randevu listesini tazeler
        }

        private void MusterileriYukle()
        {
            var liste = musteriService.Listele(); // Müşterileri çeker
            dgvMusteriler.DataSource = null; // Tabloyu sıfırlar
            dgvMusteriler.DataSource = liste; // Tabloya bağlar

            cmbMusteri.DataSource = null; // Combobox sıfırlanır
            cmbMusteri.DataSource = liste; // Müşteri listesi bağlanır
            cmbMusteri.DisplayMember = "AdSoyad"; // Görünen isim
            cmbMusteri.ValueMember = "MusteriId"; // Arka plandaki ID
        }

        private void HizmetleriYukle()
        {
            var liste = hizmetService.Listele(); // Hizmetleri çeker
            dgvHizmetler.DataSource = null; // Tabloyu sıfırlar
            dgvHizmetler.DataSource = liste; // Tabloya bağlar

            cmbHizmet.DataSource = null; // Combobox sıfırlanır
            cmbHizmet.DataSource = liste; // Hizmet listesi bağlanır
            cmbHizmet.DisplayMember = "HizmetAdi"; // Görünen hizmet adı
            cmbHizmet.ValueMember = "HizmetId"; // Arka plandaki ID
        }

        private void RandevulariYukle()
        {
            if (!filtreHazir) return;
            try
            {
                var tumu = randevuService.Listele();
                var durum = cmbDurumFiltre.SelectedItem?.ToString();
                DateTime? tarih = chkTarihFiltre.Checked ? (DateTime?)dtpFiltreTarih.Value.Date : null;
                var liste = randevuService.Listele(txtArama.Text, durum, tarih);
                seciliRandevuId = 0;
                dgvRandevular.DataSource = null;
                dgvRandevular.DataSource = liste;
                foreach (string ad in new[] { "MusteriId", "HizmetId" })
                    if (dgvRandevular.Columns[ad] != null) dgvRandevular.Columns[ad].Visible = false;
                var bugun = tumu.Where(r => r.RandevuTarihi.Date == DateTime.Today).ToList();
                lblBugunkuRandevu.Text = "Bugünkü randevu: " + bugun.Count;
                lblBekleyenRandevu.Text = "Bekleyen: " + tumu.Count(r => r.Durum == "Bekliyor");
                lblGunlukCiro.Text = "Bugünkü ciro: " + bugun.Where(r => r.Durum == "Tamamlandı")
                    .Sum(r => r.HizmetUcreti).ToString("N2") + " ₺";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Randevular yüklenemedi: " + ex.Message);
            }
        }
        private readonly MusteriValidator musteriFormValidator = new MusteriValidator();
        private readonly HizmetValidator hizmetFormValidator = new HizmetValidator();

        private bool MusteriKaydet(Musteri m, bool guncelle, out string mesaj)
        {
            mesaj = musteriFormValidator.KontrolEt(m);
            if (!string.IsNullOrWhiteSpace(mesaj)) return false;
            return guncelle ? musteriService.Guncelle(m, out mesaj) : musteriService.Ekle(m, out mesaj);
        }

        private bool HizmetKaydet(Hizmet h, bool guncelle, out string mesaj)
        {
            mesaj = hizmetFormValidator.KontrolEt(h);
            if (!string.IsNullOrWhiteSpace(mesaj)) return false;
            return guncelle ? hizmetService.Guncelle(h, out mesaj) : hizmetService.Ekle(h, out mesaj);
        }
        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            try // Beklenmeyen hata çıkarsa programı kapatmaz
            {
                Musteri m = new Musteri(); // Yeni müşteri
                m.AdSoyad = txtMusteriAd.Text.Trim(); // Ad soyad
                m.Telefon = txtTelefon.Text.Trim(); // Telefon
                m.KayitTarihi = DateTime.Now; // Kayıt tarihi

                string mesaj; // Dönüş mesajı
                bool ok = MusteriKaydet(m, false, out mesaj); // Kaydetme işlemi
                MessageBox.Show(mesaj); // Kullanıcıya bilgi verir

                if (ok) // Başarılıysa kutuları temizleyip yeniler
                {
                    txtMusteriAd.Clear(); // Ad kutusu temizlenir
                    txtTelefon.Clear(); // Telefon kutusu temizlenir
                    seciliMusteriId = 0; // Seçim sıfırlanır
                    MusterileriYukle(); // Liste yenilenir
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Hata: " + ex.Message); // Hata mesajı
            }
        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId <= 0) // Seçim yoksa uyarır
            {
                MessageBox.Show("Lütfen listeden müşteri seçin."); // Uyarı
                return; // Çıkar
            }

            try // Güncelleme denemesi
            {
                Musteri m = new Musteri(); // Güncellenecek müşteri
                m.MusteriId = seciliMusteriId; // Seçili ID
                m.AdSoyad = txtMusteriAd.Text.Trim(); // Yeni ad soyad
                m.Telefon = txtTelefon.Text.Trim(); // Yeni telefon

                string mesaj; // Mesaj
                bool ok = MusteriKaydet(m, true, out mesaj); // Güncelleme çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa yeniler
                {
                    txtMusteriAd.Clear(); // Temizler
                    txtTelefon.Clear(); // Temizler
                    seciliMusteriId = 0; // Sıfırlar
                    MusterileriYukle(); // Yeniler
                    RandevulariYukle(); // Randevu ekranındaki ad da güncellensin
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Hata: " + ex.Message); // Hata mesajı
            }
        }

        private bool SilmeyiOnayla(string kayitTuru)
        {
            var sonuc = MessageBox.Show($"{kayitTuru} kaydını silmek istiyor musunuz?",
                "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            return sonuc == DialogResult.Yes;
        }
        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId <= 0) // Seçim yoksa uyarır
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçin."); // Uyarı
                return; // Çıkar
            }

            if (!SilmeyiOnayla("Müşteri")) return;

            try // Silme denemesi
            {
                string mesaj; // Mesaj
                bool ok = musteriService.Sil(seciliMusteriId, out mesaj); // Silme çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa yeniler
                {
                    txtMusteriAd.Clear(); // Temizler
                    txtTelefon.Clear(); // Temizler
                    seciliMusteriId = 0; // Sıfırlar
                    MusterileriYukle(); // Yeniler
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Silinemedi (bağlı randevu olabilir): " + ex.Message); // Hata mesajı
            }
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Başlık satırı değilse
            {
                Musteri secilen = dgvMusteriler.Rows[e.RowIndex].DataBoundItem as Musteri; // Tıklanan müşteri
                if (secilen != null) // Boş değilse kutulara aktarır
                {
                    seciliMusteriId = secilen.MusteriId; // ID tutulur
                    txtMusteriAd.Text = secilen.AdSoyad; // Ad yazılır
                    txtTelefon.Text = secilen.Telefon; // Telefon yazılır
                }
            }
        }

        private void btnHizmetEkle_Click(object sender, EventArgs e)
        {
            decimal ucret; // Hizmet ücreti
            int sure; // Hizmet süresi

            if (!decimal.TryParse(txtUcret.Text.Trim(), out ucret) || !int.TryParse(txtSure.Text.Trim(), out sure)) // Sayı kontrolü
            {
                MessageBox.Show("Ücret ve süre için geçerli sayı girin."); // Uyarı
                return; // Çıkar
            }

            try // Ekleme denemesi
            {
                Hizmet h = new Hizmet(); // Yeni hizmet
                h.HizmetAdi = txtHizmetAdi.Text.Trim(); // Hizmet adı
                h.Ucret = ucret; // Ücret
                h.SureDakika = sure; // Süre

                string mesaj; // Mesaj
                bool ok = HizmetKaydet(h, false, out mesaj); // Kayıt çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa temizleyip yeniler
                {
                    txtHizmetAdi.Clear(); // Temizler
                    txtUcret.Clear(); // Temizler
                    txtSure.Clear(); // Temizler
                    seciliHizmetId = 0; // Sıfırlar
                    HizmetleriYukle(); // Yeniler
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Hata: " + ex.Message); // Hata mesajı
            }
        }

        private void btnHizmetGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliHizmetId <= 0) // Seçim kontrolü
            {
                MessageBox.Show("Lütfen güncellenecek hizmeti seçin."); // Uyarı
                return; // Çıkar
            }

            decimal ucret; // Ücret
            int sure; // Süre
            if (!decimal.TryParse(txtUcret.Text.Trim(), out ucret) || !int.TryParse(txtSure.Text.Trim(), out sure)) // Sayı kontrolü
            {
                MessageBox.Show("Ücret ve süre sayısal olmalı."); // Uyarı
                return; // Çıkar
            }

            try // Güncelleme denemesi
            {
                Hizmet h = new Hizmet(); // Güncellenecek hizmet
                h.HizmetId = seciliHizmetId; // Seçili ID
                h.HizmetAdi = txtHizmetAdi.Text.Trim(); // Yeni hizmet adı
                h.Ucret = ucret; // Yeni ücret
                h.SureDakika = sure; // Yeni süre

                string mesaj; // Mesaj
                bool ok = HizmetKaydet(h, true, out mesaj); // Güncelleme çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa yeniler
                {
                    txtHizmetAdi.Clear(); // Temizler
                    txtUcret.Clear(); // Temizler
                    txtSure.Clear(); // Temizler
                    seciliHizmetId = 0; // Sıfırlar
                    HizmetleriYukle(); // Yeniler
                    RandevulariYukle(); // Yeniler
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Hata: " + ex.Message); // Hata mesajı
            }
        }

        private void btnHizmetSil_Click(object sender, EventArgs e)
        {
            if (seciliHizmetId <= 0) // Seçim kontrolü
            {
                MessageBox.Show("Lütfen silinecek hizmeti seçin."); // Uyarı
                return; // Çıkar
            }

            if (!SilmeyiOnayla("Hizmet")) return;

            try // Silme denemesi
            {
                string mesaj; // Mesaj
                bool ok = hizmetService.Sil(seciliHizmetId, out mesaj); // Silme çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa yeniler
                {
                    txtHizmetAdi.Clear(); // Temizler
                    txtUcret.Clear(); // Temizler
                    txtSure.Clear(); // Temizler
                    seciliHizmetId = 0; // Sıfırlar
                    HizmetleriYukle(); // Yeniler
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Silinemedi (bağlı randevu olabilir): " + ex.Message); // Hata mesajı
            }
        }

        private void dgvHizmetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Geçerli satırsa
            {
                Hizmet secilen = dgvHizmetler.Rows[e.RowIndex].DataBoundItem as Hizmet; // Seçili hizmet
                if (secilen != null) // Boş değilse kutulara doldurur
                {
                    seciliHizmetId = secilen.HizmetId; // ID tutulur
                    txtHizmetAdi.Text = secilen.HizmetAdi; // Hizmet adı
                    txtUcret.Text = secilen.Ucret.ToString(); // Ücret
                    txtSure.Text = secilen.SureDakika.ToString(); // Süre
                }
            }
        }

        private readonly RandevuValidator randevuFormValidator = new RandevuValidator();

        private bool RandevuDogrulaVeEkle(Randevu randevu, out string mesaj)
        {
            mesaj = randevuFormValidator.KontrolEt(randevu);
            if (!string.IsNullOrWhiteSpace(mesaj)) return false;
            return randevuService.Ekle(randevu, out mesaj);
        }

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var randevu = new Randevu
                {
                    MusteriId = cmbMusteri.SelectedValue == null ? 0 : Convert.ToInt32(cmbMusteri.SelectedValue),
                    HizmetId = cmbHizmet.SelectedValue == null ? 0 : Convert.ToInt32(cmbHizmet.SelectedValue),
                    RandevuTarihi = dtpRandevuTarihi.Value,
                    Durum = cmbDurum.SelectedItem?.ToString() ?? "Bekliyor"
                };
                if (!RandevuDogrulaVeEkle(randevu, out string mesaj))
                {
                    MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                seciliRandevuId = 0;
                RandevulariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        private void btnRandevuGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliRandevuId <= 0) // Seçim kontrolü
            {
                MessageBox.Show("Lütfen güncellenecek randevuyu seçin."); // Uyarı
                return; // Çıkar
            }

            try // Güncelleme denemesi
            {
                Randevu r = new Randevu(); // Güncellenecek randevu
                r.RandevuId = seciliRandevuId; // Seçili randevu ID
                r.MusteriId = cmbMusteri.SelectedValue != null ? Convert.ToInt32(cmbMusteri.SelectedValue) : 0; // Yeni müşteri ID
                r.HizmetId = cmbHizmet.SelectedValue != null ? Convert.ToInt32(cmbHizmet.SelectedValue) : 0; // Yeni hizmet ID
                r.RandevuTarihi = dtpRandevuTarihi.Value; // Yeni tarih-saat
                r.Durum = cmbDurum.Text; // Yeni durum

                string mesaj; // Mesaj
                bool ok = randevuService.Guncelle(r, out mesaj); // Güncelleme çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa yeniler
                {
                    seciliRandevuId = 0; // Sıfırlar
                    RandevulariYukle(); // Yeniler
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Hata: " + ex.Message); // Hata mesajı
            }
        }

        private void btnRandevuSil_Click(object sender, EventArgs e)
        {
            if (seciliRandevuId <= 0) // Seçim kontrolü
            {
                MessageBox.Show("Lütfen silinecek randevuyu seçin."); // Uyarı
                return; // Çıkar
            }

            if (!SilmeyiOnayla("Randevu")) return;

            try // Silme denemesi
            {
                string mesaj; // Mesaj
                bool ok = randevuService.Sil(seciliRandevuId, out mesaj); // Silme çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa yeniler
                {
                    seciliRandevuId = 0; // Sıfırlar
                    RandevulariYukle(); // Yeniler
                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Hata: " + ex.Message); // Hata mesajı
            }
        }

        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Geçerli satırsa
            {
                Randevu secilen = dgvRandevular.Rows[e.RowIndex].DataBoundItem as Randevu; // Seçili randevu
                if (secilen != null) // Boş değilse alanlara doldurur
                {
                    seciliRandevuId = secilen.RandevuId; // Randevu ID
                    cmbMusteri.SelectedValue = secilen.MusteriId; // Müşteri seçimi
                    cmbHizmet.SelectedValue = secilen.HizmetId; // Hizmet seçimi
                    dtpRandevuTarihi.Value = secilen.RandevuTarihi; // Tarih seçimi
                    cmbDurum.Text = secilen.Durum; // Durum seçimi
                }
            }
        }

        private void pnlMusteriler_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}