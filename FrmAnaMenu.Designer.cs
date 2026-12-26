
using System.Drawing;
using System.Windows.Forms;

namespace DiziOyunu
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblKarsilamaMesaji;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblKarsilamaMesaji = new Label();
            SuspendLayout();
            // 
            // lblKarsilamaMesaji
            // 
            lblKarsilamaMesaji.Location = new Point(30, 80);
            lblKarsilamaMesaji.Name = "lblKarsilamaMesaji";
            lblKarsilamaMesaji.Size = new Size(400, 120);
            lblKarsilamaMesaji.TabIndex = 0;
            lblKarsilamaMesaji.Click += lblHosgeldin_Click;
            // 
            // FrmAnaMenu
            // 
            BackColor = Color.Lavender;
            ClientSize = new Size(460, 260);
            Controls.Add(lblKarsilamaMesaji);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAnaMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dizi Oyunu - Ana Menü";
            Load += FrmAnaMenu_Load;
            ResumeLayout(false);
        }
    }
}
