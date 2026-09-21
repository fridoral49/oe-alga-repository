using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T>, IEnumerable<T> where T : IVegrehajthato
    {
        public Func<T, bool> BejaroFeltetel { get; set; }
        public FeltetelesFeladatTarolo(int meret) : base(meret)
        {
        }

        public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel != null && feltetel(tarolo[i]))
                {                       
                    tarolo[i].Vegrehajtas();
                }
            }
        }

        public new IEnumerator<T> GetEnumerator()
        {
            Func<T, bool> feltetel = BejaroFeltetel ?? ((T elem) => true);
            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, feltetel);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class FeltetelesFeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;
        private int n;
        private Func<T, bool> bejaroFeltetel;
        int aktualisIndex = -1;

        public FeltetelesFeladatTaroloBejaro(T[] tarolo, int n, Func<T, bool> bejaroFeltetel)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.bejaroFeltetel = bejaroFeltetel;
        }

        public T Current => tarolo[aktualisIndex];

        object IEnumerator.Current => Current;
        public bool MoveNext()
        {
            while (++aktualisIndex < n)
            {
                if (bejaroFeltetel != null && bejaroFeltetel(tarolo[aktualisIndex]))
                {
                    return true;
                }
            }
            return false;
            
        }

        public void Reset()
        {
            aktualisIndex = -1;
        }

        public void Dispose()
        {
        }
    }
}
