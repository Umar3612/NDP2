using System;

namespace Proje2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kuyruk kuyruk = new Kuyruk();

            Console.WriteLine("===== KUYRUK TEST =====");

            kuyruk.KuyrugaGir(10);
            kuyruk.KuyrugaGir(20);
            kuyruk.KuyrugaGir(30);
            kuyruk.KuyrugaGir(40);
            kuyruk.KuyrugaGir(50);

            Console.WriteLine("\nKuyruga ekleme:");
            Yazdir(kuyruk);

            Console.WriteLine("Eleman sayisi: " + kuyruk.ElemanSayisi);

            Console.WriteLine("\nKuyrugun basindaki eleman: " + kuyruk.Bak());

            Console.WriteLine("\nKuyruktan cikan eleman: " + kuyruk.KuyruktanCik());

            Console.WriteLine("Kuyrugun yeni hali:");
            Yazdir(kuyruk);

            Console.WriteLine("Eleman sayisi: " + kuyruk.ElemanSayisi);

            Console.WriteLine("\nDiziye donusturme:");

            object?[] dizi = kuyruk.Diziye();

            foreach (object? nesne in dizi)
                Console.Write(nesne + " ");

            Console.WriteLine();

            kuyruk.Temizle();

            Console.WriteLine("\nKuyruk temizlendi.");
            Console.WriteLine("Eleman sayisi: " + kuyruk.ElemanSayisi);

            Kuyruk kuyruk2 = new Kuyruk(100, 200, 300);

            Console.WriteLine("\nParametreli kurucu:");
            Yazdir(kuyruk2);
        }

        static void Yazdir(Kuyruk kuyruk)
        {
            foreach (object? nesne in kuyruk)
                Console.Write(nesne + " ");

            Console.WriteLine();
        }
    }
}




