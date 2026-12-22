using System.Drawing;
using System.Windows.Forms;

namespace Proje
{
    // Listelerin ortak görünümünü düzenler.
    internal static class EkranDuzeni
    {
        internal static void TabloyuBicimlendir(DataGridView tablo)
        {
            tablo.ReadOnly = true;
            tablo.AllowUserToAddRows = false;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.MultiSelect = false;
            tablo.RowHeadersVisible = false;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(120, 42, 76);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 215, 226);
            tablo.DefaultCellStyle.SelectionForeColor = Color.FromArgb(45, 20, 32);
            tablo.BackgroundColor = Color.White;
        }
    }
}