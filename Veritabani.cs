
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace DiziOyunu
{
    public static class Veritabani
    {

        private static SqliteConnection BaglantiAc()
        {
            SqliteConnection veritabaniBaglantisi =
                new SqliteConnection("Data Source=dizi.db");

            veritabaniBaglantisi.Open();

            return veritabaniBaglantisi;
        }

        private static SqliteCommand KomutOlustur(
            SqliteConnection veritabaniBaglantisi,
            string sqlSorgusu,
            params object[] parametreler)
        {
            SqliteCommand sqlKomutu = veritabaniBaglantisi.CreateCommand();

            sqlKomutu.CommandText = sqlSorgusu;

            for (int parametreIndeksi = 0;
                 parametreIndeksi < parametreler.Length;
                 parametreIndeksi++)
            {
                sqlKomutu.Parameters.AddWithValue(
                    "@p" + parametreIndeksi,
                    parametreler[parametreIndeksi]
                );
            }

            return sqlKomutu;
        }

    
        private static object SorguCalistir(
            string sqlSorgusu,
            params object[] parametreler)
        {
            using SqliteConnection veritabaniBaglantisi = BaglantiAc();

            using SqliteCommand sqlKomutu =
                KomutOlustur(veritabaniBaglantisi, sqlSorgusu, parametreler);

            return sqlKomutu.ExecuteScalar();
        }

  
        private static int KomutCalistir(
            string sqlSorgusu,
            params object[] parametreler)
        {
            using SqliteConnection veritabaniBaglantisi = BaglantiAc();

            using SqliteCommand sqlKomutu =
                KomutOlustur(veritabaniBaglantisi, sqlSorgusu, parametreler);

            return sqlKomutu.ExecuteNonQuery();
        }


        public static void Olustur()
        {
            KomutCalistir(
                "CREATE TABLE IF NOT EXISTS Kullanici(Ad TEXT PRIMARY KEY, Sifre TEXT)"
            );

            KomutCalistir(
                "CREATE TABLE IF NOT EXISTS Skor(Ad TEXT, Seviye INTEGER, Puan INTEGER, Tarih TEXT)"
            );
        }


        public static bool KayitOl(string ad, string sifre)
        {
            return KomutCalistir(
                "INSERT OR IGNORE INTO Kullanici VALUES(@p0,@p1)",
                ad,
                sifre
            ) == 1;
        }


        public static bool GirisYap(string ad, string sifre)
        {
            return SorguCalistir(
                "SELECT 1 FROM Kullanici WHERE Ad=@p0 AND Sifre=@p1",
                ad,
                sifre
            ) != null;
        }

  
        public static void SkorKaydet(string ad, int seviye, int puan)
        {
            KomutCalistir(
                "INSERT INTO Skor VALUES(@p0,@p1,@p2,@p3)",
                ad,
                seviye,
                puan,
                DateTime.Now.ToString("g")
            );
        }


        public static int EnYuksek(string ad, int seviye)
        {
            return Convert.ToInt32(
                SorguCalistir(
                    "SELECT IFNULL(MAX(Puan),0) FROM Skor WHERE Ad=@p0 AND Seviye=@p1",
                    ad,
                    seviye
                )
            );
        }

        public static List<OyunSonucu> Skorlar(string ad)
        {
            List<OyunSonucu> oyunSonuclari = new List<OyunSonucu>();

            using SqliteConnection veritabaniBaglantisi = BaglantiAc();

            using SqliteCommand sqlKomutu = KomutOlustur(
                veritabaniBaglantisi,
                "SELECT Seviye,Puan,Tarih FROM Skor WHERE Ad=@p0",
                ad
            );

            using SqliteDataReader veriOkuyucu = sqlKomutu.ExecuteReader();

            while (veriOkuyucu.Read())
            {
                oyunSonuclari.Add(new OyunSonucu
                {
                    SeviyeNumarasi = veriOkuyucu.GetInt32(0),
                    ToplamPuan = veriOkuyucu.GetInt32(1),
                    KayitTarihi = veriOkuyucu.GetString(2)
                });
            }

            return oyunSonuclari;
        }
    }
}
