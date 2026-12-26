
using System.Drawing;
using System.Windows.Forms;

namespace DiziOyunu
{
    partial class FrmIstatistik
    {
        private System.ComponentModel.IContainer components = null;
        private ListView lstPuanKayitlari;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lstPuanKayitlari = new ListView();

            SuspendLayout();

            // lstPuanKayitlari
            lstPuanKayitlari.Location = new Point(20, 320);
            lstPuanKayitlari.Name = "lstPuanKayitlari";
            lstPuanKayitlari.Size = new Size(520, 180);
            lstPuanKayitlari.TabIndex = 0;
            lstPuanKayitlari.UseCompatibleStateImageBehavior = false;
            lstPuanKayitlari.SelectedIndexChanged += lstSkor_SelectedIndexChanged;

            // FrmIstatistik
            BackColor = Color.MistyRose;
            ClientSize = new Size(560, 520);
            Controls.Add(lstPuanKayitlari);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmIstatistik";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dizi Oyunu - İstatistik";

            ResumeLayout(false);
        }
    }
}
