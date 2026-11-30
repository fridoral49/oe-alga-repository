using System;
using System.ComponentModel.DataAnnotations;

namespace OE.ALGA.Adatszerkezetek
{
    public class Kupac<T>
    {
        protected T[] E;
        protected int n;
        protected Func<T, T, bool> nagyobbPrioritas;
        public Kupac(T[] E, int n, Func<T, T, bool> nagyobbPrioritas)
        {
            this.E = E;
            this.n = n;
            this.nagyobbPrioritas = nagyobbPrioritas;
            KupacotEpit();
        }
        public static int Bal(int i)
        {
            return 2 * i;
        }

        public static int Jobb(int i)
        {
            return 2 * i + 1;
        }

        public static int Szulo(int i)
        {
            return i / 2;
        }

        protected void Kupacol(int i)
        {
            int b = Bal(i);
            int j = Jobb(i);
            int max = 0;
            if (b < n && nagyobbPrioritas(E[b], E[i]))
            {
                max = b;
            }
            else { max = i; }
            if (j < n && nagyobbPrioritas(E[j], E[max]))
            {
                max = j;
            }
            if (max != i)
            {
                T seged = E[i];
                E[i] = E[max];
                E[max] = seged;
                Kupacol(max);
            }
        }


        protected void KupacotEpit()
        {
            for (int i = n / 2; i >= 0; i--)
            {
                Kupacol(i);
            }
        }
    }

    public class KupacRendezes<T> : Kupac<T> where T : IComparable
    {
        public KupacRendezes(T[] E) : base(E, E.Length, (x, y) => x.CompareTo(y) > 0)
        {

        }

        public void Rendezes()
        {
            KupacotEpit();
            for (int i = n - 1; i >= 1; i--)
            {
                T seged = E[0];
                E[0] = E[i];
                E[i] = seged;
                n -= 1;
                Kupacol(0);
            }
        }
    }

    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public KupacPrioritasosSor(int meret, Func<T, T, bool> nagyobbPrioritas) : base(new T[meret], 0, nagyobbPrioritas)
        {

        }

        public bool Ures => n.Equals(0);
        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                return E[0];
            }
        }

        public void Frissit(T elem)
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                int i = 0;
                while (i < n && !(E[i].Equals(elem)))
                {
                    i++;
                }
                if (i <= n)
                {
                    KulcsotFelvisz(i);
                    Kupacol(i);
                }
            }

        }

        public void Sorba(T ertek)
        {
            if (n < E.Length)
            {
                E[n] = ertek;
                KulcsotFelvisz(n);
                n++;
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                T max = E[0];
                E[0] = E[n - 1];
                n--;
                Kupacol(0);
                return max;
            }
        }

        private void KulcsotFelvisz(int i)
        {
            int sz = Szulo(i);
            if (i > 0 && nagyobbPrioritas(E[i], E[sz]))
            {
                T seged = E[sz];
                E[sz] = E[i];
                E[i] = seged;
                KulcsotFelvisz(sz);
            }
        }

    }
}
