
using System;

namespace DiziOyunu
{
   
    public class DiziSorusu
    {
        private static readonly Random rastgeleSayiUretici = new Random();

        public int ArtisMiktari { get; private set; }

        public int[] DiziElemanlari { get; } = new int[5];

        public DiziSorusu(int seviyeNumarasi)
        {
            ArtisMiktari = seviyeNumarasi == 1
                ? rastgeleSayiUretici.Next(2, 4)
                : rastgeleSayiUretici.Next(4, 6);

            int ilkTerim = rastgeleSayiUretici.Next(1, 11);

            for (int terimIndeksi = 0; terimIndeksi < 5; terimIndeksi++)
            {
                DiziElemanlari[terimIndeksi] =
                    ilkTerim + terimIndeksi * ArtisMiktari;
            }
        }
    }
}
