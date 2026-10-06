using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class LancElem<T>
    {
        public T tart;
        public LancElem<T>? kov;

        public LancElem(T tart, LancElem<T>? kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }

    public class LancoltVerem<T> : Verem<T>
    {
        LancElem<T>? fej;
        public LancoltVerem()
        {
            fej = null;
        }

        public bool Ures => fej == null;

        public T Felso()
        {
            if (fej != null)
                return fej.tart;
            else
                throw new NincsElemKivetel();
        }

        public void Verembe(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, fej);
            fej = uj;
        }

        public T Verembol()
        {
            if (fej != null)
            {
                T ertek = fej.tart;
                LancElem<T> q = fej;
                fej = fej.kov;
                return ertek;
            }
            else
                throw new NincsElemKivetel();
        }
    }

    public class LancoltSor<T> : Sor<T>
    {
        LancElem<T>? fej;
        LancElem<T> veg;

        public LancoltSor()
        {
            fej = null;
        }

        public bool Ures => fej == null && veg == null;

        public T Elso()
        {
            if (fej != null)
            {
                return fej.tart;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);
            if (veg != null)
            {
                veg.kov = uj;
            }
            else
            {
                fej = uj;
            }
            veg = uj;
        }

        public T Sorbol()
        {
            if (fej != null)
            {
                T ertek = fej.tart;
                LancElem<T> q = fej;
                fej = fej.kov;
                if (fej == null)
                {
                    veg = null;
                }
                return ertek;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }
    }

    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        LancElem<T>? fej;
        public int n;

        public LancoltLista()
        {
            fej = null;
            n = 0;
        }

        public int Elemszam => n;

        public void Bejar(Action<T> muvelet)
        {
            LancElem<T> q = fej;
            while (q != null)
            {
                muvelet(q.tart);
                q = q.kov;
            }
        }

        public void Beszur(int index, T ertek)
        {
            if (fej == null || index == 0)
            {
                LancElem<T> uj = new LancElem<T>(ertek, fej);
                fej = uj;
                n++;
            }
            else
            {
                LancElem<T> q = fej;
                int i = 1;
                while (q.kov != null && i < index)
                {
                    q = q.kov;
                    i++;
                }
                if (i == index)
                {
                    LancElem<T> uj = new LancElem<T>(ertek, q.kov);
                    q.kov = uj;
                    n++;
                }
                else
                {
                    throw new HibasIndexKivetel();
                }
            }
        }

        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);
            if (fej == null)
            {
                fej = uj;
                n++;
            }
            else
            {
                LancElem<T> q = fej;
                while (q.kov != null)
                {
                    q = q.kov;
                }
                q.kov = uj;
                n++;
            }
        }

        public T Kiolvas(int index)
        {
            LancElem<T> q = fej;
            int i = 0;
            while (q != null && i < index)
            {
                q = q.kov;
                i++;
            }
            if (q != null) return q.tart;
            else throw new HibasIndexKivetel();
        }

        public void Modosit(int index, T ertek)
        {
            if (index < 0)
                throw new HibasIndexKivetel();
            LancElem<T>? q = fej;
            int i = 0;
            while (q != null && i < index)
            {
                q = q.kov;
                i++;
            }
            if (q != null) q.tart = ertek;
            else throw new HibasIndexKivetel();

        }

        public void Torol(T ertek)
        {
            LancElem<T>? p = fej;
            LancElem<T>? elozo = null;
            do
            {
                while (p != null && !(p.tart != null && p.tart.Equals(ertek)))
                {
                    elozo = p;
                    p = p.kov;
                }
                if (p != null)
                {
                    LancElem<T>? q = p.kov;
                    if (elozo == null)
                    {
                        fej = q;
                    }
                    else
                    {
                        elozo.kov = q;
                    }
                    p = q;
                    n--;
                }
            }
            while (p != null);

        }

        public IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(this.fej);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        LancElem<T>? fej;
        LancElem<T>? aktualisElem;

        public LancoltListaBejaro(LancElem<T>? fej)
        {
            this.fej = fej;

        }
        public T Current
        {
            get
            {
                if (aktualisElem == null) throw new NincsElemKivetel();
                else
                    return aktualisElem.tart;
            }
        }

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            if (aktualisElem == null)
                aktualisElem = fej;
            else
                aktualisElem = aktualisElem.kov;
            return aktualisElem != null;
        }

        public void Reset()
        {
            aktualisElem = null;
        }
    }
}