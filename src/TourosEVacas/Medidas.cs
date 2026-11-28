namespace Conde.TourosEVacas;

/// <summary>Tudo que o README afirma sai daqui, e o MedidasTestes prende.</summary>
public static class Medidas
{
    /// <summary>Quantos segredos caem em cada resposta (touros, vacas) ao primeiro palpite.</summary>
    public static IReadOnlyList<(int touros, int vacas, int segredos)> Classes(Jogo j)
    {
        var cont = new int[j.Respostas];
        for (int s = 0; s < j.Total; s++) cont[j.Resposta(0, s)]++;
        var saida = new List<(int, int, int)>();
        for (int t = 0; t <= j.K; t++)
            for (int v = 0; t + v <= j.K; v++)
                saida.Add((t, v, cont[t * (j.K + 1) + v]));
        return saida;
    }

    public record Resultado(Estrategia Estrategia, int Total, int Pior, double Media, int[] Histograma);

    static readonly Dictionary<Estrategia, int[]> _arvores = new();

    public static int[] PalpitesClassico(Estrategia e)
    {
        lock (_arvores)
        {
            if (!_arvores.TryGetValue(e, out var p))
                _arvores[e] = p = Arvore.Palpites(Jogo.Classico, e);
            return p;
        }
    }

    public static Resultado Estrategia(Estrategia e)
    {
        var p = PalpitesClassico(e);
        var hist = new int[p.Max() + 1];
        foreach (int x in p) hist[x]++;
        return new Resultado(e, p.Sum(), p.Max(), (double)p.Sum() / p.Length, hist);
    }

    /// <summary>O pior caso otimo e o das tres estrategias, numa versao (N simbolos, K casas).</summary>
    public static (int segredos, int otimo, long nos, int primeiro, int menorPior, int maisClasses) Versao(int n, int k)
    {
        var j = new Jogo(n, k);
        var o = new Otimo(j);
        int otimo = o.PiorCaso();
        return (j.Total, otimo, o.Nos,
                Arvore.Palpites(j, TourosEVacas.Estrategia.PrimeiroPossivel).Max(),
                Arvore.Palpites(j, TourosEVacas.Estrategia.MenorPiorCaso).Max(),
                Arvore.Palpites(j, TourosEVacas.Estrategia.MaisClasses).Max());
    }
}
