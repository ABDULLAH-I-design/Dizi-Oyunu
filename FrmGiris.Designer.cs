
using System.Drawing;
using System.Windows.Forms;

namespace DiziOyunu
{
    partial class FrmGiris
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGirisYap;
        private Button btnKayitOl;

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
            btnGirisYap = new Button();
            btnKayitOl = new Button();
            SuspendLayout();
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.BackColor = Color.Aqua;
            lblKullaniciAdi.Location = new Point(30, 33);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(100, 24);
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtKullaniciAdi.Location = new Point(140, 30);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(170, 27);
            txtKullaniciAdi.TabIndex = 1;
            // 
            // lblSifre
            // 
            lblSifre.Location = new Point(30, 78);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(100, 25);
            lblSifre.TabIndex = 2;
            lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(140, 75);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(170, 27);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.SteelBlue;
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(140, 120);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(170, 35);
            btnGirisYap.TabIndex = 4;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGiris_Click;
            // 
            // btnKayitOl
            // 
            btnKayitOl.BackColor = Color.SteelBlue;
            btnKayitOl.ForeColor = Color.White;
            btnKayitOl.Location = new Point(140, 165);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(170, 35);
            btnKayitOl.TabIndex = 5;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = false;
            btnKayitOl.Click += btnKayit_Click;
            // 
            // FrmGiris
            // 
            AcceptButton = btnGirisYap;
            BackColor = Color.Cyan;
            ClientSize = new Size(482, 453);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblSifre);
            Controls.Add(txtSifre);
            Controls.Add(btnGirisYap);
            Controls.Add(btnKayitOl);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dizi Oyunu - Giriş";
            Load += FrmGiris_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
