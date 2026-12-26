
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DiziOyunu
{
    public partial class FrmOyun : Form
    {
        private readonly string kullaniciAdi;
        private readonly int seviyeNumarasi;

        private int soruSirasi;
        private DiziSorusu mevcutSoru;

        public int ToplamPuan { get; private set; }

        public FrmOyun(string kullaniciAdi, int seviyeNumarasi)
        {
            InitializeComponent();

            this.kullaniciAdi = kullaniciAdi;
            this.seviyeNumarasi = seviyeNumarasi;

            progressKalanSure.Maximum =
                seviyeNumarasi == 1 ? 40 : 30;

            YeniSoruOlustur();
        }

        private void YeniSoruOlustur()
        {
            soruSirasi++;

            mevcutSoru = new DiziSorusu(seviyeNumarasi);

            lblOyunBilgisi.Text =
                $"Seviye {seviyeNumarasi}   Soru {soruSirasi}/6   Puan {ToplamPuan}";

            Color[] kutuRenkleri =
            {
                Color.Tomato,
                Color.Orange,
                Color.Gold,
                Color.LimeGreen,
                Color.DeepSkyBlue,
                Color.MediumPurple,
                Color.HotPink
            };

            pnlDiziTerimleri.Controls.Clear();

            for (int terimIndeksi = 0; terimIndeksi < 5; terimIndeksi++)
            {
                Label yeniEtiket = new Label();

                yeniEtiket.Text = terimIndeksi < 4
                    ? mevcutSoru.DiziElemanlari[terimIndeksi].ToString()
                    : "?";

                yeniEtiket.BackColor = kutuRenkleri[terimIndeksi];

                yeniEtiket.Size = new Size(66, 66);
                yeniEtiket.TextAlign = ContentAlignment.MiddleCenter;

                yeniEtiket.Font = new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Bold
                );

                pnlDiziTerimleri.Controls.Add(yeniEtiket);
            }

            txtCevap.Clear();
            txtCevap.Focus();

            progressKalanSure.Value = progressKalanSure.Maximum;

            oyunZamanlayicisi.Start();
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            int verilenCevap;

            if (!int.TryParse(txtCevap.Text, out verilenCevap))
            {
                oyunZamanlayicisi.Stop();

                MessageBox.Show("Bir sayı yazın.");

                oyunZamanlayicisi.Start();

                return;
            }

            SoruyuTamamla(
                verilenCevap == mevcutSoru.DiziElemanlari[4]
            );
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressKalanSure.Value > 0)
            {
                progressKalanSure.Value--;
            }

            if (progressKalanSure.Value == 0)
            {
                SoruyuTamamla(false);
            }
        }

        private void SoruyuTamamla(bool cevapDogruMu)
        {
            oyunZamanlayicisi.Stop();

            if (cevapDogruMu)
            {
                ToplamPuan += 10;
            }

            MessageBox.Show(
                (cevapDogruMu ? "Doğru!" : "Olmadı.") +
                $" Cevap: {mevcutSoru.DiziElemanlari[4]} (fark +{mevcutSoru.ArtisMiktari})"
            );

            if (soruSirasi < 6)
            {
                YeniSoruOlustur();
                return;
            }

            Veritabani.SkorKaydet(
                kullaniciAdi,
                seviyeNumarasi,
                ToplamPuan
            );

            try
            {
                string dosyaYolu = Path.Combine(
                    Application.StartupPath,
                    "sonuclar.txt"
                );

                File.AppendAllText(
                    dosyaYolu,
                    $"{DateTime.Now} - {kullaniciAdi} - Seviye {seviyeNumarasi} - {ToplamPuan} puan{Environment.NewLine}"
                );
            }
            catch (IOException dosyaHatasi)
            {
                MessageBox.Show(
                    "Dosya yazılamadı: " + dosyaHatasi.Message
                );
            }

            MessageBox.Show(
                "Oyun bitti. Puan: " + ToplamPuan
            );

            DialogResult = DialogResult.OK;
        }

        private void FrmOyun_Load(object sender, EventArgs e)
        {
        }
    }
}
