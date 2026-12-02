using System;
using System.Collections;

namespace Proje5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SiraliListe liste = new SiraliListe();

            Console.WriteLine("===== SIRALI LISTE TEST =====");

            liste.Ekle(50, "Ali");
            liste.Ekle(10, "Ahmet");
            liste.Ekle(40, "Mehmet");
            liste.Ekle(20, "Ayse");
            liste.Ekle(30, "Veli");

            Console.WriteLine("\nSirali eleman ekleme:");
            Yazdir(liste);

            Console.WriteLine("Eleman sayisi: " +
                liste.ElemanSayisi);

            Console.WriteLine("\nAyni anahtari ekleme: " +
                liste.Ekle(30, "Hasan"));

            Console.WriteLine("\nAnahtarlar:");

            foreach (object anahtar in liste.Anahtarlar)
                Console.Write(anahtar + " ");

            Console.WriteLine();

            Console.WriteLine("\nDegerler:");

            foreach (object? deger in liste.Degerler)
                Console.Write(deger + " ");

            Console.WriteLine();

            Console.WriteLine("\nHash uretme:");
            Console.WriteLine("30 hash kodu: " +
                liste.HashUret(30));

            Console.WriteLine("\nAnahtara gore silme:");

            liste.Sil((object)30);
            Yazdir(liste);

            Console.WriteLine("\nIndise gore silme:");

            liste.Sil(0);
            Yazdir(liste);

            Console.WriteLine("Eleman sayisi: " +
                liste.ElemanSayisi);

            liste.Temizle();

            Console.WriteLine("\nListe temizlendi.");
            Console.WriteLine("Eleman sayisi: " +
                liste.ElemanSayisi);
        }

        static void Yazdir(SiraliListe liste)
        {
            foreach (DictionaryEntry oge in liste)
                Console.WriteLine(oge.Key + " : " + oge.Value);
        }
    }
}

