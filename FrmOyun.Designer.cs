
using System.Drawing;
using System.Windows.Forms;

namespace DiziOyunu
{
    partial class FrmOyun
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblOyunBilgisi;
        private ProgressBar progressKalanSure;
        private FlowLayoutPanel pnlDiziTerimleri;
        private TextBox txtCevap;
        private Button btnCevabiKontrolEt;
        private System.Windows.Forms.Timer oyunZamanlayicisi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblOyunBilgisi = new Label();
            progressKalanSure = new ProgressBar();
            pnlDiziTerimleri = new FlowLayoutPanel();
            txtCevap = new TextBox();
            btnCevabiKontrolEt = new Button();
            oyunZamanlayicisi = new Timer(components);

            SuspendLayout();

            // lblOyunBilgisi
            lblOyunBilgisi.Location = new Point(20, 15);
            lblOyunBilgisi.Name = "lblOyunBilgisi";
            lblOyunBilgisi.Size = new Size(520, 25);
            lblOyunBilgisi.TabIndex = 0;

            // progressKalanSure
            progressKalanSure.Location = new Point(20, 45);
            progressKalanSure.Name = "progressKalanSure";
            progressKalanSure.Size = new Size(520, 18);
            progressKalanSure.TabIndex = 1;

            // pnlDiziTerimleri
            pnlDiziTerimleri.Location = new Point(100, 90);
            pnlDiziTerimleri.Name = "pnlDiziTerimleri";
            pnlDiziTerimleri.Size = new Size(370, 80);
            pnlDiziTerimleri.TabIndex = 2;

            // txtCevap
            txtCevap.Location = new Point(225, 200);
            txtCevap.Name = "txtCevap";
            txtCevap.Size = new Size(110, 27);
            txtCevap.TabIndex = 3;

            // btnCevabiKontrolEt
            btnCevabiKontrolEt.BackColor = Color.SteelBlue;
            btnCevabiKontrolEt.ForeColor = Color.White;
            btnCevabiKontrolEt.Location = new Point(180, 250);
            btnCevabiKontrolEt.Name = "btnCevabiKontrolEt";
            btnCevabiKontrolEt.Size = new Size(200, 42);
            btnCevabiKontrolEt.TabIndex = 5;
            btnCevabiKontrolEt.Text = "Cevapla";
            btnCevabiKontrolEt.UseVisualStyleBackColor = false;
            btnCevabiKontrolEt.Click += btnCevapla_Click;

            // oyunZamanlayicisi
            oyunZamanlayicisi.Interval = 1000;
            oyunZamanlayicisi.Tick += timer1_Tick;

            // FrmOyun
            AcceptButton = btnCevabiKontrolEt;
            BackColor = Color.LightYellow;
            ClientSize = new Size(560, 320);

            Controls.Add(lblOyunBilgisi);
            Controls.Add(progressKalanSure);
            Controls.Add(pnlDiziTerimleri);
            Controls.Add(txtCevap);
            Controls.Add(btnCevabiKontrolEt);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmOyun";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dizi Oyunu - Oyun";
            Load += FrmOyun_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
