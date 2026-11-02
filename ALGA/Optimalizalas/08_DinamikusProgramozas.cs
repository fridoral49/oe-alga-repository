using System;

namespace OE.ALGA.Optimalizalas
{
    public class DinamikusHatizsakPakolas
    {
        HatizsakProblema problema;
        public int LepesSzam { get; private set; }

        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        float[,] TablazatFeltoltes()
        {
            LepesSzam = 0;
            float[,] F = new float[problema.n + 1, problema.Wmax + 1];
            for (int i =0; i <= problema.n; i++)
            {
                F[i, 0] = 0;
            }
            for (int j = 0; j <= problema.Wmax; j++)
            {
                F[0, j] = 0;
            }
            for (int i = 1; i <= problema.n; i++)
            {
                for (int j = 1; j <= problema.Wmax; j++)
                {
                    LepesSzam++;
                    if (j >= problema.w[i - 1])
                    {
                        F[i, j] = Math.Max(F[i - 1, j], F[i - 1, j - problema.w[i - 1]] + problema.p[i - 1]);
                    }
                    else
                    {
                        F[i, j] = F[i - 1, j];
                    }
                }
            }
            return F;
        }

        public float OptimalisErtek()
        {
            float[,] F = TablazatFeltoltes();
            return (float)F[problema.n, problema.Wmax];
        }

        public bool[] OptimalisMegoldas()
        {
            float[,] F = TablazatFeltoltes();
            bool[] megoldas = new bool[problema.n];
            int i = problema.n;
            int j = problema.Wmax;
            while (i > 0)
            {
                if (F[i, j] != F[i - 1, j])
                {
                    megoldas[i-1] = true;
                    j -= problema.w[i-1];
                }
                i--;
            }

            return megoldas;
        }
    }
}
