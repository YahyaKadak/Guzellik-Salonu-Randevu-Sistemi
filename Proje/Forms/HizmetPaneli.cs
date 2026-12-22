using System.Threading.Tasks;
using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    public partial class HizmetPaneli : UserControl
    {
        private readonly HizmetService hizmetService = new HizmetService();
        private readonly HizmetValidator hizmetFormValidator = new HizmetValidator();
        private int seciliHizmetId;

        public HizmetPaneli()
        {
            InitializeComponent();
            btnHizmetEkle.Click -= btnHizmetEkle_Click;
            btnHizmetEkle.Click += btnHizmetEkle_Click;
            btnHizmetGuncelle.Click -= btnHizmetGuncelle_Click;
            btnHizmetGuncelle.Click += btnHizmetGuncelle_Click;
            btnHizmetSil.Click -= btnHizmetSil_Click;
            btnHizmetSil.Click += btnHizmetSil_Click;
            dgvHizmetler.CellClick -= dgvHizmetler_CellClick;
            dgvHizmetler.CellClick += dgvHizmetler_CellClick;
            EkranDuzeni.TabloyuBicimlendir(dgvHizmetler);
        }

        public async Task YukleAsync()
        {
            var liste = await Task.Run(() => hizmetService.Listele());
            if (!IsDisposed) dgvHizmetler.DataSource = liste;
        }

        public void Yukle()
        {
            dgvHizmetler.DataSource = hizmetService.Listele();
        }

        private void HizmetleriYukle() => Yukle();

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
                    HizmetleriYukle(); // Yeniler                }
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
    }
}
