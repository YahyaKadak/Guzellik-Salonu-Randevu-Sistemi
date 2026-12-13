using System;
using System.Collections.Generic;
using System.Drawing;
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

        private void Form1_Load(object sender, EventArgs e)
        {
            TemayiAyarla(); // Görseldeki mürdüm-krem tonları uygular

            cmbDurum.Items.Clear(); // Durum listesini temizler
            cmbDurum.Items.AddRange(new object[] { "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" }); // Durum seçenekleri
            cmbDurum.SelectedIndex = 0; // İlk durum seçili başlar

            dtpRandevuTarihi.Format = DateTimePickerFormat.Custom; // Özel tarih-saat formatı
            dtpRandevuTarihi.CustomFormat = "dd.MM.yyyy HH:mm"; // Tarih ve saat görünümü

            PanelAc(pnlRandevular, btnMenuRandevu); // Açılışta randevu ekranı gelir
            MusterileriYukle(); // Müşteri tablosu ve kutusunu doldurur
            HizmetleriYukle(); // Hizmet tablosu ve kutusunu doldurur
            RandevulariYukle(); // Randevu tablosunu doldurur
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
            var liste = randevuService.Listele(); // Randevuları çeker
            dgvRandevular.DataSource = null; // Tabloyu sıfırlar
            dgvRandevular.DataSource = liste; // Tabloya bağlar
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
                bool ok = musteriService.Ekle(m, out mesaj); // Kaydetme işlemi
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
                bool ok = musteriService.Guncelle(m, out mesaj); // Güncelleme çağrısı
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

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId <= 0) // Seçim yoksa uyarır
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçin."); // Uyarı
                return; // Çıkar
            }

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
                bool ok = hizmetService.Ekle(h, out mesaj); // Kayıt çağrısı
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
                bool ok = hizmetService.Guncelle(h, out mesaj); // Güncelleme çağrısı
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

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            try // Ekleme denemesi
            {
                Randevu r = new Randevu(); // Yeni randevu
                r.MusteriId = cmbMusteri.SelectedValue != null ? Convert.ToInt32(cmbMusteri.SelectedValue) : 0; // Müşteri ID
                r.HizmetId = cmbHizmet.SelectedValue != null ? Convert.ToInt32(cmbHizmet.SelectedValue) : 0; // Hizmet ID
                r.RandevuTarihi = dtpRandevuTarihi.Value; // Randevu tarih-saat
                r.Durum = cmbDurum.Text; // Durum

                string mesaj; // Mesaj
                bool ok = randevuService.Ekle(r, out mesaj); // Kayıt çağrısı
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