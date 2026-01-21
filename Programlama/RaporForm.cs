using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programlama
{
    public partial class RaporForm : Form
    {
        private DataGridView dgvRapor;
        private DateTimePicker dtpBaslangic, dtpBitis;
        private RadioButton rbTaburcuOlmus, rbTaburcuOlmamis, rbHepsi;
        private Button btnSorgula, btnTemizle, btnYazdir, btnCikis;

        public RaporForm()
        {
            this.Text = "SOHATS - Raporlar";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(191, 205, 219);

            ArayuzuHazirla();
        }

        private void ArayuzuHazirla()
        {
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 130, BorderStyle = BorderStyle.FixedSingle };

            Label lblBas = new Label { Text = "Başlangıç Tarihi", Left = 15, Top = 20, Width = 100 };
            dtpBaslangic = new DateTimePicker { Left = 120, Top = 17, Width = 110, Format = DateTimePickerFormat.Short };
            dtpBaslangic.Value = new DateTime(2005, 1, 1);

            Label lblBit = new Label { Text = "Bitiş Tarihi", Left = 15, Top = 50, Width = 100 };
            dtpBitis = new DateTimePicker { Left = 120, Top = 47, Width = 110, Format = DateTimePickerFormat.Short };

            rbTaburcuOlmus = new RadioButton { Text = "Taburcu olmuş", Left = 250, Top = 15, Width = 120 };
            rbTaburcuOlmamis = new RadioButton { Text = "Taburcu olmamış", Left = 250, Top = 40, Width = 130 };
            rbHepsi = new RadioButton { Text = "Hepsi", Left = 250, Top = 65, Width = 80, Checked = true };

            btnSorgula = new Button { Text = "Sorgula", Left = 400, Top = 15, Width = 80, Height = 65, BackColor = Color.LightSkyBlue };
            btnTemizle = new Button { Text = "Temizle", Left = 485, Top = 15, Width = 80, Height = 65 };
            btnYazdir = new Button { Text = "Yazdır", Left = 570, Top = 15, Width = 80, Height = 65 };
            btnCikis = new Button { Text = "Çıkış", Left = 830, Top = 15, Width = 80, Height = 65 };

            pnlUst.Controls.AddRange(new Control[] { lblBas, dtpBaslangic, lblBit, dtpBitis, rbTaburcuOlmus, rbTaburcuOlmamis, rbHepsi, btnSorgula, btnTemizle, btnYazdir, btnCikis });

            dgvRapor = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.Gray,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            this.Controls.Add(dgvRapor);
            this.Controls.Add(pnlUst);

            btnSorgula.Click += (s, e) => VerileriSorgula();
            btnTemizle.Click += (s, e) => { dgvRapor.DataSource = null; rbHepsi.Checked = true; };
            btnCikis.Click += (s, e) => this.Close();

            btnYazdir.Click += (s, e) => {
                if (dgvRapor.DataSource is DataTable dt && dt.Rows.Count > 0)
                {
                    new Yazdir2Form(dt, "Genel Rapor");
                }
                else
                {
                    MessageBox.Show("Yazdırılacak veri bulunamadı!");
                }
            };
        }

        private void VerileriSorgula()
        {
            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();

                    string sql = @"
                SELECT DISTINCT
                    H.dosyano as [dosyano], 
                    H.ad as [ad], 
                    H.soyad as [soyad], 
                    S.sevktarihi as [sevktarihi], 
                    S.poliklinik as [poliklinik],
                    I.drkodu as [drkodu] 
                FROM Sevk S
                INNER JOIN Hasta H ON S.dosyano = H.dosyano
                LEFT JOIN Islemler I ON S.dosyano = I.dosyano 
                WHERE S.sevktarihi BETWEEN @bas AND @bit";

                    if (rbTaburcuOlmus.Checked)
                        sql += " AND S.taburcudurumu = 'Evet'";
                    else if (rbTaburcuOlmamis.Checked)
                        sql += " AND S.taburcudurumu = 'Hayır'";

                    SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@bas", dtpBaslangic.Value.ToString("yyyy-MM-dd"));
                    da.SelectCommand.Parameters.AddWithValue("@bit", dtpBitis.Value.ToString("yyyy-MM-dd"));

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRapor.DataSource = dt;

                    if (dt.Rows.Count == 0) MessageBox.Show("Kayıt bulunamadı.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SQL Hatası: " + ex.Message);
                }
            }
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
        }
    }
}