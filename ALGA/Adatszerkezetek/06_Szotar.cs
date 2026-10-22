using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class SzotarElem<K, T>
    {
        public K kulcs;
        public T tart;

        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        SzotarElem<K,T>?[] E;
        Func<K, int> h;
        LancoltLista<SzotarElem<K, T>> U;

        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            this.E = new SzotarElem<K, T>[meret];
            this.h = k => Math.Abs(hasitoFuggveny(k) % E.Length);
            this.U = new LancoltLista<SzotarElem<K, T>>();
        }
        public HasitoSzotarTulcsordulasiTerulettel(int meret) : this(meret, kulcs => kulcs!.GetHashCode())
        {
            
        }

        private SzotarElem<K, T>? KulcsKeres(K kulcs)
        {

            if (E[h(kulcs)] != null && E[h(kulcs)].kulcs.Equals(kulcs))
            {
                return E[h(kulcs)];
            }
            else 
            {
                SzotarElem<K, T>? e = null;
                U.Bejar(k => { if (k.kulcs.Equals(kulcs)) e = k; });
                return e;
            }
        }

        public void Beir(K kulcs, T ertek)
        {
            SzotarElem<K, T>? e = KulcsKeres(kulcs);
            if (e != null)
            {
                e.tart = ertek;
            }
            else
            {
                SzotarElem<K, T> uj = new SzotarElem<K, T>(kulcs, ertek);
                if (E[h(kulcs)] == null) { E[h(kulcs)] = uj; }
                else
                {
                    U.Hozzafuz(uj);
                }
            }
        }

        public T Kiolvas(K kulcs)
        {
            SzotarElem<K, T>? e = KulcsKeres(kulcs);
            if (e != null)
            {
                return e.tart;
            }
            else { throw new HibasKulcsKivetel(); }
        }

        public void Torol(K kulcs)
        {
            SzotarElem<K, T>? e = KulcsKeres(kulcs);
            if (e == null)
            {
                throw new HibasKulcsKivetel();
            }
            else
            {
                int index = h(kulcs);
                if (ReferenceEquals(E[index], e))
                {
                    E[index] = null;
                }
            }
        }
    }
}
