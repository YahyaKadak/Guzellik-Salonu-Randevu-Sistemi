using System.Threading.Tasks;
using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    public partial class MusteriPaneli : UserControl
    {
        private readonly MusteriService musteriService = new MusteriService();
        private readonly MusteriValidator musteriFormValidator = new MusteriValidator();
        private int seciliMusteriId;

        public MusteriPaneli()
        {
            InitializeComponent();
            btnMusteriEkle.Click -= btnMusteriEkle_Click;
            btnMusteriEkle.Click += btnMusteriEkle_Click;
            btnMusteriGuncelle.Click -= btnMusteriGuncelle_Click;
            btnMusteriGuncelle.Click += btnMusteriGuncelle_Click;
            btnMusteriSil.Click -= btnMusteriSil_Click;
            btnMusteriSil.Click += btnMusteriSil_Click;
            dgvMusteriler.CellClick -= dgvMusteriler_CellClick;
            dgvMusteriler.CellClick += dgvMusteriler_CellClick;
            EkranDuzeni.TabloyuBicimlendir(dgvMusteriler);
        }

        public async Task YukleAsync()
        {
            var liste = await Task.Run(() => musteriService.Listele());
            if (!IsDisposed) dgvMusteriler.DataSource = liste;
        }

        public void Yukle()
        {
            dgvMusteriler.DataSource = musteriService.Listele();
        }

        private void MusterileriYukle() => Yukle();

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
                    MusterileriYukle(); // Yeniler                }
            }
            catch (Exception ex) // Hata yakalama
            {
                MessageBox.Show("Hata: " + ex.Message); // Hata mesajı
            }
        }

        // Silme onayını kullanıcıdan alır.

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
    }
}
