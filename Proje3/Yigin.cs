using System;
using System.Collections;

namespace Proje3
{
    internal class Yigin : IEnumerable
    {
        private object?[] dizi;
        private int elemanSayisi;

        public int ElemanSayisi
        {
            get { return elemanSayisi; }
        }

        public Yigin()
        {
            elemanSayisi = 0;
            dizi = new object?[0];
        }

        public Yigin(params object?[] ogeler)
        {
            elemanSayisi = ogeler.Length;
            dizi = new object?[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                dizi[i] = ogeler[i];
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = elemanSayisi - 1; i >= 0; i--)
                yield return dizi[i];
        }

        public bool Doldur(object? nesne)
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

        public object? Cek()
        {
            if (elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş");

            object? ust = dizi[elemanSayisi - 1];

            object?[] yenidizi = new object?[elemanSayisi - 1];

            for (int i = 0; i < elemanSayisi - 1; i++)
                yenidizi[i] = dizi[i];

            elemanSayisi--;
            dizi = yenidizi;

            return ust;
        }

        public object? Bak()
        {
            if (elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş");

            return dizi[elemanSayisi - 1];
        }

        public object?[] Diziye()
        {
            object?[] kopya = new object?[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                kopya[i] = dizi[elemanSayisi - i - 1];

            return kopya;
        }

        public void Temizle()
        {
            elemanSayisi = 0;
            dizi = new object?[0];
        }
    }
}

