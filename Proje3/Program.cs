using System;

namespace Proje3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Yigin yigin = new Yigin();

            Console.WriteLine("===== YIGIN TEST =====");

            yigin.Doldur(10);
            yigin.Doldur(20);
            yigin.Doldur(30);
            yigin.Doldur(40);
            yigin.Doldur(50);

            Console.WriteLine("\nYigina eleman ekleme:");
            Yazdir(yigin);

            Console.WriteLine("Eleman sayisi: " + yigin.ElemanSayisi);

            Console.WriteLine("\nYiginin ustundeki eleman: " + yigin.Bak());

            Console.WriteLine("\nYigindan cekilen eleman: " + yigin.Cek());

            Console.WriteLine("Yiginin yeni hali:");
            Yazdir(yigin);

            Console.WriteLine("Eleman sayisi: " + yigin.ElemanSayisi);

            Console.WriteLine("\nDiziye donusturme:");

            object?[] dizi = yigin.Diziye();

            foreach (object? nesne in dizi)
                Console.Write(nesne + " ");

            Console.WriteLine();

            yigin.Temizle();

            Console.WriteLine("\nYigin temizlendi.");
            Console.WriteLine("Eleman sayisi: " + yigin.ElemanSayisi);

            Yigin yigin2 = new Yigin(100, 200, 300);

            Console.WriteLine("\nParametreli kurucu:");
            Yazdir(yigin2);
        }

        static void Yazdir(Yigin yigin)
        {
            foreach (object? nesne in yigin)
                Console.Write(nesne + " ");

            Console.WriteLine();
        }
    }
}

