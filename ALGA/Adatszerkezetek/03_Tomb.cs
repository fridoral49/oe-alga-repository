using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace OE.ALGA.Adatszerkezetek
{
    public class TombVerem<T> : Verem<T>
    {
        public T[] E;
        public int n;
        public bool Ures => n == 0;

        public TombVerem(int meret)
        {
            E = new T[meret];
        }

        public T Felso()
        {
            if (Ures)
                throw new NincsElemKivetel();
            return E[n - 1];
        }

        public void Verembe(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            else
            {
                E[n] = ertek;
                n++;
            }
         
        }

        public T Verembol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                T ertek = E[n - 1];
                n--;
                return ertek;
            }
        }
    }
    public class TombSor<T> : Sor<T>
    {
        public T[] E;
        public int e;
        public int n;
        public int u;

        public bool Ures => n == 0;

        public TombSor(int meret)
        {
            E = new T[meret];
        }

        public T Elso()
        {
            return E[e];
        }

        public void Sorba(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            else
            {
                E[u] = ertek;
                u = (u + 1) % E.Length;
                n++;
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
                T elem = E[e];
                e = (e + 1) % E.Length;
                n--;
                return elem;
            }
        }
    }

    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        public T[] E;
        public int n;
        public int Elemszam => n;

        public TombLista() : this(10)
        { 
        }
        public TombLista(int meret)
        {
            E = new T[meret];
        }

        public T Kiolvas(int index)
        {
            if (index < 0 || index >= n)
            {
                throw new HibasIndexKivetel();
            }

            return E[index];
        }

        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n)
            {
                throw new HibasIndexKivetel();
            }

            E[index] = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            Beszur(n, ertek);
        }

        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n)
            {
                throw new HibasIndexKivetel();
            }

            if (n >= E.Length)
            {
                T[] E2 = new T[E.Length * 2];
                for (int i = 0; i < E.Length; i++)
                {
                    E2[i] = E[i];

                }

                E = E2;
            }

            for (int i = n; i > index; i--)
            {
                E[i] = E[i - 1];
            }

            E[index] = ertek;
            n++;
        }


        public void Torol(T ertek)
        {
            for (int i = 0; i < n; i++)
            {
                if ((E[i] == null && ertek == null) || (E[i] != null && E[i].Equals(ertek)))
                {
                    for (int j = i; j < n - 1; j++)
                    {
                        E[j] = E[j+1];
                    }

                    n--;
                    E[n] = default;

                    i--;
           

                }
            }
        }

        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < n; i++)
            {
                muvelet(E[i]);
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            TombListaBejaro<T> bejaro = new TombListaBejaro<T>(this, n);
            return bejaro;

        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class TombListaBejaro<T> : IEnumerator<T>
    {
        public TombLista<T> lista;
        public int n;
        public int aktualisIndex = -1;

        public TombListaBejaro(TombLista<T> lista, int n)
        {
            this.lista = lista;
            this.n = n;
        }

        public T Current => lista.Kiolvas(aktualisIndex);

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            while (++aktualisIndex < lista.Elemszam)
            {
                return true;
            }

            return false;
        }

        public void Reset()
        {
            aktualisIndex = -1;
        }
    }
}
