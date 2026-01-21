using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;
using ComboBox = System.Windows.Forms.ComboBox;
using TextBox = System.Windows.Forms.TextBox;

namespace Programlama
{
    public partial class HastaIslemForm : Form
    {
        private TextBox txtDosyaNo, txtAd, txtSoyad, txtKurum, txtMiktar, txtBirimFiyat, txtToplamTutar;
        private ComboBox cbPoliklinik, cbYapilanIslem, cbDrKodu, cbOnceki;
        private DateTimePicker dtpSevkTarihi;
        private DataGridView dgvIslemler;
        private Button btnBul, btnGit, btnHastaBilgileri, btnEkle, btnYeni, btnSecSil, btnTaburcu, btnYazdir, btnBaskiOnizleme, btnCikis;

        private PrintDocument printDoc = new PrintDocument();

        public HastaIslemForm()
        {
            this.Text = "Hasta İşlemleri";
            this.Size = new Size(950, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(191, 205, 219);

            ArayuzuHazirla();
            IslemVeFiyatlariYukle();
            DoktorKodlariniYukle();
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void ArayuzuHazirla()
        {
            Panel pnlUst = new Panel() { Dock = DockStyle.Top, Height = 110, BorderStyle = BorderStyle.FixedSingle };

            Label lblDosya = new Label() { Text = "Dosya No", Left = 10, Top = 15, Width = 70 };
            txtDosyaNo = new TextBox() { Left = 85, Top = 12, Width = 100 };

            btnBul = new Button() { Text = "Bul", Left = 190, Top = 11, Width = 50, BackColor = Color.LightGray };
            btnBul.Click += btnBul_Click;

            Label lblSevk = new Label() { Text = "Sevk Tarihi", Left = 10, Top = 45, Width = 70 };
            dtpSevkTarihi = new DateTimePicker() { Left = 85, Top = 42, Width = 100, Format = DateTimePickerFormat.Short };

            Label lblOnceki = new Label() { Text = "Önceki İşlemler", Left = 10, Top = 75, Width = 80 };
            cbOnceki = new ComboBox() { Left = 95, Top = 72, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            btnGit = new Button() { Text = "Git", Left = 190, Top = 71, Width = 50, BackColor = Color.LightGray };

            Label lblHastaAd = new Label() { Text = "Hasta Adı", Left = 260, Top = 15, Width = 70 };
            txtAd = new TextBox() { Left = 330, Top = 12, Width = 150, ReadOnly = true };

            Label lblSoyad = new Label() { Text = "Soyadı", Left = 260, Top = 45, Width = 70 };
            txtSoyad = new TextBox() { Left = 330, Top = 42, Width = 150, ReadOnly = true };

            Label lblKurum = new Label() { Text = "Kurum Adı", Left = 260, Top = 75, Width = 70 };
            txtKurum = new TextBox() { Left = 330, Top = 72, Width = 150, ReadOnly = true };

            Label lblSlogan = new Label() { Text = "Sağlık Ocağı Hasta Takip Sistemi", Left = 500, Top = 15, Width = 200, Font = new Font("Arial", 9, FontStyle.Bold) };

            btnHastaBilgileri = new Button() { Text = "Hasta Bilgileri", Left = 500, Top = 40, Width = 180, Height = 40, BackColor = Color.LightGray };
            btnHastaBilgileri.Click += (s, e) => { new YeniForm().Show(); };

            pnlUst.Controls.AddRange(new Control[] { lblDosya, txtDosyaNo, btnBul, lblSevk, dtpSevkTarihi, lblOnceki, cbOnceki, btnGit, lblHastaAd, txtAd, lblSoyad, txtSoyad, lblKurum, txtKurum, lblSlogan, btnHastaBilgileri });

            Panel pnlIslem = new Panel() { Top = 115, Left = 0, Width = 950, Height = 55, BackColor = Color.FromArgb(191, 205, 219) };

            Label l1 = new Label() { Text = "Poliklinik", Left = 10, Top = 2, Width = 120 };
            cbPoliklinik = new ComboBox() { Left = 10, Top = 22, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbPoliklinik.Items.AddRange(new string[] { "Dahiliye", "Göz", "KBB", "Kardiyoloji" });

            Label l2 = new Label() { Text = "SIRA NO", Left = 140, Top = 2, Width = 60 };
            TextBox txtSiraNo = new TextBox() { Left = 140, Top = 22, Width = 60, ReadOnly = true, Text = "1" };

            Label l3 = new Label() { Text = "Yapılan İşlem", Left = 210, Top = 2, Width = 200 };
            cbYapilanIslem = new ComboBox() { Left = 210, Top = 22, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label l4 = new Label() { Text = "Dr. Kodu", Left = 420, Top = 2, Width = 70 };
            cbDrKodu = new ComboBox() { Left = 420, Top = 22, Width = 70, DropDownStyle = ComboBoxStyle.DropDownList };

            Label l5 = new Label() { Text = "Miktar", Left = 500, Top = 2, Width = 50 };
            txtMiktar = new TextBox() { Left = 500, Top = 22, Width = 50, Text = "1" };

            Label l6 = new Label() { Text = "Birim Fiyat", Left = 560, Top = 2, Width = 80 };
            txtBirimFiyat = new TextBox() { Left = 560, Top = 22, Width = 80 };

            btnEkle = new Button() { Text = "Ekle", Left = 650, Top = 18, Width = 85, Height = 30, BackColor = Color.LightBlue };
            btnEkle.Click += BtnEkle_Click;

            pnlIslem.Controls.AddRange(new Control[] { l1, cbPoliklinik, l2, txtSiraNo, l3, cbYapilanIslem, l4, cbDrKodu, l5, txtMiktar, l6, txtBirimFiyat, btnEkle });

            dgvIslemler = new DataGridView()
            {
                Left = 10,
                Top = 175,
                Width = 915,
                Height = 300,
                BackgroundColor = Color.Gray,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvIslemler.Columns.Add("POLIKLINIK", "POLİKLİNİK");
            dgvIslemler.Columns.Add("SIRANO", "SIRA NO");
            dgvIslemler.Columns.Add("SAAT", "SAAT");
            dgvIslemler.Columns.Add("ISLEM", "YAPILAN İŞLEM");
            dgvIslemler.Columns.Add("DRKODU", "DR.KODU");
            dgvIslemler.Columns.Add("MIKTAR", "MİKTAR");
            dgvIslemler.Columns.Add("FIYAT", "BİRİM FİYATI");

            int altY = 485;
            txtToplamTutar = new TextBox()
            {
                Left = 600,
                Top = altY,
                Width = 325,
                Height = 40,
                ReadOnly = true,
                BackColor = Color.DarkBlue,
                ForeColor = Color.White,
                Font = new Font("Arial", 16, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right
            };
            txtToplamTutar.Text = "Toplam Tutar : 0 YTL";

            int btnY = 535;
            btnYeni = new Button() { Text = "Yeni", Left = 10, Top = btnY, Width = 75, Height = 45 };
            btnSecSil = new Button() { Text = "Seç - Sil", Left = 90, Top = btnY, Width = 75, Height = 45, ForeColor = Color.Red };
            btnTaburcu = new Button() { Text = "Taburcu", Left = 170, Top = btnY, Width = 75, Height = 45 };
            btnYazdir = new Button() { Text = "Yazdır", Left = 250, Top = btnY, Width = 75, Height = 45 };
            btnBaskiOnizleme = new Button() { Text = "Baskı Önizleme", Left = 330, Top = btnY, Width = 100, Height = 45 };
            btnCikis = new Button() { Text = "Çıkış", Left = 850, Top = btnY, Width = 75, Height = 45 };

            btnCikis.Click += (s, e) => this.Close();
            btnSecSil.Click += BtnSecSil_Click;
            btnYeni.Click += (s, e) =>
            {
                YeniForm yeniSayfa = new YeniForm();
                yeniSayfa.Show();
            };
            txtDosyaNo.KeyDown += TxtDosyaNo_KeyDown;
            btnBaskiOnizleme.Click += (s, e) => {
                string adSoyad = txtAd.Text + " " + txtSoyad.Text;
                string toplam = txtToplamTutar.Text.Replace("Toplam Tutar : ", "");
                YazdirForm frmYazdir = new YazdirForm(dgvIslemler, adSoyad, toplam);
                frmYazdir.ShowDialog();
            };

            btnYazdir.Click += (s, e) => {
                if (dgvIslemler.Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    foreach (DataGridViewColumn col in dgvIslemler.Columns)
                    {
                        dt.Columns.Add(col.Name);
                    }

                    foreach (DataGridViewRow row in dgvIslemler.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            DataRow dr = dt.NewRow();
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                dr[cell.ColumnIndex] = cell.Value;
                            }
                            dt.Rows.Add(dr);
                        }
                    }

                    string raporBasligi = txtAd.Text + " " + txtSoyad.Text + " - Hasta İşlemleri";
                    new Yazdir2Form(dt, raporBasligi);
                }
                else
                {
                    MessageBox.Show("Yazdırılacak işlem bulunamadı!");
                }
            };

            btnTaburcu.Click += (s, e) => {
                string dosyaNo = txtDosyaNo.Text;
                string sevkTarihi = dtpSevkTarihi.Value.ToShortDateString();
                string toplamTutar = txtToplamTutar.Text.Replace("Toplam Tutar : ", "");

                TabForm frmTaburcu = new TabForm(dosyaNo, sevkTarihi, toplamTutar);

                if (frmTaburcu.ShowDialog() == DialogResult.OK)
                {
                    FormuTemizle();
                    MessageBox.Show("Hasta başarıyla taburcu edildi.");
                }
            };

            btnGit.Click += (s, e) => {
                if (cbOnceki.SelectedItem != null)
                {
                    string secilen = cbOnceki.SelectedItem.ToString();
                    if (secilen != "Kayıt Yok")
                    {
                        GecmisIslemleriTariheGoreYukle(secilen);
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen önce listeden bir tarih seçin.");
                }
            };

            this.Controls.AddRange(new Control[] { pnlUst, pnlIslem, dgvIslemler, txtToplamTutar, btnYeni, btnSecSil, btnTaburcu, btnYazdir, btnBaskiOnizleme, btnCikis });
        }

        private void IslemVeFiyatlariYukle()
        {
            cbYapilanIslem.Items.Add(new { Isim = "Muayene", Fiyat = 150 });
            cbYapilanIslem.Items.Add(new { Isim = "Röntgen", Fiyat = 450 });
            cbYapilanIslem.Items.Add(new { Isim = "Kan Tahlili", Fiyat = 120 });
            cbYapilanIslem.DisplayMember = "Isim";

            cbYapilanIslem.SelectedIndexChanged += (s, e) => {
                dynamic item = cbYapilanIslem.SelectedItem;
                if (item != null) txtBirimFiyat.Text = item.Fiyat.ToString();
            };
        }

        private void SevkTarihleriniDoldur()
        {
            if (string.IsNullOrEmpty(txtDosyaNo.Text)) return;

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    cbOnceki.Items.Clear();

                    string sql = "SELECT DISTINCT sevktarihi FROM Sevk WHERE dosyano = @no ORDER BY sevktarihi DESC";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@no", txtDosyaNo.Text);

                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string hamTarih = dr["sevktarihi"].ToString();
                            if (DateTime.TryParse(hamTarih, out DateTime dt))
                            {
                                string formatliTarih = dt.ToString("dd.MM.yyyy");

                                if (!cbOnceki.Items.Contains(formatliTarih))
                                {
                                    cbOnceki.Items.Add(formatliTarih);
                                }
                            }
                        }
                    }

                    if (cbOnceki.Items.Count > 0)
                    {
                        cbOnceki.SelectedIndex = 0;
                    }
                    else
                    {
                        cbOnceki.Items.Add("Kayıt Yok");
                        cbOnceki.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sevk tarihleri yüklenirken hata oluştu: " + ex.Message);
                }
            }
        }

        private void GecmisIslemleriTariheGoreYukle(string gelenTarih)
        {
            if (string.IsNullOrEmpty(txtDosyaNo.Text) || gelenTarih == "Kayıt Yok") return;

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    dgvIslemler.Rows.Clear();

                    string sql = @"SELECT poliklinik, yapilanislem, drkodu, miktar, birimfiyat 
                               FROM Islemler 
                               WHERE CAST(dosyano AS TEXT) = @no AND sevktarihi = @tarih";

                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@no", txtDosyaNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@tarih", gelenTarih);

                    SQLiteDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        dgvIslemler.Rows.Add(
                            dr["poliklinik"].ToString(),
                            "1",
                            "-",
                            dr["yapilanislem"].ToString(),
                            dr["drkodu"].ToString(),
                            dr["miktar"].ToString(),
                            dr["birimfiyat"].ToString()
                        );
                    }
                    ToplamHesapla();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void DoktorKodlariniYukle()
        {
            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT drkodu FROM Doktor ORDER BY drkodu ASC";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    SQLiteDataReader dr = cmd.ExecuteReader();

                    cbDrKodu.Items.Clear();
                    while (dr.Read())
                    {
                        cbDrKodu.Items.Add(dr["drkodu"].ToString());
                    }

                    if (cbDrKodu.Items.Count > 0) cbDrKodu.SelectedIndex = 0;
                }
                catch (Exception ex) { MessageBox.Show("Doktorlar yüklenemedi: " + ex.Message); }
            }
        }

        private void HastaBilgileriniGetir()
        {
            if (string.IsNullOrEmpty(txtDosyaNo.Text)) return;

            using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT ad, soyad, kurumadi FROM Hasta WHERE dosyano = @no";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@no", txtDosyaNo.Text);
                    SQLiteDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtAd.Text = dr["ad"].ToString();
                        txtSoyad.Text = dr["soyad"].ToString();
                        txtKurum.Text = dr["kurumadi"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Hasta bulunamadı!");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            BulForm frmBul = new BulForm();
            if (frmBul.ShowDialog() == DialogResult.OK)
            {
                txtDosyaNo.Text = frmBul.SecilenDosyaNo;
                HastaBilgileriniGetir();
            }
            SevkTarihleriniDoldur();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string saat = DateTime.Now.ToString("HH:mm");
                dgvIslemler.Rows.Add(cbPoliklinik.Text, "1", saat, cbYapilanIslem.Text, cbDrKodu.Text, txtMiktar.Text, txtBirimFiyat.Text);
                ToplamHesapla();

                using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Islemler (dosyano, sevktarihi, poliklinik, yapilanislem, drkodu, miktar, birimfiyat) 
                               VALUES (@dosya, @tarih, @poli, @islem, @dr, @mik, @fiyat)";

                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@dosya", txtDosyaNo.Text);
                    cmd.Parameters.AddWithValue("@tarih", dtpSevkTarihi.Value.ToString("dd.MM.yyyy"));
                    cmd.Parameters.AddWithValue("@poli", cbPoliklinik.Text);
                    cmd.Parameters.AddWithValue("@islem", cbYapilanIslem.Text);
                    cmd.Parameters.AddWithValue("@dr", cbDrKodu.Text);
                    cmd.Parameters.AddWithValue("@mik", txtMiktar.Text);
                    cmd.Parameters.AddWithValue("@fiyat", txtBirimFiyat.Text);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message); }
        }

        private void ToplamHesapla()
        {
            decimal toplam = 0;
            foreach (DataGridViewRow row in dgvIslemler.Rows)
                toplam += Convert.ToDecimal(row.Cells["FIYAT"].Value) * Convert.ToDecimal(row.Cells["MIKTAR"].Value);

            txtToplamTutar.Text = "Toplam Tutar : " + toplam.ToString("N0") + " YTL";
        }

        private void BtnSecSil_Click(object sender, EventArgs e)
        {
            if (dgvIslemler.SelectedRows.Count > 0)
            {
                dgvIslemler.Rows.RemoveAt(dgvIslemler.SelectedRows[0].Index);
                ToplamHesapla();
            }
        }

        private void TxtDosyaNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=sohats.db;Version=3;"))
                {
                    try
                    {
                        conn.Open();
                        string sql = "SELECT ad, soyad, kurumadi FROM Hasta WHERE dosyano = @no";
                        SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@no", txtDosyaNo.Text);
                        SQLiteDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            txtAd.Text = dr["ad"].ToString();
                            txtSoyad.Text = dr["soyad"].ToString();
                            txtKurum.Text = dr["kurumadi"].ToString();
                        }
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                    SevkTarihleriniDoldur();
                }
            }
        }

        private void FormuTemizle()
        {
            txtDosyaNo.Clear(); txtAd.Clear(); txtSoyad.Clear(); txtKurum.Clear();
            dgvIslemler.Rows.Clear();
            txtToplamTutar.Text = "Toplam Tutar : 0 YTL";
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString("HASTA SEVK RAPORU", new Font("Arial", 14), Brushes.Black, 100, 100);
        }
    }
}