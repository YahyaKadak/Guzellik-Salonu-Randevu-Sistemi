using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    public partial class RandevuPaneli : UserControl
    {
        private readonly RandevuService randevuService = new RandevuService();
        private readonly RandevuValidator randevuFormValidator = new RandevuValidator();
        private bool filtreHazir;
        private int seciliRandevuId;
        private readonly Timer aramaZamanlayici = new Timer();

        public RandevuPaneli()
        {
            InitializeComponent();
            btnRandevuEkle.Click -= btnRandevuEkle_Click;
            btnRandevuEkle.Click += btnRandevuEkle_Click;
            btnRandevuGuncelle.Click -= btnRandevuGuncelle_Click;
            btnRandevuGuncelle.Click += btnRandevuGuncelle_Click;
            btnRandevuSil.Click -= btnRandevuSil_Click;
            btnRandevuSil.Click += btnRandevuSil_Click;
            dgvRandevular.CellClick -= dgvRandevular_CellClick;
            dgvRandevular.CellClick += dgvRandevular_CellClick;
            EkranDuzeni.TabloyuBicimlendir(dgvRandevular);
            var baslangic = DateTime.Now.AddMinutes(15);
            dtpRandevuTarihi.Value = baslangic.Date;
            SaatleriHazirla(baslangic);
            FiltreleriBagla();
            btnRandevuYeni.Click += (s, e) => YeniKayitModu();
            KayitModunuAyarla(false);
        }

        private void KayitModunuAyarla(bool guncelleme)
        {
            btnRandevuEkle.Enabled = !guncelleme;
            btnRandevuGuncelle.Enabled = guncelleme;
            foreach (var buton in new[] { btnRandevuEkle, btnRandevuGuncelle })
            {
                buton.UseVisualStyleBackColor = false;
                buton.BackColor = buton.Enabled ? Color.FromArgb(120, 42, 76) : Color.FromArgb(226, 216, 221);
                buton.ForeColor = buton.Enabled ? Color.White : Color.Gray;
                buton.Cursor = buton.Enabled ? Cursors.Hand : Cursors.Default;
            }
            btnRandevuYeni.Enabled = guncelleme;
        }

        private void YeniKayitModu()
        {
            seciliRandevuId = 0;
            KayitModunuAyarla(false);
            dgvRandevular.ClearSelection();
            dgvRandevular.CurrentCell = null;
            var baslangic = DateTime.Now.AddMinutes(15);
            dtpRandevuTarihi.Value = baslangic.Date;
            SaatSec(baslangic);
            cmbDurum.SelectedIndex = 0;
            KayitModunuAyarla(false);
        }

        public async Task YukleAsync()
        {
            var secenekler = await Task.Run(() => (
                Musteriler: new MusteriService().Listele(),
                Hizmetler: new HizmetService().Listele()));
            if (IsDisposed) return;
            cmbMusteri.DataSource = null;
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "MusteriId";
            cmbMusteri.DataSource = secenekler.Musteriler;
            cmbHizmet.DataSource = null;
            cmbHizmet.DisplayMember = "HizmetAdi";
            cmbHizmet.ValueMember = "HizmetId";
            cmbHizmet.DataSource = secenekler.Hizmetler;
            await RandevulariYukleAsync();
        }

        public void Yukle()
        {
            cmbMusteri.DataSource = null;
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "MusteriId";
            cmbMusteri.DataSource = new MusteriService().Listele();
            cmbHizmet.DataSource = null;
            cmbHizmet.DisplayMember = "HizmetAdi";
            cmbHizmet.ValueMember = "HizmetId";
            cmbHizmet.DataSource = new HizmetService().Listele();
            RandevulariYukle();
        }

        // Tarih ve saat alanlarını tek randevu değerinde birleştirir.
        private void SaatleriHazirla(DateTime tarih)
        {
            for (int saat = 0; saat < 24; saat++) cmbSaat.Items.Add(saat.ToString("00"));
            for (int dakika = 0; dakika < 60; dakika++) cmbDakika.Items.Add(dakika.ToString("00"));
            SaatSec(tarih);
        }

        private void SaatSec(DateTime tarih)
        {
            cmbSaat.SelectedIndex = tarih.Hour;
            cmbDakika.SelectedIndex = tarih.Minute;
        }

        private DateTime SeciliTarihSaat() => dtpRandevuTarihi.Value.Date.Add(new TimeSpan(cmbSaat.SelectedIndex, cmbDakika.SelectedIndex, 0));

        private void FiltreleriBagla()
        {
            cmbDurum.Items.AddRange(new object[] { "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" });
            cmbDurum.SelectedIndex = 0;
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onaylandı", "Tamamlandı", "İptal" });
            cmbDurumFiltre.SelectedIndex = 0;
            dtpFiltreTarih.Enabled = false;
            aramaZamanlayici.Interval = 350;
            aramaZamanlayici.Tick += (s, e) => { aramaZamanlayici.Stop(); RandevulariYukle(); };
            txtArama.TextChanged += (s, e) => { if (filtreHazir) { aramaZamanlayici.Stop(); aramaZamanlayici.Start(); } };
            cmbDurumFiltre.SelectedIndexChanged += (s, e) => { if (filtreHazir) RandevulariYukle(); };
            chkTarihFiltre.CheckedChanged += (s, e) => {
                dtpFiltreTarih.Enabled = chkTarihFiltre.Checked;
                if (filtreHazir) RandevulariYukle();
            };
            dtpFiltreTarih.ValueChanged += (s, e) => { if (filtreHazir && chkTarihFiltre.Checked) RandevulariYukle(); };
            btnFiltreTemizle.Click += (s, e) => {
                filtreHazir = false;
                aramaZamanlayici.Stop();
                txtArama.Clear();
                cmbDurumFiltre.SelectedIndex = 0;
                chkTarihFiltre.Checked = false;
                dtpFiltreTarih.Value = DateTime.Today;
                filtreHazir = true;
                RandevulariYukle();
            };
            Disposed += (s, e) => aramaZamanlayici.Dispose();
            filtreHazir = true;
        }

        private int yuklemeNo;

        private async void RandevulariYukle() => await RandevulariYukleAsync();

        private async Task RandevulariYukleAsync()
        {
            if (!filtreHazir) return;
            int no = ++yuklemeNo;
            string arama = txtArama.Text;
            string durum = cmbDurumFiltre.SelectedItem?.ToString();
            DateTime? tarih = chkTarihFiltre.Checked ? (DateTime?)dtpFiltreTarih.Value.Date : null;
            try
            {
                var veriler = await Task.Run(() => (
                    Tumu: randevuService.Listele(),
                    Liste: randevuService.Listele(arama, durum, tarih)));
                if (IsDisposed || no != yuklemeNo) return;
                seciliRandevuId = 0;
                KayitModunuAyarla(false);
                dgvRandevular.DataSource = null;
                dgvRandevular.DataSource = veriler.Liste;
                foreach (string ad in new[] { "MusteriId", "HizmetId" })
                    if (dgvRandevular.Columns[ad] != null) dgvRandevular.Columns[ad].Visible = false;
                var bugun = veriler.Tumu.Where(r => r.RandevuTarihi.Date == DateTime.Today).ToList();
                lblBugunkuRandevu.Text = "Bugünkü randevu: " + bugun.Count;
                lblBekleyenRandevu.Text = "Bekleyen: " + veriler.Tumu.Count(r => r.Durum == "Bekliyor");
                lblGunlukCiro.Text = "Bugünkü ciro: " + bugun.Where(r => r.Durum == "Tamamlandı")
                    .Sum(r => r.HizmetUcreti).ToString("N2") + " ₺";
            }
            catch (Exception ex)
            {
                if (!IsDisposed && no == yuklemeNo)
                    MessageBox.Show("Randevular yüklenemedi: " + ex.Message);
            }
        }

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
                    RandevuTarihi = SeciliTarihSaat(),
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
                KayitModunuAyarla(false);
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
                r.RandevuTarihi = SeciliTarihSaat(); // Yeni tarih-saat
                r.Durum = cmbDurum.Text; // Yeni durum

                string mesaj; // Mesaj
                bool ok = randevuService.Guncelle(r, out mesaj); // Güncelleme çağrısı
                MessageBox.Show(mesaj); // Mesaj

                if (ok) // Başarılıysa yeniler
                {
                    seciliRandevuId = 0;
                    KayitModunuAyarla(false); // Sıfırlar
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
                    seciliRandevuId = 0;
                    KayitModunuAyarla(false); // Sıfırlar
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
                    dtpRandevuTarihi.Value = secilen.RandevuTarihi.Date;
                    SaatSec(secilen.RandevuTarihi); // Saat ve dakika seçimi
                    cmbDurum.Text = secilen.Durum;
                    KayitModunuAyarla(true); // Durum seçimi
                }
            }
        }

        // müşteriler paneli olayını işler.
    }
}
