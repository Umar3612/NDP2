using System;

namespace Proje6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Liste<int> liste = new Liste<int>();

            Console.WriteLine("===== GENERIK LISTE TEST =====");

            liste.Ekle(30);
            liste.Ekle(10);
            liste.Ekle(50);
            liste.Ekle(20);
            liste.Ekle(40);

            Console.WriteLine("\nSona ekleme:");
            Yazdir(liste);

            Console.WriteLine("Eleman sayisi: " +
                liste.ElemanSayisi);

            liste.Ekle(2, 25);

            Console.WriteLine("\nAraya ekleme:");
            Yazdir(liste);

            Console.WriteLine("\n25 var mi: " +
                liste.VarMi(25));

            Console.WriteLine("25'in indisi: " +
                liste.Bul(25));

            liste.Sil(nesne: 25);

            Console.WriteLine("\nDegere gore silme:");
            Yazdir(liste);

            liste.Sil(indis: 0);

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
            Console.WriteLine("Eleman sayisi: " +
                liste.ElemanSayisi);

            Console.WriteLine("\n===== STRING LISTE TEST =====");

            Liste<string> isimler =
                new Liste<string>("Mehmet", "Ali", "Veli");

            Console.WriteLine("\nParametreli kurucu:");
            Yazdir(isimler);

            isimler.Ekle("Ahmet");

            Console.WriteLine("\nYeni isim eklendi:");
            Yazdir(isimler);

            isimler.Sirala();

            Console.WriteLine("\nIsimler siralandi:");
            Yazdir(isimler);

            isimler.Sil("Mehmet");

            Console.WriteLine("\nMehmet silindi:");
            Yazdir(isimler);
        }

        static void Yazdir<T>(Liste<T> liste)
        {
            foreach (T nesne in liste)
                Console.Write(nesne + " ");

            Console.WriteLine();
        }
    }
}

