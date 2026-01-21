using System;
using System.Drawing;
using System.Windows.Forms;

namespace Programlama
{
    public partial class AnaForm : Form
    {
        private string _yetki;
        private MenuStrip ms;

        public AnaForm(string yetki)
        {
            this._yetki = yetki != null ? yetki.ToLower() : "user";

            this.Text = "Sağlık Ocağı Hasta Takip Sistemi (SOHATS)";
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;

            MenuleriOlustur();
        }

        private void MenuleriOlustur()
        {
            ms = new MenuStrip();
            ms.BackColor = Color.White;
            ms.Dock = DockStyle.Top;

            ToolStripMenuItem menuReferanslar = new ToolStripMenuItem("Referanslar");

            ToolStripMenuItem itemLogout = new ToolStripMenuItem("Logout");
            ToolStripMenuItem itemPoliTanitma = new ToolStripMenuItem("Poliklinik Tanıtma");
            ToolStripMenuItem itemKullaniciTanitma = new ToolStripMenuItem("Kullanıcı Tanıtma");
            ToolStripMenuItem itemReferansCikis = new ToolStripMenuItem("Çıkış");

            itemKullaniciTanitma.Click += (s, e) => {
                KullaniciTanitForm f = new KullaniciTanitForm();
                f.MdiParent = this; f.Show();
            };

            itemReferansCikis.Click += (s, e) => { Application.Exit(); };
            itemLogout.Click += (s, e) => { Application.Restart(); };

            itemPoliTanitma.Click += (s, e) => {
                PoliTanitmaForm f = new PoliTanitmaForm();
                f.MdiParent = this;
                f.Show();
            };

            menuReferanslar.DropDownItems.AddRange(new ToolStripItem[] {
                itemLogout,
                itemPoliTanitma,
                itemKullaniciTanitma,
                new ToolStripSeparator(),
                itemReferansCikis
            });

            ToolStripMenuItem menuHastaKabul = new ToolStripMenuItem("Hasta Kabul");

            ToolStripMenuItem itemHastaIslem = new ToolStripMenuItem("Hasta İşlemleri");
            itemHastaIslem.ShortcutKeys = Keys.F2;
            itemHastaIslem.Click += (s, e) => {
                HastaIslemForm f = new HastaIslemForm();
                f.MdiParent = this; f.Show();
            };

            menuHastaKabul.DropDownItems.Add(itemHastaIslem);

            ToolStripMenuItem menuRaporlar = new ToolStripMenuItem("Raporlar");

            if (this._yetki != "admin")
            {
                menuReferanslar.Visible = false;
            }

            ms.Items.Add(menuReferanslar);
            ms.Items.Add(menuHastaKabul);
            ms.Items.Add(menuRaporlar);

            menuRaporlar.Click += (s, e) => {
                RaporForm frmRapor = new RaporForm();
                frmRapor.Show();
            };

            this.MainMenuStrip = ms;
            this.Controls.Add(ms);
            ms.BringToFront();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
        }
    }
}