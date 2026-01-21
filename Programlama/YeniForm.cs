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
    public partial class YeniForm : Form
    {
        private TextBox txtDosyaNo, txtTC, txtAd, txtSoyad, txtDogumYeri, txtBabaAd, txtAnneAd, txtTelefon, txtYakinTelefon, txtKurumSicilNo, txtKurumAd, txtAdres;
        private DateTimePicker dtpDogumTarihi;
        private ComboBox cbCinsiyet, cbKanGrubu, cbMedeniHal;
        private Button btnYeni, btnKaydet, btnCikis, btnBul;

        public YeniForm()
        {
            this.Text = "Hasta Bilgileri";
            this.Size = new Size(820, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(191, 205, 219);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            ArayuzuHazirla();
        }

        private void ArayuzuHazirla()
        {
            Font boldFont = new Font("Arial", 9, FontStyle.Bold);
            GroupBox gb = new GroupBox() { Text = "Hasta Genel Bilgileri", Left = 15, Top = 10, Width = 770, Height = 460, Font = boldFont };

            int L1 = 20, I1 = 130;
            int L2 = 410, I2 = 540;

            gb.Controls.Add(new Label() { Text = "Dosya No", Left = L1, Top = 35, Width = 100 });
            txtDosyaNo = new TextBox() { Left = I1, Top = 32, Width = 120 };
            btnBul = new Button() { Text = "Bul", Left = 255, Top = 31, Width = 50, BackColor = Color.LightGray };
            btnBul.Click += (s, e) => HastaGetir();
            gb.Controls.Add(btnBul);

            gb.Controls.Add(new Label() { Text = "T.C. Kimlik No", Left = L2, Top = 35, Width = 120 });
            txtTC = new TextBox() { Left = I2, Top = 32, Width = 200, MaxLength = 11 };

            gb.Controls.Add(new Label() { Text = "Adı", Left = L1, Top = 70, Width = 100 });
            txtAd = new TextBox() { Left = I1, Top = 67, Width = 230 };

            gb.Controls.Add(new Label() { Text = "Soyadı", Left = L2, Top = 70, Width = 120 });
            txtSoyad = new TextBox() { Left = I2, Top = 67, Width = 200 };

            gb.Controls.Add(new Label() { Text = "Doğum Yeri", Left = L1, Top = 105, Width = 100 });
            txtDogumYeri = new TextBox() { Left = I1, Top = 102, Width = 230 };

            gb.Controls.Add(new Label() { Text = "Doğum Tarihi", Left = L2, Top = 105, Width = 120 });
            dtpDogumTarihi = new DateTimePicker() { Left = I2, Top = 102, Width = 200, Format = DateTimePickerFormat.Short };
            gb.Controls.Add(dtpDogumTarihi);

            gb.Controls.Add(new Label() { Text = "Baba Adı", Left = L1, Top = 140, Width = 100 });
            txtBabaAd = new TextBox() { Left = I1, Top = 137, Width = 230 };

            gb.Controls.Add(new Label() { Text = "Anne Adı", Left = L2, Top = 140, Width = 120 });
            txtAnneAd = new TextBox() { Left = I2, Top = 137, Width = 200 };

            gb.Controls.Add(new Label() { Text = "Cinsiyeti", Left = L1, Top = 175, Width = 100 });
            cbCinsiyet = new ComboBox() { Left = I1, Top = 172, Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            cbCinsiyet.Items.AddRange(new string[] { "Bay", "Bayan" });
            gb.Controls.Add(cbCinsiyet);

            gb.Controls.Add(new Label() { Text = "Kan Grubu", Left = 230, Top = 175, Width = 70 });
            cbKanGrubu = new ComboBox() { Left = 300, Top = 172, Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
            cbKanGrubu.Items.AddRange(new string[] { "A+", "A-", "B+", "B-", "0+", "0-", "AB+", "AB-" });
            gb.Controls.Add(cbKanGrubu);

            gb.Controls.Add(new Label() { Text = "Medeni Hali", Left = L2, Top = 175, Width = 100 });
            cbMedeniHal = new ComboBox() { Left = I2, Top = 172, Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            cbMedeniHal.Items.AddRange(new string[] { "Evli", "Bekar" });
            gb.Controls.Add(cbMedeniHal);

            gb.Controls.Add(new Label() { Text = "Adres", Left = L1, Top = 215, Width = 100 });
            txtAdres = new TextBox() { Left = I1, Top = 212, Width = 610, Height = 60, Multiline = true };

            gb.Controls.Add(new Label() { Text = "Telefon No", Left = L1, Top = 285, Width = 100 });
            txtTelefon = new TextBox() { Left = I1, Top = 282, Width = 230 };

            gb.Controls.Add(new Label() { Text = "Kurum Adı", Left = L2, Top = 320, Width = 120 });
            txtKurumAd = new TextBox() { Left = I2, Top = 317, Width = 200 };

            gb.Controls.AddRange(new Control[] { txtDosyaNo, txtTC, txtAd, txtSoyad, txtDogumYeri, txtBabaAd, txtAnneAd, txtAdres, txtTelefon, txtKurumAd });

            Panel pnlAlt = new Panel() { Dock = DockStyle.Bottom, Height = 80, BorderStyle = BorderStyle.FixedSingle };
            btnYeni = new Button() { Text = "Yeni", Left = 20, Top = 15, Width = 110, Height = 45, BackColor = Color.White };
            btnKaydet = new Button() { Text = "Kaydet", Left = 140, Top = 15, Width = 110, Height = 45, BackColor = Color.White, ForeColor = Color.Blue };
            btnCikis = new Button() { Text = "Çıkış", Left = 670, Top = 15, Width = 110, Height = 45, BackColor = Color.White };

            btnYeni.Click += (s, e) => FormuTemizle();
            btnKaydet.Click += BtnKaydet_Click;
            btnCikis.Click += (s, e) => this.Close();

            pnlAlt.Controls.AddRange(new Control[] { btnYeni, btnKaydet, btnCikis });

            this.Controls.Add(gb);
            this.Controls.Add(pnlAlt);
        }

        private void HastaGetir()
        {
            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM Hasta WHERE dosyano = @no";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@no", txtDosyaNo.Text);
                    SQLiteDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtAd.Text = dr["ad"].ToString();
                        txtSoyad.Text = dr["soyad"].ToString();
                        txtTC.Text = dr["tckimlik"].ToString();
                        txtDogumYeri.Text = dr["dogumyeri"].ToString();
                        txtBabaAd.Text = dr["babaadi"].ToString();
                        txtAdres.Text = dr["adres"].ToString();
                        txtTelefon.Text = dr["telefon"].ToString();
                        txtKurumAd.Text = dr["kurumadi"].ToString();
                        cbCinsiyet.Text = dr["cinsiyet"].ToString();
                        cbKanGrubu.Text = dr["kangrubu"].ToString();
                        cbMedeniHal.Text = dr["medenihal"].ToString();
                        if (dr["dogumtarihi"] != DBNull.Value)
                            dtpDogumTarihi.Value = Convert.ToDateTime(dr["dogumtarihi"]);
                    }
                    else { MessageBox.Show("Hasta bulunamadı!"); }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    string sql;
                    if (string.IsNullOrEmpty(txtDosyaNo.Text))
                        sql = "INSERT INTO Hasta (tckimlik, ad, soyad, dogumyeri, dogumtarihi, babaadi, cinsiyet, kangrubu, medenihal, adres, telefon, kurumadi) VALUES (@tc, @ad, @soyad, @dyeri, @dtarih, @baba, @cins, @kan, @medeni, @adres, @tel, @kurum)";
                    else
                        sql = "UPDATE Hasta SET tckimlik=@tc, ad=@ad, soyad=@soyad, dogumyeri=@dyeri, dogumtarihi=@dtarih, babaadi=@baba, cinsiyet=@cins, kangrubu=@kan, medenihal=@medeni, adres=@adres, telefon=@tel, kurumadi=@kurum WHERE dosyano=@no";

                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    if (!string.IsNullOrEmpty(txtDosyaNo.Text)) cmd.Parameters.AddWithValue("@no", txtDosyaNo.Text);
                    cmd.Parameters.AddWithValue("@tc", txtTC.Text);
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@dyeri", txtDogumYeri.Text);
                    cmd.Parameters.AddWithValue("@dtarih", dtpDogumTarihi.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@baba", txtBabaAd.Text);
                    cmd.Parameters.AddWithValue("@cins", cbCinsiyet.Text);
                    cmd.Parameters.AddWithValue("@kan", cbKanGrubu.Text);
                    cmd.Parameters.AddWithValue("@medeni", cbMedeniHal.Text);
                    cmd.Parameters.AddWithValue("@adres", txtAdres.Text);
                    cmd.Parameters.AddWithValue("@tel", txtTelefon.Text);
                    cmd.Parameters.AddWithValue("@kurum", txtKurumAd.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("İşlem başarıyla tamamlandı!", "SOHATS");
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void FormuTemizle()
        {
            txtDosyaNo.Clear(); txtTC.Clear(); txtAd.Clear(); txtSoyad.Clear(); txtAdres.Clear();
            txtDogumYeri.Clear(); txtBabaAd.Clear(); txtTelefon.Clear(); txtKurumAd.Clear();
            cbCinsiyet.SelectedIndex = -1; cbKanGrubu.SelectedIndex = -1; cbMedeniHal.SelectedIndex = -1;
            dtpDogumTarihi.Value = DateTime.Now;
        }
    }
}