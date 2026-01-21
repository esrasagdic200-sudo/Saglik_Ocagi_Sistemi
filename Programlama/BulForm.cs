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
    public partial class BulForm : Form
    {
        private ComboBox cbKriter;
        private TextBox txtAramaMetni;
        private Button btnBul;
        private DataGridView dgvListe;
        public string SecilenDosyaNo { get; private set; }

        public BulForm()
        {
            this.Text = "Hasta Arama";
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(191, 205, 219);

            ArayuzuHazirla();
        }

        private void ArayuzuHazirla()
        {
            Label lblKriter = new Label() { Text = "Arama Kriteri:", Left = 20, Top = 23, Width = 90, Font = new Font("Arial", 9, FontStyle.Bold) };
            cbKriter = new ComboBox() { Left = 115, Top = 20, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbKriter.Items.AddRange(new string[] { "Dosya No", "Ad", "Soyad", "T.C. Kimlik No" });
            cbKriter.SelectedIndex = 0;

            txtAramaMetni = new TextBox() { Left = 245, Top = 20, Width = 250 };

            btnBul = new Button() { Text = "Bul", Left = 505, Top = 18, Width = 80, Height = 30, BackColor = Color.LightGray, Font = new Font("Arial", 9, FontStyle.Bold) };
            btnBul.Click += BtnBul_Click;

            dgvListe = new DataGridView()
            {
                Left = 20,
                Top = 65,
                Width = 645,
                Height = 280,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvListe.CellDoubleClick += DgvListe_CellDoubleClick;

            Button btnSec = new Button() { Text = "Seç ve Kapat", Left = 545, Top = 355, Width = 120, Height = 40, BackColor = Color.White };
            btnSec.Click += DgvListe_CellDoubleClick;

            this.Controls.AddRange(new Control[] { lblKriter, cbKriter, txtAramaMetni, btnBul, dgvListe, btnSec });
        }

        private void BtnBul_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    string alan = "dosyano";
                    if (cbKriter.Text == "Ad") alan = "ad";
                    else if (cbKriter.Text == "Soyad") alan = "soyad";
                    else if (cbKriter.Text == "T.C. Kimlik No") alan = "tckimlik";

                    string sql = $"SELECT dosyano AS [DOSYA NO], ad AS [ADI], soyad AS [SOYADI], tckimlik AS [T.C. KİMLİK], kurumadi AS [KURUM ADI] FROM Hasta WHERE {alan} LIKE @text";

                    SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@text", "%" + txtAramaMetni.Text + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvListe.DataSource = dt;

                    if (dt.Rows.Count == 0) MessageBox.Show("Aranan kriterde kayıt bulunamadı.");
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void DgvListe_CellDoubleClick(object sender, EventArgs e)
        {
            if (dgvListe.SelectedRows.Count > 0)
            {
                SecilenDosyaNo = dgvListe.SelectedRows[0].Cells[0].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BulForm_Load(object sender, EventArgs e)
        {
        }
    }
}