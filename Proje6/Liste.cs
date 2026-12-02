using System;
using System.Collections;
using System.Collections.Generic;

namespace Proje6
{
    internal class Liste<T> : IEnumerable<T>
    {
        private T[] dizi;
        private int elemanSayisi;

        public int ElemanSayisi
        {
            get { return elemanSayisi; }
        }

        public Liste()
        {
            elemanSayisi = 0;
            dizi = new T[0];
        }

        public Liste(params T[] ogeler)
        {
            elemanSayisi = ogeler.Length;
            dizi = new T[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                dizi[i] = ogeler[i];
        }

        public T this[int indis]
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

        public IEnumerator<T> GetEnumerator()
        {
            foreach (T nesne in dizi)
                yield return nesne;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public bool Ekle(T nesne)
        {
            try
            {
                T[] yenidizi = new T[elemanSayisi + 1];

                for (int i = 0; i < elemanSayisi; i++)
                    yenidizi[i] = dizi[i];

                yenidizi[elemanSayisi] = nesne;
                elemanSayisi++;
                dizi = yenidizi;
            }
            catch { return false; }

            return true;
        }

        public bool Ekle(int indis, T nesne)
        {
            if (indis < 0 || indis > elemanSayisi)
                return false;

            try
            {
                T[] yenidizi = new T[elemanSayisi + 1];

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
                T[] yenidizi = new T[elemanSayisi - 1];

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

        public bool Sil(T nesne)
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
                T[] yenidizi = new T[elemanSayisi - 1];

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

        public bool VarMi(T nesne)
        {
            for (int i = 0; i < elemanSayisi; i++)
                if (Equals(dizi[i], nesne))
                    return true;

            return false;
        }

        public int Bul(T nesne)
        {
            for (int i = 0; i < elemanSayisi; i++)
                if (Equals(dizi[i], nesne))
                    return i;

            return -1;
        }

        public void Temizle()
        {
            elemanSayisi = 0;
            dizi = new T[0];
        }

        public void Sirala()
        {
            for (int i = 0; i < elemanSayisi - 1; i++)
            {
                for (int j = 0; j < elemanSayisi - i - 1; j++)
                {
                    if (Comparer<T>.Default.Compare(
                        dizi[j], dizi[j + 1]) > 0)
                    {
                        T gecici = dizi[j];
                        dizi[j] = dizi[j + 1];
                        dizi[j + 1] = gecici;
                    }
                }
            }
        }

        public void TerCevir()
        {
            T[] yenidizi = new T[elemanSayisi];

            for (int i = 0; i < elemanSayisi; i++)
                yenidizi[i] = dizi[elemanSayisi - i - 1];

            dizi = yenidizi;
        }
    }
}


