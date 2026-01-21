using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programlama
{
    public partial class Yazdir2Form : Form
    {
        private PrintDocument printDoc = new PrintDocument();
        private DataTable _raporVerileri;
        private string _baslik;

        public Yazdir2Form(DataTable dt, string baslik)
        {
            this._raporVerileri = dt;
            this._baslik = baslik;

            printDoc.PrintPage += PrintDoc_PrintPage;

            PrintDialog pd = new PrintDialog();
            pd.Document = printDoc;

            if (pd.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font baslikFont = new Font("Arial", 14, FontStyle.Bold);
            Font icerikFont = new Font("Arial", 9);
            int x = 50; int y = 50;

            g.DrawString("SOHATS RAPOR ÇIKTISI", baslikFont, Brushes.Black, x + 200, y);
            y += 50;

            g.DrawString("DOSYA NO | AD SOYAD | POLİKLİNİK | TARİH", new Font("Arial", 10, FontStyle.Bold), Brushes.Black, x, y);
            g.DrawLine(Pens.Black, x, y + 20, x + 700, y + 20);
            y += 30;

            foreach (DataRow row in _raporVerileri.Rows)
            {
                string satir = $"{row["dosyano"]} | {row["ad"]} {row["soyad"]} | {row["poliklinik"]} | {Convert.ToDateTime(row["sevktarihi"]):dd.MM.yyyy}";
                g.DrawString(satir, icerikFont, Brushes.Black, x, y);
                y += 20;

                if (y > 1000) { e.HasMorePages = true; return; }
            }
        }

        private void Yazdir2Form_Load(object sender, EventArgs e)
        {
        }
    }
}