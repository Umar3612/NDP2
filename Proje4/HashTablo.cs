using System;
using System.Collections;

namespace Proje4
{
    internal class HashTablo : IEnumerable
    {
        private object[] anahtarlar;
        private object?[] degerler;
        private int elemanSayisi;

        public int ElemanSayisi
        {
            get { return elemanSayisi; }
        }

        public object[] Anahtarlar
        {
            get
            {
                object[] kopya = new object[elemanSayisi];

                for (int i = 0; i < elemanSayisi; i++)
                    kopya[i] = anahtarlar[i];

                return kopya;
            }
        }

        public object?[] Degerler
        {
            get
            {
                object?[] kopya = new object?[elemanSayisi];

                for (int i = 0; i < elemanSayisi; i++)
                    kopya[i] = degerler[i];

                return kopya;
            }
        }

        public HashTablo()
        {
            elemanSayisi = 0;
            anahtarlar = new object[0];
            degerler = new object?[0];
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < elemanSayisi; i++)
                yield return new DictionaryEntry(
                    anahtarlar[i], degerler[i]);
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException("anahtar");

            return anahtar.GetHashCode();
        }

        public bool Ekle(object? anahtar, object? deger)
        {
            if (anahtar == null)
                return false;

            int hash = HashUret(anahtar);

            for (int i = 0; i < elemanSayisi; i++)
            {
                if (HashUret(anahtarlar[i]) == hash &&
                    Equals(anahtarlar[i], anahtar))
                    return false;
            }

            try
            {
                object[] yenianahtar =
                    new object[elemanSayisi + 1];

                object?[] yenideger =
                    new object?[elemanSayisi + 1];

                for (int i = 0; i < elemanSayisi; i++)
                {
                    yenianahtar[i] = anahtarlar[i];
                    yenideger[i] = degerler[i];
                }

                yenianahtar[elemanSayisi] = anahtar;
                yenideger[elemanSayisi] = deger;

                elemanSayisi++;
                anahtarlar = yenianahtar;
                degerler = yenideger;
            }
            catch { return false; }

            return true;
        }

        public bool Sil(object anahtar)
        {
            if (anahtar == null)
                return false;

            int indis = -1;
            int hash = HashUret(anahtar);

            for (int i = 0; i < elemanSayisi; i++)
            {
                if (HashUret(anahtarlar[i]) == hash &&
                    Equals(anahtarlar[i], anahtar))
                {
                    indis = i;
                    break;
                }
            }

            if (indis == -1)
                return false;

            try
            {
                object[] yenianahtar =
                    new object[elemanSayisi - 1];

                object?[] yenideger =
                    new object?[elemanSayisi - 1];

                for (int i = 0; i < indis; i++)
                {
                    yenianahtar[i] = anahtarlar[i];
                    yenideger[i] = degerler[i];
                }

                for (int i = indis + 1; i < elemanSayisi; i++)
                {
                    yenianahtar[i - 1] = anahtarlar[i];
                    yenideger[i - 1] = degerler[i];
                }

                elemanSayisi--;
                anahtarlar = yenianahtar;
                degerler = yenideger;
            }
            catch { return false; }

            return true;
        }

        public void Temizle()
        {
            elemanSayisi = 0;
            anahtarlar = new object[0];
            degerler = new object?[0];
        }
    }
}

