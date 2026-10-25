using System;

namespace OE.ALGA.Optimalizalas
{
    public class HatizsakProblema
    {
        public readonly int n;
        public readonly int Wmax;
        public readonly int[] w;
        public readonly float[] p;

        public HatizsakProblema(int n, int wmax, int[] w, float[] p)
        {
            this.n = n;
            Wmax = wmax;
            this.w = w;
            this.p = p;
        }

        public int OsszSuly(bool[] pakolas)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    sum += w[i];
                }
            }
            return sum;
        }

        public float OsszErtek(bool[] pakolas)
        {
            float sum = 0;
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    sum += p[i];
                }
            }
            return sum;
        }

        public bool Ervenyes(bool[] pakolas)
        {
            if (OsszSuly(pakolas) <= Wmax)
                return true;
            return false;
        }
    }

    public class NyersEro<T>
    {
        int m;
        Func<int, T> generator;
        Func<T, float> josag;
        public int LepesSzam { get; private set; }

        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }

        public T OptimalisMegoldas()
        {
            T o = generator(1);
            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);
                LepesSzam++;
                if (josag(x) > josag(o))
                {
                    o = x;
                }
            }
            return o;
        }
    }

    public class NyersEroHatizsakPakolas
    {
        public int LepesSzam { get; private set; }
        HatizsakProblema problema;

        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        public bool[] Generator(int i)
        {
            bool[] pakolas = new bool[problema.n];
            for (int j = 0; j < problema.n; j++)
            {
                pakolas[j] = (i % 2 == 1);
                i = i / 2;
            }

            return pakolas;
        }

        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
                return -1;
            else
                return (problema.OsszErtek(pakolas));
        }

        public bool[] OptimalisMegoldas()
        {
            NyersEro<bool[]> uj = new NyersEro<bool[]>((int)Math.Pow(2, (problema.n)), Generator, Josag);
            bool[] eredmeny = uj.OptimalisMegoldas();
            LepesSzam = uj.LepesSzam;
            return eredmeny;
        }

        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }
}
