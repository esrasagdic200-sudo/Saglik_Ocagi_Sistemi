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
    public partial class KullaniciTanitForm : Form
    {
        private ComboBox cbKullaniciKodu;
        private Button btnYeniEkle;
        private string connectionString = "Data Source=sohats.db;Version=3;";

        public KullaniciTanitForm()
        {
            InitializeComponent();
            FormuHazirla();
        }

        private void FormuHazirla()
        {
            this.Text = "SOHATS - Kullanıcı Tanıtma";
            this.Size = new Size(380, 220);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(191, 205, 219);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            ArayuzuHazirla();
            KullanicilariYukle();
        }

        public KullaniciTanitForm(string secilenKod)
        {
            this.Text = "SOHATS - Kullanıcı Tanıtma";
            this.Size = new Size(380, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(191, 205, 219);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            ArayuzuHazirla();
            KullanicilariYukle();
        }

        private void ArayuzuHazirla()
        {
            Label lbl = new Label()
            {
                Text = "Kullanıcı Kodu",
                Left = 20,
                Top = 40,
                Width = 110,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };

            cbKullaniciKodu = new ComboBox()
            {
                Left = 140,
                Top = 38,
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDown
            };

            btnYeniEkle = new Button()
            {
                Text = "Yeni Kullanıcı Ekle",
                Left = 100,
                Top = 90,
                Width = 160,
                Height = 40,
                BackColor = Color.Silver,
                ForeColor = Color.DarkGreen,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            btnYeniEkle.Click += (s, e) =>
            {
                string secilenKod = cbKullaniciKodu.Text.Trim();

                if (!string.IsNullOrEmpty(secilenKod))
                {
                    YeniForm frm = new YeniForm();

                    if (this.MdiParent != null)
                    {
                        frm.MdiParent = this.MdiParent;
                    }

                    this.Close();
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("Lütfen önce bir kullanıcı kodu giriniz!");
                }
            };

            this.Controls.Add(lbl);
            this.Controls.Add(cbKullaniciKodu);
            this.Controls.Add(btnYeniEkle);
        }

        private void KullanicilariYukle()
        {
            cbKullaniciKodu.Items.Clear();
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT kullanicikodu FROM Kullanicilar";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    SQLiteDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        cbKullaniciKodu.Items.Add(dr["kullanicikodu"].ToString());
                    }
                }
            }
            catch
            {
                cbKullaniciKodu.Items.AddRange(new string[] { "admin", "doktor1", "vezne2", "bashekim" });
            }
        }
    }
}