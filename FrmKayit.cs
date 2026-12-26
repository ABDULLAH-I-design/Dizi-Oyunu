
using System;
using System.Windows.Forms;

namespace DiziOyunu
{
    public partial class FrmKayit : Form
    {
        public string KaydedilenKullaniciAdi { get; private set; }

        public FrmKayit()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string girilenKullaniciAdi = txtKullaniciAdi.Text.Trim();

            if (girilenKullaniciAdi == "" || txtSifre.Text.Length < 4)
            {
                MessageBox.Show("Ad boş olamaz, şifre en az 4 karakter olmalı.");
            }
            else if (!Veritabani.KayitOl(girilenKullaniciAdi, txtSifre.Text))
            {
                MessageBox.Show("Bu kullanıcı adı alınmış.");
            }
            else
            {
                KaydedilenKullaniciAdi = girilenKullaniciAdi;

                MessageBox.Show("Kayıt başarılı!");

                DialogResult = DialogResult.OK;
            }
        }

        private void FrmKayit_Load(object sender, EventArgs e)
        {
        }
    }
}
