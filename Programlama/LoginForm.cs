using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace Programlama
{
    public partial class LoginForm : Form
    {
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGiris, btnTemizle, btnCikis;

        public LoginForm()
        {
            this.Text = "SOHATS - Login";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lblUser = new Label() { Text = "Kullanıcı Adı", Left = 30, Top = 30, Width = 100 };
            txtKullaniciAdi = new TextBox() { Left = 130, Top = 30, Width = 150 };

            Label lblPass = new Label() { Text = "Şifre", Left = 30, Top = 70, Width = 100 };
            txtSifre = new TextBox() { Left = 130, Top = 70, Width = 150, PasswordChar = '*' };

            btnGiris = new Button() { Text = "Giriş", Left = 30, Top = 120, Width = 80, BackColor = Color.LightGreen };
            btnTemizle = new Button() { Text = "Temizle", Left = 120, Top = 120, Width = 80, BackColor = Color.Yellow };
            btnCikis = new Button() { Text = "Çıkış", Left = 210, Top = 120, Width = 80, BackColor = Color.Tomato };

            btnGiris.Click += BtnGiris_Click;
            btnTemizle.Click += (s, e) => { txtKullaniciAdi.Clear(); txtSifre.Clear(); };
            btnCikis.Click += (s, e) => Application.Exit();

            this.Controls.AddRange(new Control[] { lblUser, txtKullaniciAdi, lblPass, txtSifre, btnGiris, btnTemizle, btnCikis });
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string dbPath = System.IO.Path.Combine(Application.StartupPath, "sohats.db");
            string connectionString = $"Data Source={dbPath};Version=3;";

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string sql = "SELECT yetki FROM Kullanici WHERE kullaniciadi=@user AND sifre=@pass";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", txtKullaniciAdi.Text);
                        cmd.Parameters.AddWithValue("@pass", txtSifre.Text);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            AnaForm ana = new AnaForm(result.ToString());
                            ana.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Yanlış kullanıcı adı ve/veya şifre!", "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"SQLite Hatası: {ex.Message}\nDosya Yolu: {dbPath}", "Bağlantı Hatası");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Genel Hata: {ex.Message}", "Hata");
            }
        }
    }
}