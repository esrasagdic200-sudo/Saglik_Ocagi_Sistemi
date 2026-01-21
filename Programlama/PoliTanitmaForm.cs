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
    public partial class PoliTanitmaForm : Form
    {
        private ComboBox cbPoliklinikAdi;
        private CheckBox chkGecerli;
        private TextBox txtAciklama;
        private Panel pnlDetay;
        private Button btnGuncelle, btnSil, btnCikis;

        public PoliTanitmaForm()
        {
            this.Text = "SOHATS - Poliklinik Tanıtma";
            this.Size = new Size(350, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(191, 205, 219);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            AnaArayuzuHazirla();
        }

        private void AnaArayuzuHazirla()
        {
            Label lbl = new Label() { Text = "Poliklinik Adı", Left = 20, Top = 20, Width = 80, Font = new Font("Arial", 8, FontStyle.Bold) };

            cbPoliklinikAdi = new ComboBox() { Left = 110, Top = 18, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            PoliklinikleriYukle();

            cbPoliklinikAdi.SelectedIndexChanged += (s, e) => DetaylariGoster();

            this.Controls.Add(lbl);
            this.Controls.Add(cbPoliklinikAdi);
        }

        private void PoliklinikleriYukle()
        {
            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT poliklinikadi FROM Poliklinik ORDER BY poliklinikadi ASC";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    SQLiteDataReader dr = cmd.ExecuteReader();

                    cbPoliklinikAdi.Items.Clear();
                    while (dr.Read())
                    {
                        cbPoliklinikAdi.Items.Add(dr["poliklinikadi"].ToString());
                    }

                    if (cbPoliklinikAdi.Items.Count > 0)
                        cbPoliklinikAdi.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Poliklinikler yüklenirken hata oluştu: " + ex.Message);
                }
            }
        }

        private void DetaylariGoster()
        {
            this.Size = new Size(350, 350);

            if (pnlDetay == null)
            {
                pnlDetay = new Panel() { Left = 0, Top = 50, Width = 350, Height = 250 };

                chkGecerli = new CheckBox() { Text = "Geçerli / Geçersiz", Left = 110, Top = 5, Width = 150, Checked = true };

                Label lblAciklama = new Label() { Text = "Açıklama", Left = 20, Top = 35, Font = new Font("Arial", 8, FontStyle.Bold) };
                txtAciklama = new TextBox() { Left = 20, Top = 55, Width = 290, Height = 100, Multiline = true };

                btnGuncelle = new Button() { Text = "Güncelle", Left = 20, Top = 170, Width = 80, ForeColor = Color.Green, Font = new Font("Arial", 8, FontStyle.Bold) };
                btnSil = new Button() { Text = "Sil", Left = 110, Top = 170, Width = 80, ForeColor = Color.Red, Font = new Font("Arial", 8, FontStyle.Bold) };
                btnCikis = new Button() { Text = "Çıkış", Left = 230, Top = 170, Width = 80, Font = new Font("Arial", 8, FontStyle.Bold) };

                btnCikis.Click += (s, e) => this.Close();

                pnlDetay.Controls.AddRange(new Control[] { chkGecerli, lblAciklama, txtAciklama, btnGuncelle, btnSil, btnCikis });
                this.Controls.Add(pnlDetay);
            }

            txtAciklama.Text = cbPoliklinikAdi.Text + " hakkında detaylı bilgiler...";
        }

        private void PoliTanitmaForm_Load(object sender, EventArgs e)
        {
        }
    }
}