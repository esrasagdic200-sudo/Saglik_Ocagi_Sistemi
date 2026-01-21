using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programlama
{
    public partial class YazdirForm : Form
    {
        private PrintDocument _printDoc;
        private DataGridView _islemlerGrid;
        private string _hastaAdSoyad;
        private string _toplamTutar;

        public YazdirForm(DataGridView grid, string adSoyad, string toplam)
        {
            _islemlerGrid = grid;
            _hastaAdSoyad = adSoyad;
            _toplamTutar = toplam;

            _printDoc = new PrintDocument();
            _printDoc.PrintPage += PrintDoc_PrintPage;
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;

            PrintPreviewDialog ppd = new PrintPreviewDialog
            {
                Document = _printDoc,
                WindowState = FormWindowState.Maximized
            };
            ppd.ShowDialog();
        }

        public void DogrudanYazdir()
        {
            try
            {
                _printDoc.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yazdırma hatası: " + ex.Message);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font anaBaslikFont = new Font("Arial", 14, FontStyle.Bold);
            Font tabloBaslikFont = new Font("Arial", 8, FontStyle.Bold);
            Font icerikFont = new Font("Arial", 8);
            Pen tabloKalemi = new Pen(Color.Black, 1);

            int x = 100; int y = 80;

            g.DrawString($"Hasta Sevk İşlemleri : {_hastaAdSoyad.ToUpper()}", anaBaslikFont, Brushes.Black, x + 50, y);
            g.DrawString("Page 1", icerikFont, Brushes.Black, x + 550, y);
            y += 40;

            g.DrawRectangle(tabloKalemi, x, y, 550, 20);
            g.DrawString("POLİKLİNİK", tabloBaslikFont, Brushes.Black, x + 2, y + 5);
            g.DrawString("SIRA NO", tabloBaslikFont, Brushes.Black, x + 105, y + 5);
            g.DrawString("SAAT", tabloBaslikFont, Brushes.Black, x + 155, y + 5);
            g.DrawString("YAPILAN İŞLEM", tabloBaslikFont, Brushes.Black, x + 205, y + 5);
            g.DrawString("DR.KODU", tabloBaslikFont, Brushes.Black, x + 355, y + 5);
            g.DrawString("MİKTAR", tabloBaslikFont, Brushes.Black, x + 435, y + 5);
            g.DrawString("BİRİM FİYATI", tabloBaslikFont, Brushes.Black, x + 485, y + 5);
            y += 20;

            foreach (DataGridViewRow row in _islemlerGrid.Rows)
            {
                if (row.IsNewRow) continue;
                g.DrawRectangle(tabloKalemi, x, y, 550, 20);
                g.DrawString(row.Cells[0].Value?.ToString(), icerikFont, Brushes.Black, x + 2, y + 5);
                g.DrawString(row.Cells[1].Value?.ToString(), icerikFont, Brushes.Black, x + 105, y + 5);
                g.DrawString(row.Cells[2].Value?.ToString(), icerikFont, Brushes.Black, x + 155, y + 5);
                g.DrawString(row.Cells[3].Value?.ToString(), icerikFont, Brushes.Black, x + 205, y + 5);
                g.DrawString(row.Cells[4].Value?.ToString(), icerikFont, Brushes.Black, x + 355, y + 5);
                g.DrawString(row.Cells[5].Value?.ToString(), icerikFont, Brushes.Black, x + 435, y + 5);
                g.DrawString(row.Cells[6].Value?.ToString(), icerikFont, Brushes.Black, x + 485, y + 5);
                y += 20;
            }

            g.DrawRectangle(tabloKalemi, x, y, 550, 20);
            g.DrawString("Toplam : " + _toplamTutar, tabloBaslikFont, Brushes.Black, x + 430, y + 5);
            y += 50;
            g.DrawString("Doktor ALİ KAYA", icerikFont, Brushes.Black, x + 350, y);
            g.DrawString(DateTime.Now.ToString("dd.MM.yyyy"), icerikFont, Brushes.Black, x + 350, y + 15);
        }

        private void YazdirForm_Load(object sender, EventArgs e)
        {
        }
    }
}