// System ad alanını kullanır.
using System;
// System.Collections.Generic ad alanını kullanır.
using System.Collections.Generic;
// System.Linq ad alanını kullanır.
using System.Linq;
// System.Threading.Tasks ad alanını kullanır.
using System.Threading.Tasks;
// System.Windows.Forms ad alanını kullanır.
using System.Windows.Forms;

// Sınıfların ad alanını belirler.
namespace Proje
{
    // program sınıfını tanımlar.
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        // Sınıf veya yöntem özelliğini belirtir.
        [STAThread]
        // main işlemini tanımlar.
        static void Main()
        {
            // enable visual styles işlemini tanımlar.
            Application.EnableVisualStyles();
            // set compatible text rendering default işlemini tanımlar.
            Application.SetCompatibleTextRenderingDefault(false);
            // run işlemini tanımlar.
            Application.Run(new Form1());
        }
    }
}
