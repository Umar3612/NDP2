using System;
using System.Collections;

namespace Proje1
{
    internal class DiziListe : IEnumerable
    {
        private object?[] dizi;
        private int elemanSayisi;

        public int ElemanSayisi
        {
            get { return elemanSayisi; }
        }

        public DiziListe()
        {
            elemanSayisi = 0;
            dizi = new object?[0];
        }

        public DiziListe(params object?[] ogeler)
        {
            elemanSayisi = ogeler.Length;
            dizi = new object?[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                dizi[i] = ogeler[i];
        }

        public object? this[int indis]
        {
            get
            {
                if (indis < 0 || indis >= elemanSayisi)
                    throw new IndexOutOfRangeException(
                        "İndis sınırların dışına taştı!");

                return dizi[indis];
            }

            set
            {
                if (indis < 0 || indis >= elemanSayisi)
                    throw new IndexOutOfRangeException(
                        "İndis sınırların dışına taştı!");

                dizi[indis] = value;
            }
        }

        public IEnumerator GetEnumerator()
        {
            foreach (object? nesne in dizi)
                yield return nesne;
        }

        public bool SonaEkle(object? nesne)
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

        public bool ArayaEkle(int indis, object? nesne)
        {
            if (indis < 0 || indis > elemanSayisi)
                return false;

            try
            {
                object?[] yenidizi = new object?[elemanSayisi + 1];

                for (int i = 0; i < indis; i++)
                    yenidizi[i] = dizi[i];

                yenidizi[indis] = nesne;

                for (int i = indis; i < elemanSayisi; i++)
                    yenidizi[i + 1] = dizi[i];

                elemanSayisi++;
                dizi = yenidizi;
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
                object?[] yenidizi = new object?[elemanSayisi - 1];

                for (int i = 0; i < indis; i++)
                    yenidizi[i] = dizi[i];

                for (int i = indis + 1; i < elemanSayisi; i++)
                    yenidizi[i - 1] = dizi[i];

                elemanSayisi--;
                dizi = yenidizi;
            }
            catch { return false; }

            return true;
        }

        public bool Sil(object? nesne)
        {
            int indis = -1;

            for (int i = 0; i < elemanSayisi; i++)
            {
                if (Equals(dizi[i], nesne))
                {
                    indis = i;
                    break;
                }
            }

            if (indis == -1)
                return false;

            try
            {
                object?[] yenidizi = new object?[elemanSayisi - 1];

                for (int i = 0; i < indis; i++)
                    yenidizi[i] = dizi[i];

                for (int i = indis + 1; i < elemanSayisi; i++)
                    yenidizi[i - 1] = dizi[i];

                elemanSayisi--;
                dizi = yenidizi;
            }
            catch { return false; }

            return true;
        }

        public bool VarMi(object? nesne)
        {
            for (int i = 0; i < elemanSayisi; i++)
                if (Equals(dizi[i], nesne))
                    return true;

            return false;
        }

        public int Bul(object? nesne)
        {
            for (int i = 0; i < elemanSayisi; i++)
                if (Equals(dizi[i], nesne))
                    return i;

            return -1;
        }

        public void Temizle()
        {
            elemanSayisi = 0;
            dizi = new object?[0];
        }

        public void Sirala()
        {
            for (int i = 0; i < elemanSayisi - 1; i++)
            {
                for (int j = 0; j < elemanSayisi - i - 1; j++)
                {
                    if (Comparer.Default.Compare(dizi[j], dizi[j + 1]) > 0)
                    {
                        object? gecici = dizi[j];
                        dizi[j] = dizi[j + 1];
                        dizi[j + 1] = gecici;
                    }
                }
            }
        }

        public void TerCevir()
        {
            object?[] yenidizi = new object?[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                yenidizi[i] = dizi[elemanSayisi - i - 1];

            dizi = yenidizi;
        }
    }
}





