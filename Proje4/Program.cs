using System;
using System.Collections;

namespace Proje4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashTablo tablo = new HashTablo();

            Console.WriteLine("===== HASHTABLO TEST =====");

            tablo.Ekle(101, "Ali");
            tablo.Ekle(102, "Ahmet");
            tablo.Ekle(103, "Mehmet");
            tablo.Ekle(104, "Ayse");

            Console.WriteLine("\nEleman ekleme:");
            Yazdir(tablo);

            Console.WriteLine("Eleman sayisi: " +
                tablo.ElemanSayisi);

            Console.WriteLine("\nAyni anahtari ekleme: " +
                tablo.Ekle(101, "Veli"));

            Console.WriteLine("\nAnahtarlar:");

            foreach (object anahtar in tablo.Anahtarlar)
                Console.Write(anahtar + " ");

            Console.WriteLine();

            Console.WriteLine("\nDegerler:");

            foreach (object? deger in tablo.Degerler)
                Console.Write(deger + " ");

            Console.WriteLine();

            Console.WriteLine("\nHash uretme:");
            Console.WriteLine("101 hash kodu: " +
                tablo.HashUret(101));

            Console.WriteLine("\n102 anahtarini silme: " +
                tablo.Sil(102));

            Console.WriteLine("\nTablonun yeni hali:");
            Yazdir(tablo);

            Console.WriteLine("Eleman sayisi: " +
                tablo.ElemanSayisi);

            Console.WriteLine("\nOlmayan anahtari silme: " +
                tablo.Sil(999));

            tablo.Temizle();

            Console.WriteLine("\nHash tablo temizlendi.");
            Console.WriteLine("Eleman sayisi: " +
                tablo.ElemanSayisi);
        }

        static void Yazdir(HashTablo tablo)
        {
            foreach (DictionaryEntry oge in tablo)
                Console.WriteLine(oge.Key + " : " + oge.Value);
        }
    }
}


