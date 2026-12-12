using System;

namespace OE.ALGA.Adatszerkezetek
{
    using System;

    namespace OE.ALGA.Adatszerkezetek
    {
        using System;

        namespace OE.ALGA.Adatszerkezetek
        {
            public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
            {
                public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
                {
                    Suly = suly;
                }

                public float Suly { get; }
            }

            public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
            {
                private readonly int n;
                private readonly float[,] M;

                public CsucsmatrixSulyozottEgeszGraf(int n)
                {
                    this.n = n;
                    M = new float[n, n];
                    for (int i = 0; i < n; i++)
                        for (int j = 0; j < n; j++)
                            M[i, j] = float.NaN;
                }

                public int CsucsokSzama => n;

                public int ElekSzama
                {
                    get
                    {
                        int darab = 0;
                        foreach (float suly in M)
                            if (!float.IsNaN(suly))
                                darab++;
                        return darab;
                    }
                }

                public Halmaz<int> Csucsok
                {
                    get
                    {
                        FaHalmaz<int> csucsok = new FaHalmaz<int>();
                        for (int i = 0; i < n; i++)
                            csucsok.Beszur(i);
                        return csucsok;
                    }
                }

                public Halmaz<SulyozottEgeszGrafEl> Elek
                {
                    get
                    {
                        var elek = new FaHalmaz<SulyozottEgeszGrafEl>();
                        for (int i = 0; i < n; i++)
                            for (int j = 0; j < n; j++)
                                if (VezetEl(i, j))
                                    elek.Beszur(new SulyozottEgeszGrafEl(i, j, M[i, j]));
                        return elek;
                    }
                }

                public void UjEl(int honnan, int hova, float suly)
                {
                    M[honnan, hova] = suly;
                }

                public bool VezetEl(int honnan, int hova) => !float.IsNaN(M[honnan, hova]);

                public float Suly(int honnan, int hova)
                {
                    if (!VezetEl(honnan, hova))
                        throw new NincsElKivetel();
                    return M[honnan, hova];
                }

                public Halmaz<int> Szomszedai(int csucs)
                {
                    FaHalmaz<int> szomszedok = new FaHalmaz<int>();
                    for (int j = 0; j < n; j++)
                        if (VezetEl(csucs, j))
                            szomszedok.Beszur(j);
                    return szomszedok;
                }
            }

            public static class Utkereses
            {
                public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
                {
                    var tavolsag = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
                    var sor = new KupacPrioritasosSor<V>(g.CsucsokSzama,
                        (a, b) => tavolsag.Kiolvas(a) < tavolsag.Kiolvas(b));

                    g.Csucsok.Bejar(v =>
                    {
                        tavolsag.Beir(v, Equals(v, start) ? 0 : float.PositiveInfinity);
                        sor.Sorba(v);
                    });

                    while (!sor.Ures)
                    {
                        V u = sor.Sorbol();
                        float hossz = tavolsag.Kiolvas(u);
                        if (float.IsPositiveInfinity(hossz))
                            break;

                        g.Szomszedai(u).Bejar(v =>
                        {
                            float suly = g.Suly(u, v);
                            if (suly < 0)
                                throw new ArgumentException("Dijkstra algoritmusa nem kezel negatív élsúlyt.", nameof(g));

                            float ujHossz = hossz + suly;
                            if (ujHossz < tavolsag.Kiolvas(v))
                            {
                                tavolsag.Beir(v, ujHossz);
                                sor.Frissit(v);
                            }
                        });
                    }
                    return tavolsag;
                }
            }

            public static class FeszitofaKereses
            {
                public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable
                {
                    var szulo = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
                    var kulcs = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
                    var sor = new KupacPrioritasosSor<V>(g.CsucsokSzama,
                        (a, b) => kulcs.Kiolvas(a) < kulcs.Kiolvas(b));
                    var hatralevo = new FaHalmaz<V>();
                    g.Csucsok.Bejar(v =>
                    {
                        hatralevo.Beszur(v);
                        kulcs.Beir(v, Equals(v, start) ? 0 : float.PositiveInfinity);
                        sor.Sorba(v);
                    });

                    while (!sor.Ures)
                    {
                        V u = sor.Sorbol();
                        hatralevo.Torol(u);
                        g.Szomszedai(u).Bejar(v =>
                        {
                            float suly = g.Suly(u, v);
                            if (hatralevo.Eleme(v) && suly < kulcs.Kiolvas(v))
                            {
                                szulo.Beir(v, u);
                                kulcs.Beir(v, suly);
                                sor.Frissit(v);
                            }
                        });
                    }
                    return szulo;
                }

                // Kruskal az éleket súly szerint dolgozza fel, a kezdőcsúcs nem számít.
                public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g, V start)
                    where E : SulyozottGrafEl<V>, IComparable => Kruskal(g);

                public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g)
                    where E : SulyozottGrafEl<V>, IComparable
                {
                    var fa = new FaHalmaz<E>();
                    var sor = new KupacPrioritasosSor<E>(g.ElekSzama, (a, b) => a.Suly < b.Suly);
                    g.Elek.Bejar(sor.Sorba);

                    var szulo = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
                    g.Csucsok.Bejar(v => szulo.Beir(v, v));

                    V Gyoker(V v)
                    {
                        V p = szulo.Kiolvas(v);
                        if (Equals(p, v))
                            return v;
                        V gyoker = Gyoker(p);
                        szulo.Beir(v, gyoker);
                        return gyoker;
                    }

                    int komponensek = g.CsucsokSzama;
                    while (!sor.Ures && komponensek > 1)
                    {
                        E el = sor.Sorbol();
                        V a = Gyoker(el.Honnan);
                        V b = Gyoker(el.Hova);
                        if (!Equals(a, b))
                        {
                            fa.Beszur(el);
                            szulo.Beir(a, b);
                            komponensek--;
                        }
                    }
                    return fa;
                }
            }
        }
    }

}
