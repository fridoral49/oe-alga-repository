using System;
using System.ComponentModel.Design;

namespace OE.ALGA.Optimalizalas
{
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;
        protected int[] M;
        protected T[,] R;
        protected Func<int, T, bool> ft;
        protected Func<int, T, T[], bool> fk;
        protected Func<T[], float> josag;

        public VisszalepesesOptimalizacio(int n, int[] m, T[,] r, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            this.M = m;
            this.R = r;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        public int LepesSzam { get; protected set; }

        protected virtual void BackTrack(int szint, T[] E, ref bool van, ref T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                i++;
                LepesSzam++;

                if (ft(szint, R[szint, i - 1]))
                {
                    if (fk(szint, R[szint, i - 1], E))
                    {
                        E[szint] = R[szint, i - 1];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                O = (T[])E.Clone();
                            }
                            van = true;
                        }
                        else
                        {
                            BackTrack(szint + 1, E, ref van, ref O);
                        }
                    }
                }
            }
        }

        public T[] OptimalisMegoldas()
        {
            T[] E = new T[n];
            T[] O = new T[n];

            bool van = false;

            BackTrack(0, E, ref van, ref O);

            return van ? O : Array.Empty<T>();
        }
    }

    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;
        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }
        public int LepesSzam { get; protected set; }

        public virtual bool[] OptimalisMegoldas()
        {
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            Func<int, bool, bool> ft = (szint, r) => true;

            Func<int, bool, bool[], bool> fk =
                (szint, ertek, E) =>
                {
                    E[szint] = ertek;
                    bool ervenyes = problema.Ervenyes(E);
                    E[szint] = default;
                    return ervenyes;
                };

            Func<bool[], float> josag = (E) =>
            {
                return problema.OsszErtek(E);
            };

            var optimalizalo = new VisszalepesesOptimalizacio<bool>(problema.n, M, R, ft, fk, josag);

            bool[] eredmeny = optimalizalo.OptimalisMegoldas();

            LepesSzam = optimalizalo.LepesSzam;

            return eredmeny;
        }

        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], float> fb;
        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] m, T[,] r,
            Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag, Func<int, T[], float> fb)
            : base(n, m, r, ft, fk, josag)
        {
            this.fb = fb;
        }

        protected override void BackTrack(int szint, T[] E, ref bool van, ref T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                i++;
                LepesSzam++;
                if (ft(szint, R[szint, i - 1]))
                {
                    if (fk(szint, R[szint, i - 1], E))
                    {
                        E[szint] = R[szint, i - 1];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                O = (T[])E.Clone();
                            }
                            van = true;
                        }
                        else
                        {
                            if (josag(E) + fb(szint, E) > josag(O))
                            {
                                BackTrack(szint + 1, E, ref van, ref O);
                            }
                        }
                    }
                }
            }
        }

    }
    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        public override bool[] OptimalisMegoldas()
        {
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];

            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            SzetvalasztasEsKorlatozasOptimalizacio<bool> optimalizacio = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(
     problema.n, M, R,
     (szint, ertek) => true,
     (szint, ertek, E) =>
     {
         E[szint] = ertek;
         bool ervenyes = problema.Ervenyes(E);
         E[szint] = default;
         return ervenyes;
     },
     (pakolas) => problema.Ervenyes(pakolas) ? problema.OsszErtek(pakolas) : -1f,
     (szint, E) =>
     {
         float b = 0f;
         for (int i = szint; i < problema.n; i++)
         {
             if (problema.OsszSuly(E) + problema.w[i] <= problema.Wmax)
             {
                 b += problema.p[i];
             }
         }
         return b;
     });


            bool[] eredmeny = optimalizacio.OptimalisMegoldas();
            LepesSzam = optimalizacio.LepesSzam;
            return eredmeny;
        }
    }
}