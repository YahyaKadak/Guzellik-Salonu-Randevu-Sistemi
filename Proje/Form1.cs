using System.Threading.Tasks;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    public partial class Form1 : Form
    {
        private readonly MusteriPaneli musteriPaneli = new MusteriPaneli();
        private readonly HizmetPaneli hizmetPaneli = new HizmetPaneli();
        private readonly RandevuPaneli randevuPaneli = new RandevuPaneli();

        public Form1()
        {
            InitializeComponent();
            // Olayları koddan bağlarız. Tasarımcı kaydında da çalışırlar.
            btnMenuMusteri.Click += btnMenuMusteri_Click;
            btnMenuHizmet.Click += btnMenuHizmet_Click;
            btnMenuRandevu.Click += btnMenuRandevu_Click;
            EkraniGoster(randevuPaneli, btnMenuRandevu);
            Shown += Form1_Shown;
        }

        private Task ornekHazirligi;

        private async Task OrnekleriHazirlaAsync()
        {
            if (ornekHazirligi == null)
                ornekHazirligi = Task.Run(() => new OrnekVeriService().Hazirla());
            try
            {
                await ornekHazirligi;
            }
            catch
            {
                ornekHazirligi = null;
                throw;
            }
        }

        private void EkraniGoster(UserControl ekran, Button seciliButon)
        {
            pnlIcerik.Controls.Clear();
            ekran.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(ekran);
            foreach (var buton in new[] { btnMenuMusteri, btnMenuHizmet, btnMenuRandevu })
                buton.BackColor = buton == seciliButon ? Color.FromArgb(165, 56, 102) : Color.FromArgb(92, 36, 62);
        }

        private async void EkraniAc(UserControl ekran, Button seciliButon, Func<Task> yukle)
        {
            EkraniGoster(ekran, seciliButon);
            await VerileriYukle(yukle);
        }

        private async Task VerileriYukle(Func<Task> yukle)
        {
            try
            {
                await OrnekleriHazirlaAsync();
                await yukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
            }
        }

        // Ekran gösterildikten sonra veritabanından kayıtları yükler.
        private async void Form1_Shown(object sender, EventArgs e) => await VerileriYukle(randevuPaneli.YukleAsync);
        private void btnMenuMusteri_Click(object sender, EventArgs e) => EkraniAc(musteriPaneli, btnMenuMusteri, musteriPaneli.YukleAsync);
        private void btnMenuHizmet_Click(object sender, EventArgs e) => EkraniAc(hizmetPaneli, btnMenuHizmet, hizmetPaneli.YukleAsync);
        private void btnMenuRandevu_Click(object sender, EventArgs e) => EkraniAc(randevuPaneli, btnMenuRandevu, randevuPaneli.YukleAsync);

        private void pnlIcerik_Paint(object sender, PaintEventArgs e) { }
    }
}
