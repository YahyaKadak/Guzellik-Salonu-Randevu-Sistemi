// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;
// System.Drawing ad alanını kullanır.
using System.Drawing;
// System.Linq ad alanını kullanır.
using System.Linq;
// System.Windows.Forms ad alanını kullanır.
using System.Windows.Forms;

// Sınıfların ad alanını belirler.
namespace Proje
{
    // form 1 sınıfını tanımlar.
    public partial class Form1 : Form
    {
        private MusteriService musteriService = new MusteriService(); // Müşteri servisi
        private HizmetService hizmetService = new HizmetService(); // Hizmet servisi
        private RandevuService randevuService = new RandevuService(); // Randevu servisi

        private int seciliMusteriId = 0; // Seçili müşteri ID
        private int seciliHizmetId = 0; // Seçili hizmet ID
        private int seciliRandevuId = 0; // Seçili randevu ID

        // Formun başlangıç işlemlerini tanımlar.
        public Form1()
        {
            InitializeComponent(); // Tasarım bileşenlerini yükler
            Text = "VENÜS Güzellik Salonu - Randevu Takip Sistemi"; // Form başlığı
        }

        // arama metin alanı alanını tanımlar.
        private readonly TextBox txtArama = new TextBox();
        // durum filtre seçim kutusu alanını tanımlar.
        private readonly ComboBox cmbDurumFiltre = new ComboBox();
        // chk tarih filtre alanını tanımlar.
        private readonly CheckBox chkTarihFiltre = new CheckBox();
        // filtre tarih tarih alanı alanını tanımlar.
        private readonly DateTimePicker dtpFiltreTarih = new DateTimePicker();
        // bugunku randevu etiketi alanını tanımlar.
        private readonly Label lblBugunkuRandevu = new Label();
        // bekleyen randevu etiketi alanını tanımlar.
        private readonly Label lblBekleyenRandevu = new Label();
        // gunluk ciro etiketi alanını tanımlar.
        private readonly Label lblGunlukCiro = new Label();
        // arama zamanlayici alanını tanımlar.
        private readonly System.Windows.Forms.Timer aramaZamanlayici = new System.Windows.Forms.Timer();
        // filtre hazir alanını tanımlar.
        private bool filtreHazir;

        // Filtreleri ve özet alanlarını hazırlar.
        private void FiltreleriHazirla()
        {
            // kartlar değerini hazırlar.
            var kartlar = new FlowLayoutPanel { Location = new Point(29, 250), Height = 38,
                // Genişliği belirler.
                Width = Math.Max(300, pnlRandevular.ClientSize.Width - 58),
                // kenarlara bağlanmasını belirler.
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = false };
            // Listedeki öğeleri sırayla işler.
            foreach (var etiket in new[] { lblBugunkuRandevu, lblBekleyenRandevu, lblGunlukCiro })
            {
                // auto size değerini ayarlar.
                etiket.AutoSize = false;
                // size değerini ayarlar.
                etiket.Size = new Size(215, 32);
                // text align değerini ayarlar.
                etiket.TextAlign = ContentAlignment.MiddleCenter;
                // back color değerini ayarlar.
                etiket.BackColor = Color.FromArgb(120, 42, 76);
                // fore color değerini ayarlar.
                etiket.ForeColor = Color.White;
                // Öğeyi listeye ekler.
                kartlar.Controls.Add(etiket);
            }
            // cubuk değerini hazırlar.
            var cubuk = new FlowLayoutPanel { Location = new Point(29, 291), Height = 38,
                // Genişliği belirler.
                Width = Math.Max(300, pnlRandevular.ClientSize.Width - 58),
                // kenarlara bağlanmasını belirler.
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = false };
            // width değerini ayarlar.
            txtArama.Width = 145;
            // accessible name değerini ayarlar.
            txtArama.AccessibleName = "Müşteri adı veya telefon ara";
            // drop down style değerini ayarlar.
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            // width değerini ayarlar.
            cmbDurumFiltre.Width = 110;
            // Seçenekleri listeye ekler.
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" });
            // selected ındex değerini ayarlar.
            cmbDurumFiltre.SelectedIndex = 0;
            // text değerini ayarlar.
            chkTarihFiltre.Text = "Tarih";
            // auto size değerini ayarlar.
            chkTarihFiltre.AutoSize = true;
            // format değerini ayarlar.
            dtpFiltreTarih.Format = DateTimePickerFormat.Short;
            // width değerini ayarlar.
            dtpFiltreTarih.Width = 105;
            // enabled değerini ayarlar.
            dtpFiltreTarih.Enabled = false;
            // temizle değerini hazırlar.
            var temizle = new Button { Text = "Filtreyi temizle", AutoSize = true };
            // Öğeyi listeye ekler.
            cubuk.Controls.Add(new Label { Text = "Ara", AutoSize = true, Margin = new Padding(3, 7, 3, 3) });
            // Öğeyi listeye ekler.
            cubuk.Controls.Add(txtArama);
            // Öğeyi listeye ekler.
            cubuk.Controls.Add(cmbDurumFiltre);
            // Öğeyi listeye ekler.
            cubuk.Controls.Add(chkTarihFiltre);
            // Öğeyi listeye ekler.
            cubuk.Controls.Add(dtpFiltreTarih);
            // Öğeyi listeye ekler.
            cubuk.Controls.Add(temizle);
            // Öğeyi listeye ekler.
            pnlRandevular.Controls.Add(kartlar);
            // Öğeyi listeye ekler.
            pnlRandevular.Controls.Add(cubuk);
            // dock değerini ayarlar.
            dgvRandevular.Dock = DockStyle.None;
            // anchor değerini ayarlar.
            dgvRandevular.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // set bounds işlemini tanımlar.
            dgvRandevular.SetBounds(29, 335, Math.Max(100, pnlRandevular.ClientSize.Width - 58),
                // max işlemini tanımlar.
                Math.Max(100, pnlRandevular.ClientSize.Height - 350));
            // read only değerini ayarlar.
            dgvRandevular.ReadOnly = true;
            // allow user to add rows değerini ayarlar.
            dgvRandevular.AllowUserToAddRows = false;
            // selection mode değerini ayarlar.
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // multi select değerini ayarlar.
            dgvRandevular.MultiSelect = false;
            // ınterval değerini ayarlar.
            aramaZamanlayici.Interval = 350;
            // tick olayını bağlar.
            aramaZamanlayici.Tick += (s, e) => { aramaZamanlayici.Stop(); RandevulariYukle(); };
            // text changed olayını bağlar.
            txtArama.TextChanged += (s, e) => {
                // İşlem için gereken koşulu kontrol eder.
                if (filtreHazir) { aramaZamanlayici.Stop(); aramaZamanlayici.Start(); }
            };
            // selected ındex changed olayını bağlar.
            cmbDurumFiltre.SelectedIndexChanged += (s, e) => { if (filtreHazir) RandevulariYukle(); };
            // checked changed olayını bağlar.
            chkTarihFiltre.CheckedChanged += (s, e) => {
                // enabled değerini ayarlar.
                dtpFiltreTarih.Enabled = chkTarihFiltre.Checked;
                // İşlem için gereken koşulu kontrol eder.
                if (filtreHazir) RandevulariYukle();
            };
            // value changed olayını bağlar.
            dtpFiltreTarih.ValueChanged += (s, e) => { if (filtreHazir && chkTarihFiltre.Checked) RandevulariYukle(); };
            // click olayını bağlar.
            temizle.Click += (s, e) => {
                // filtre hazir değerini ayarlar.
                filtreHazir = false;
                // stop işlemini tanımlar.
                aramaZamanlayici.Stop();
                // Alanı temizler.
                txtArama.Clear();
                // selected ındex değerini ayarlar.
                cmbDurumFiltre.SelectedIndex = 0;
                // checked değerini ayarlar.
                chkTarihFiltre.Checked = false;
                // value değerini ayarlar.
                dtpFiltreTarih.Value = DateTime.Today;
                // filtre hazir değerini ayarlar.
                filtreHazir = true;
                // Randevuları ve özetleri yeniler.
                RandevulariYukle();
            };
            // form closed olayını bağlar.
            FormClosed += (s, e) => aramaZamanlayici.Dispose();
            // filtre hazir değerini ayarlar.
            filtreHazir = true;
        }

        // Form açılırken başlangıç ayarlarını yapar.
        private void Form1_Load(object sender, EventArgs e)
        {
            // Filtreleri ve özet alanlarını hazırlar.
            FiltreleriHazirla();
            TemayiAyarla(); // Görseldeki mürdüm-krem tonları uygular

            cmbDurum.Items.Clear(); // Durum listesini temizler
            cmbDurum.Items.AddRange(new object[] { "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" }); // Durum seçenekleri
            cmbDurum.SelectedIndex = 0; // İlk durum seçili başlar

            dtpRandevuTarihi.Format = DateTimePickerFormat.Custom; // Özel tarih-saat formatı
            dtpRandevuTarihi.CustomFormat = "dd.MM.yyyy HH:mm"; // Tarih ve saat görünümü

            PanelAc(pnlRandevular, btnMenuRandevu); // Açılışta randevu ekranı gelir
            // İşlemi hata yakalama bloğunda başlatır.
            try
            {
                // Müşteri listesini yükler.
                MusterileriYukle();
                // Hizmet listesini yükler.
                HizmetleriYukle();
                // Randevuları ve özetleri yeniler.
                RandevulariYukle();
            }
            // Oluşan hatayı yakalar.
            catch (Exception ex)
            {
                // Kullanıcıya ileti gösterir.
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message);
            }

        }

        // Formun renk ve görünümünü ayarlar.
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

        // Düğmenin görünümünü ayarlar.
        private void ButonStili(Button btn, Color arkaRenk, Color yaziRenk)
        {
            btn.BackColor = arkaRenk; // Buton rengi
            btn.ForeColor = yaziRenk; // Yazı rengi
            btn.FlatStyle = FlatStyle.Flat; // Düz modern görünüm
            btn.FlatAppearance.BorderSize = 0; // Kenarlık çizgisini kaldırır
            btn.Cursor = Cursors.Hand; // Üzerine gelince el işareti yapar
        }

        // Tablonun görünümünü ayarlar.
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

        // Seçilen paneli gösterir.
        private void PanelAc(Panel aktifPanel, Button aktifMenuButonu)
        {
            aktifPanel.BringToFront(); // Seçilen paneli öne getirir

            btnMenuMusteri.BackColor = Color.FromArgb(92, 36, 62); // Pasif menü rengi
            btnMenuHizmet.BackColor = Color.FromArgb(92, 36, 62); // Pasif menü rengi
            btnMenuRandevu.BackColor = Color.FromArgb(92, 36, 62); // Pasif menü rengi

            aktifMenuButonu.BackColor = Color.FromArgb(165, 56, 102); // Aktif menü rengi
        }

        // menü müşteri düğmesinin işlemini yürütür.
        private void btnMenuMusteri_Click(object sender, EventArgs e)
        {
            PanelAc(pnlMusteriler, btnMenuMusteri); // Müşteri panelini açar
            MusterileriYukle(); // Listeyi tazeler
        }

        // menü hizmet düğmesinin işlemini yürütür.
        private void btnMenuHizmet_Click(object sender, EventArgs e)
        {
            PanelAc(pnlHizmetler, btnMenuHizmet); // Hizmet panelini açar
            HizmetleriYukle(); // Listeyi tazeler
        }

        // menü randevu düğmesinin işlemini yürütür.
        private void btnMenuRandevu_Click(object sender, EventArgs e)
        {
            PanelAc(pnlRandevular, btnMenuRandevu); // Randevu panelini açar
            MusterileriYukle(); // Güncel müşteriler combobox'a gelsin
            HizmetleriYukle(); // Güncel hizmetler combobox'a gelsin
            RandevulariYukle(); // Randevu listesini tazeler
        }

        // Müşteri listesini yükler.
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

        // Hizmet listesini yükler.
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

        // Randevuları ve özetleri yeniler.
        private void RandevulariYukle()
        {
            // İşlem için gereken koşulu kontrol eder.
            if (!filtreHazir) return;
            // İşlemi hata yakalama bloğunda başlatır.
            try
            {
                // tumu değerini hazırlar.
                var tumu = randevuService.Listele();
                // durum değerini hazırlar.
                var durum = cmbDurumFiltre.SelectedItem?.ToString();
                // tarih değerini hazırlar.
                DateTime? tarih = chkTarihFiltre.Checked ? (DateTime?)dtpFiltreTarih.Value.Date : null;
                // liste değerini hazırlar.
                var liste = randevuService.Listele(txtArama.Text, durum, tarih);
                // randevu kimlik değerini ayarlar.
                seciliRandevuId = 0;
                // data source değerini ayarlar.
                dgvRandevular.DataSource = null;
                // data source değerini ayarlar.
                dgvRandevular.DataSource = liste;
                // Listedeki öğeleri sırayla işler.
                foreach (string ad in new[] { "MusteriId", "HizmetId" })
                    // Gerekli değerin boş olup olmadığını kontrol eder.
                    if (dgvRandevular.Columns[ad] != null) dgvRandevular.Columns[ad].Visible = false;
                // bugun değerini hazırlar.
                var bugun = tumu.Where(r => r.RandevuTarihi.Date == DateTime.Today).ToList();
                // text değerini ayarlar.
                lblBugunkuRandevu.Text = "Bugünkü randevu: " + bugun.Count;
                // text değerini ayarlar.
                lblBekleyenRandevu.Text = "Bekleyen: " + tumu.Count(r => r.Durum == "Bekliyor");
                // text değerini ayarlar.
                lblGunlukCiro.Text = "Bugünkü ciro: " + bugun.Where(r => r.Durum == "Tamamlandı")
                    // sum işlemini tanımlar.
                    .Sum(r => r.HizmetUcreti).ToString("N2") + " ₺";
            }
            // Oluşan hatayı yakalar.
            catch (Exception ex)
            {
                // Kullanıcıya ileti gösterir.
                MessageBox.Show("Randevular yüklenemedi: " + ex.Message);
            }
        }
        // musteri form doğrulayıcı alanını tanımlar.
        private readonly MusteriValidator musteriFormValidator = new MusteriValidator();
        // hizmet form doğrulayıcı alanını tanımlar.
        private readonly HizmetValidator hizmetFormValidator = new HizmetValidator();

        // Müşteriyi doğrulayıp kaydeder.
        private bool MusteriKaydet(Musteri m, bool guncelle, out string mesaj)
        {
            // mesaj değerini ayarlar.
            mesaj = musteriFormValidator.KontrolEt(m);
            // Metnin boş olup olmadığını kontrol eder.
            if (!string.IsNullOrWhiteSpace(mesaj)) return false;
            // Ekleme veya güncelleme işlemini seçer.
            return guncelle ? musteriService.Guncelle(m, out mesaj) : musteriService.Ekle(m, out mesaj);
        }

        // Hizmeti doğrulayıp kaydeder.
        private bool HizmetKaydet(Hizmet h, bool guncelle, out string mesaj)
        {
            // mesaj değerini ayarlar.
            mesaj = hizmetFormValidator.KontrolEt(h);
            // Metnin boş olup olmadığını kontrol eder.
            if (!string.IsNullOrWhiteSpace(mesaj)) return false;
            // Ekleme veya güncelleme işlemini seçer.
            return guncelle ? hizmetService.Guncelle(h, out mesaj) : hizmetService.Ekle(h, out mesaj);
        }
        // müşteri ekleme düğmesinin işlemini yürütür.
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

        // müşteri güncelleme düğmesinin işlemini yürütür.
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

        // Silme onayını kullanıcıdan alır.
        private bool SilmeyiOnayla(string kayitTuru)
        {
            // sonuc değerini hazırlar.
            var sonuc = MessageBox.Show($"{kayitTuru} kaydını silmek istiyor musunuz?",
                // İlgili işlemin devamını belirtir.
                "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                // İlgili işlemin devamını belirtir.
                MessageBoxDefaultButton.Button2);
            // Onay sonucunu döndürür.
            return sonuc == DialogResult.Yes;
        }
        // müşteri silme düğmesinin işlemini yürütür.
        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId <= 0) // Seçim yoksa uyarır
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçin."); // Uyarı
                return; // Çıkar
            }

            // İşlem için gereken koşulu kontrol eder.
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

        // müşteriler tablo olayını işler.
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

        // hizmet ekleme düğmesinin işlemini yürütür.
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

        // hizmet güncelleme düğmesinin işlemini yürütür.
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

        // hizmet silme düğmesinin işlemini yürütür.
        private void btnHizmetSil_Click(object sender, EventArgs e)
        {
            if (seciliHizmetId <= 0) // Seçim kontrolü
            {
                MessageBox.Show("Lütfen silinecek hizmeti seçin."); // Uyarı
                return; // Çıkar
            }

            // İşlem için gereken koşulu kontrol eder.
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

        // hizmetler tablo olayını işler.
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

        // randevu form doğrulayıcı alanını tanımlar.
        private readonly RandevuValidator randevuFormValidator = new RandevuValidator();

        // Randevuyu doğrulayıp ekler.
        private bool RandevuDogrulaVeEkle(Randevu randevu, out string mesaj)
        {
            // mesaj değerini ayarlar.
            mesaj = randevuFormValidator.KontrolEt(randevu);
            // Metnin boş olup olmadığını kontrol eder.
            if (!string.IsNullOrWhiteSpace(mesaj)) return false;
            // Hesaplanan sonucu döndürür.
            return randevuService.Ekle(randevu, out mesaj);
        }

        // randevu ekleme düğmesinin işlemini yürütür.
        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            // İşlemi hata yakalama bloğunda başlatır.
            try
            {
                // randevu değerini hazırlar.
                var randevu = new Randevu
                {
                    // müşteri kimlik değerini ayarlar.
                    MusteriId = cmbMusteri.SelectedValue == null ? 0 : Convert.ToInt32(cmbMusteri.SelectedValue),
                    // hizmet kimlik değerini ayarlar.
                    HizmetId = cmbHizmet.SelectedValue == null ? 0 : Convert.ToInt32(cmbHizmet.SelectedValue),
                    // randevu tarih değerini ayarlar.
                    RandevuTarihi = dtpRandevuTarihi.Value,
                    // durum değerini ayarlar.
                    Durum = cmbDurum.SelectedItem?.ToString() ?? "Bekliyor"
                };
                // İşlem için gereken koşulu kontrol eder.
                if (!RandevuDogrulaVeEkle(randevu, out string mesaj))
                {
                    // Kullanıcıya ileti gösterir.
                    MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    // İlgili işlemin devamını belirtir.
                    return;
                }
                // Kullanıcıya ileti gösterir.
                MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // randevu kimlik değerini ayarlar.
                seciliRandevuId = 0;
                // Randevuları ve özetleri yeniler.
                RandevulariYukle();
            }
            // Oluşan hatayı yakalar.
            catch (Exception ex)
            {
                // Kullanıcıya ileti gösterir.
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        // randevu güncelleme düğmesinin işlemini yürütür.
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

        // randevu silme düğmesinin işlemini yürütür.
        private void btnRandevuSil_Click(object sender, EventArgs e)
        {
            if (seciliRandevuId <= 0) // Seçim kontrolü
            {
                MessageBox.Show("Lütfen silinecek randevuyu seçin."); // Uyarı
                return; // Çıkar
            }

            // İşlem için gereken koşulu kontrol eder.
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

        // randevular tablo olayını işler.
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

        // müşteriler paneli olayını işler.
        private void pnlMusteriler_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}