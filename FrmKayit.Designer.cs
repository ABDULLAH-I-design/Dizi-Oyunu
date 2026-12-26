
using System.Drawing;
using System.Windows.Forms;

namespace DiziOyunu
{
    partial class FrmKayit
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnKaydiTamamla;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnKaydiTamamla = new Button();

            SuspendLayout();

            // lblKullaniciAdi
            lblKullaniciAdi.Location = new Point(30, 33);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(100, 25);
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";

            // txtKullaniciAdi
            txtKullaniciAdi.Location = new Point(140, 30);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(170, 27);
            txtKullaniciAdi.TabIndex = 1;

            // lblSifre
            lblSifre.Location = new Point(30, 78);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(100, 25);
            lblSifre.TabIndex = 2;
            lblSifre.Text = "Şifre:";

            // txtSifre
            txtSifre.Location = new Point(140, 75);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(170, 27);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;

            // btnKaydiTamamla
            btnKaydiTamamla.BackColor = Color.SteelBlue;
            btnKaydiTamamla.ForeColor = Color.White;
            btnKaydiTamamla.Location = new Point(140, 130);
            btnKaydiTamamla.Name = "btnKaydiTamamla";
            btnKaydiTamamla.Size = new Size(170, 40);
            btnKaydiTamamla.TabIndex = 4;
            btnKaydiTamamla.Text = "Kaydet";
            btnKaydiTamamla.UseVisualStyleBackColor = false;
            btnKaydiTamamla.Click += btnKaydet_Click;

            // FrmKayit
            BackColor = Color.PaleGreen;
            ClientSize = new Size(340, 230);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblSifre);
            Controls.Add(txtSifre);
            Controls.Add(btnKaydiTamamla);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmKayit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dizi Oyunu - Kayıt";
            Load += FrmKayit_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
