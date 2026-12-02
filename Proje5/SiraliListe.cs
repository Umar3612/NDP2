using System;
using System.Collections;

namespace Proje5
{
    internal class SiraliListe : IEnumerable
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

        public SiraliListe()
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

        public bool Ekle(object? anahtar, object? deger)
        {
            if (anahtar == null)
                throw new ArgumentNullException("anahtar");

            try
            {
                int indis = elemanSayisi;

                for (int i = 0; i < elemanSayisi; i++)
                {
                    int sonuc = Comparer.Default.Compare(
                        anahtarlar[i], anahtar);

                    if (sonuc == 0)
                        return false;

                    if (sonuc > 0)
                    {
                        indis = i;
                        break;
                    }
                }

                object[] yenianahtar =
                    new object[elemanSayisi + 1];

                object?[] yenideger =
                    new object?[elemanSayisi + 1];

                for (int i = 0; i < indis; i++)
                {
                    yenianahtar[i] = anahtarlar[i];
                    yenideger[i] = degerler[i];
                }

                yenianahtar[indis] = anahtar;
                yenideger[indis] = deger;

                for (int i = indis; i < elemanSayisi; i++)
                {
                    yenianahtar[i + 1] = anahtarlar[i];
                    yenideger[i + 1] = degerler[i];
                }

                elemanSayisi++;
                anahtarlar = yenianahtar;
                degerler = yenideger;
            }
            catch { return false; }

            return true;
        }

        public bool Sil(int indis)
        {
            if (indis < 0 || indis >= elemanSayisi)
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

        public bool Sil(object anahtar)
        {
            if (anahtar == null)
                return false;

            int indis = -1;

            try
            {
                for (int i = 0; i < elemanSayisi; i++)
                {
                    if (Comparer.Default.Compare(
                        anahtarlar[i], anahtar) == 0)
                    {
                        indis = i;
                        break;
                    }
                }
            }
            catch { return false; }

            if (indis == -1)
                return false;

            return Sil(indis);
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException("anahtar");

            return anahtar.GetHashCode();
        }

        public void Temizle()
        {
            elemanSayisi = 0;
            anahtarlar = new object[0];
            degerler = new object?[0];
        }
    }
}

