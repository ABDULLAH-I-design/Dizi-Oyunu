
using System;
using System.Windows.Forms;

namespace DiziOyunu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            UygulamayiBaslat();
        }

        private static void UygulamayiBaslat()
        {
            ApplicationConfiguration.Initialize();

            Veritabani.Olustur();

            Application.Run(new FrmGiris());
        }
    }
}
