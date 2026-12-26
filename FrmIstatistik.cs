
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DiziOyunu
{
    public partial class FrmIstatistik : Form
    {
        public FrmIstatistik(string kullaniciAdi)
        {
            InitializeComponent();

            Chart puanGrafigi = new Chart
            {
                Location = new Point(20,15),
                Size = new Size(500,300)
            };

            puanGrafigi.ChartAreas.Add(new ChartArea());

       
            puanGrafigi.ChartAreas[0].AxisY.Minimum = 0;
            puanGrafigi.ChartAreas[0].AxisY.Maximum = 100;
            puanGrafigi.ChartAreas[0].AxisY.Interval = 10;

            puanGrafigi.Titles.Add(kullaniciAdi + " - Puanlar");

            Series puanSerisi = puanGrafigi.Series.Add("Puan");

            Controls.Add(puanGrafigi);

            lstPuanKayitlari.View = View.Details;

            lstPuanKayitlari.Columns.Add("Tarih", 260);
            lstPuanKayitlari.Columns.Add("Seviye", 120);
            lstPuanKayitlari.Columns.Add("Puan", 120);

            int kayitSayisi = 0;

            foreach (OyunSonucu skorKaydi in Veritabani.Skorlar(kullaniciAdi))
            {
                int noktaIndeksi = puanSerisi.Points.AddXY(
                    ++kayitSayisi,
                    skorKaydi.ToplamPuan
                );

                puanSerisi.Points[noktaIndeksi].Color =
                    skorKaydi.SeviyeNumarasi == 1
                    ? Color.SeaGreen
                    : Color.OrangeRed;

                lstPuanKayitlari.Items.Add(
                    new ListViewItem(new[]
                    {
                        skorKaydi.KayitTarihi,
                        skorKaydi.SeviyeNumarasi.ToString(),
                        skorKaydi.ToplamPuan.ToString()
                    })
                );
            }
        }

        private void lstSkor_SelectedIndexChanged(
            object sender,
            System.EventArgs e)
        {
        }
    }
}
