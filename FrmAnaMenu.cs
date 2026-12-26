
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DiziOyunu
{
    public partial class FrmAnaMenu : Form
    {
        private readonly string aktifKullaniciAdi;

        public FrmAnaMenu(string kullaniciAdi)
        {
            InitializeComponent();

            aktifKullaniciAdi = kullaniciAdi;

            lblKarsilamaMesaji.Text = "Hoş geldin " + kullaniciAdi +
                                      "!\nÜstteki menüden bir seviye seç.";

            lblKarsilamaMesaji.Font =
                new Font("Segoe UI", 13, FontStyle.Bold);

            MenuStrip anaMenu = new MenuStrip();

            ToolStripMenuItem oyunMenusu =
                new ToolStripMenuItem("Oyun");

            oyunMenusu.DropDownItems.Add(
                "Seviye 1", null,
                (s, e) => OyunuBaslat(1)
            );

            oyunMenusu.DropDownItems.Add(
                "Seviye 2", null,
                (s, e) => OyunuBaslat(2)
            );

            anaMenu.Items.Add(oyunMenusu);

            anaMenu.Items.Add(
                "İstatistik", null,
                (s, e) => IstatistikleriGoster()
            );

            anaMenu.Items.Add(
                "Renk Seç", null,
                (s, e) => ArkaPlanRenginiSec()
            );

            anaMenu.Items.Add(
                "Çıkış Yap", null,
                (s, e) => OturumuKapat()
            );

            Controls.Add(anaMenu);
            MainMenuStrip = anaMenu;
        }

        private void OyunuBaslat(int seviyeNumarasi)
        {
            if (seviyeNumarasi == 2 &&
                Veritabani.EnYuksek(aktifKullaniciAdi, 1) < 60)
            {
                MessageBox.Show(
                    "Önce Seviye 1'de en az 60 puan al."
                );

                return;
            }

            FrmOyun oyunFormu = new FrmOyun(
                aktifKullaniciAdi,
                seviyeNumarasi
            );

            if (oyunFormu.ShowDialog() == DialogResult.OK)
            {
                lblKarsilamaMesaji.Text =
                    "Son puanın: " + oyunFormu.ToplamPuan;
            }
        }

        private void IstatistikleriGoster()
        {
            FrmIstatistik istatistikFormu =
                new FrmIstatistik(aktifKullaniciAdi);

            istatistikFormu.ShowDialog();
        }

        private void ArkaPlanRenginiSec()
        {
            ColorDialog renkSecici = new ColorDialog();

            if (renkSecici.ShowDialog() == DialogResult.OK)
            {
                BackColor = renkSecici.Color;
            }
        }

        private void OturumuKapat()
        {
            DialogResult cikisOnayi = MessageBox.Show(
                "Çıkış yapmak istiyor musun?",
                "Çıkış",
                MessageBoxButtons.YesNo
            );

            if (cikisOnayi == DialogResult.Yes)
            {
                Close();
            }
        }

        private void lblHosgeldin_Click(object sender, EventArgs e)
        {
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
