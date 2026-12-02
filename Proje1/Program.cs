using System;

namespace Proje1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DiziListe liste = new DiziListe();

            liste.SonaEkle(30);
            liste.SonaEkle(10);
            liste.SonaEkle(50);
            liste.SonaEkle(20);
            liste.SonaEkle(40);

            Console.WriteLine("Sona ekleme:");
            Yazdir(liste);

            Console.WriteLine("Eleman sayisi: " + liste.ElemanSayisi);

            liste.ArayaEkle(2, 25);

            Console.WriteLine("\nAraya ekleme:");
            Yazdir(liste);

            Console.WriteLine("\n25 var mi: " + liste.VarMi(25));
            Console.WriteLine("25'in indisi: " + liste.Bul(25));

            liste.Sil((object)25);

            Console.WriteLine("\nDegere gore silme:");
            Yazdir(liste);

            liste.Sil(0);

            Console.WriteLine("\nIndise gore silme:");
            Yazdir(liste);

            liste.Sirala();

            Console.WriteLine("\nSiralama:");
            Yazdir(liste);

            liste.TerCevir();

            Console.WriteLine("\nTers cevirme:");
            Yazdir(liste);

            Console.WriteLine("\nIlk eleman: " + liste[0]);

            liste[0] = 100;

            Console.WriteLine("\nEndeksleyici ile degistirme:");
            Yazdir(liste);

            liste.Temizle();

            Console.WriteLine("\nListe temizlendi.");
            Console.WriteLine("Eleman sayisi: " + liste.ElemanSayisi);

            DiziListe liste2 = new DiziListe(10, 20, 30);

            Console.WriteLine("\nParametreli kurucu:");
            Yazdir(liste2);
        }

        static void Yazdir(DiziListe liste)
        {
            foreach (object? nesne in liste)
                Console.Write(nesne + " ");

            Console.WriteLine();
        }
    }
}







