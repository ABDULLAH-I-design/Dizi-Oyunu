
using System;
using System.Windows.Forms;

namespace DiziOyunu
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

   
        private void btnGiris_Click(object sender, EventArgs e)
        {
            string girilenKullaniciAdi = txtKullaniciAdi.Text.Trim();

            if (!Veritabani.GirisYap(girilenKullaniciAdi, txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                return;
            }

            Hide();

            FrmAnaMenu anaMenuFormu =
                new FrmAnaMenu(girilenKullaniciAdi);

            anaMenuFormu.ShowDialog();

            txtSifre.Clear();

            Show();
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            FrmKayit kayitFormu = new FrmKayit();

            if (kayitFormu.ShowDialog() == DialogResult.OK)
            {
                txtKullaniciAdi.Text =
                    kayitFormu.KaydedilenKullaniciAdi;
            }
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
        }
    }
}
