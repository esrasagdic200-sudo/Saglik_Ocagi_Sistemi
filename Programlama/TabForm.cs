using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programlama
{
    public partial class TabForm : Form
    {
        public TabForm(string dosyaNo, string sevkTarihi, string toplam)
        {
            this.Text = "SOHATS - Taburcu";
            this.Size = new Size(300, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.FromArgb(191, 205, 219);

            Label lbl1 = new Label() { Text = "Dosya No:", Left = 20, Top = 20, Width = 80 };
            TextBox txtDosya = new TextBox() { Left = 100, Top = 17, Width = 150, Text = dosyaNo, ReadOnly = true };

            Label lbl2 = new Label() { Text = "Sevk Tarihi:", Left = 20, Top = 50, Width = 80 };
            DateTimePicker dtpSevk = new DateTimePicker() { Left = 100, Top = 47, Width = 150, Enabled = false };
            dtpSevk.Value = DateTime.Parse(sevkTarihi);

            Label lbl3 = new Label() { Text = "Çıkış Tarihi:", Left = 20, Top = 80, Width = 80 };
            DateTimePicker dtpCikis = new DateTimePicker() { Left = 100, Top = 77, Width = 150 };

            Label lbl4 = new Label() { Text = "Ödeme Şekli:", Left = 20, Top = 110, Width = 80 };
            ComboBox cbOdeme = new ComboBox() { Left = 100, Top = 107, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbOdeme.Items.AddRange(new string[] { "Nakit", "Kredi Kartı - taksitli", "Kredi Kartı - Tek Çekim", "Çek", "Senet" });
            cbOdeme.SelectedIndex = 0;

            Label lbl5 = new Label() { Text = "Toplam Tutar:", Left = 20, Top = 140, Width = 80 };
            TextBox txtTop = new TextBox() { Left = 100, Top = 137, Width = 150, Text = toplam, ReadOnly = true };

            Button btnVazgec = new Button() { Text = "Vazgeç", Left = 20, Top = 180, Width = 80 };
            Button btnKaydet = new Button() { Text = "Kaydet", Left = 170, Top = 180, Width = 80 };

            btnVazgec.Click += (s, e) => this.Close();
            btnKaydet.Click += (s, e) => {
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { lbl1, txtDosya, lbl2, dtpSevk, lbl3, dtpCikis, lbl4, cbOdeme, lbl5, txtTop, btnVazgec, btnKaydet });
        }

        private void TabForm_Load(object sender, EventArgs e)
        {
        }
    }
}