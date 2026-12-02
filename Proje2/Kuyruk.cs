
using System;
using System.Collections;

namespace Proje2
{
    internal class Kuyruk : IEnumerable
    {
        private object?[] dizi;
        private int elemanSayisi;

        public int ElemanSayisi
        {
            get { return elemanSayisi; }
        }

        public Kuyruk()
        {
            elemanSayisi = 0;
            dizi = new object?[0];
        }

        public Kuyruk(params object?[] ogeler)
        {
            elemanSayisi = ogeler.Length;
            dizi = new object?[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                dizi[i] = ogeler[i];
        }

        public IEnumerator GetEnumerator()
        {
            foreach (object? nesne in dizi)
                yield return nesne;
        }

        public bool KuyrugaGir(object? nesne)
        {
            try
            {
                object?[] yenidizi = new object?[elemanSayisi + 1];

                for (int i = 0; i < elemanSayisi; i++)
                    yenidizi[i] = dizi[i];

                yenidizi[elemanSayisi] = nesne;
                elemanSayisi++;
                dizi = yenidizi;
            }
            catch { return false; }

            return true;
        }

        public object? KuyruktanCik()
        {
            if (elemanSayisi == 0)
                throw new InvalidOperationException("Kuyruk boş");

            object? ilk = dizi[0];

            object?[] yenidizi = new object?[elemanSayisi - 1];

            for (int i = 1; i < elemanSayisi; i++)
                yenidizi[i - 1] = dizi[i];

            elemanSayisi--;
            dizi = yenidizi;

            return ilk;
        }

        public object? Bak()
        {
            if (elemanSayisi == 0)
                throw new InvalidOperationException("Kuyruk boş");

            return dizi[0];
        }

        public object?[] Diziye()
        {
            object?[] kopya = new object?[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                kopya[i] = dizi[i];

            return kopya;
        }

        public void Temizle()
        {
            elemanSayisi = 0;
            dizi = new object?[0];
        }
    }
}







