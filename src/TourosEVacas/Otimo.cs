namespace Conde.TourosEVacas;

/// <summary>
/// O pior caso OTIMO: o menor D tal que existe uma estrategia que descobre todo segredo em
/// ate D palpites. Busca exaustiva com memoria por conjunto de possiveis e um corte por
/// contagem: com d palpites e R respostas da para separar no maximo 1 + (R - 1) f(d - 1)
/// segredos. So cabe nas versoes pequenas.
/// </summary>
public sealed class Otimo
{
    readonly Jogo _j;
    readonly Dictionary<string, int> _memo = new();   // conjunto -> maior d que FALHOU (sabido)
    readonly HashSet<string> _resolve = new();         // conjunto|d que resolve
    public long Nos { get; private set; }

    public Otimo(Jogo j) { _j = j; }

    public int PiorCaso()
    {
        var todos = Enumerable.Range(0, _j.Total).ToList();
        for (int d = 1; ; d++)
            if (Resolve(todos, d)) return d;
    }

    long Cabe(int d) => d <= 0 ? 0 : 1 + (_j.Respostas - 1) * Cabe(d - 1);

    bool Resolve(List<int> possiveis, int d)
    {
        Nos++;
        if (possiveis.Count == 0) return true;
        if (d <= 0) return false;
        if (possiveis.Count == 1) return true;
        if (possiveis.Count > Cabe(d)) return false;
        string chave = string.Join(",", possiveis);
        if (_memo.TryGetValue(chave, out int falhou) && falhou >= d) return false;
        if (_resolve.Contains(chave + "|" + d)) return true;

        // palpites em ordem de pior classe, a mais promissora primeiro
        var cont = new int[_j.Respostas];
        var ordem = new List<(int pior, int g)>();
        for (int g = 0; g < _j.Total; g++)
        {
            Array.Clear(cont);
            foreach (int s in possiveis) cont[_j.Resposta(g, s)]++;
            int pior = 0;
            for (int r = 0; r < cont.Length; r++) if (r != _j.Acerto) pior = Math.Max(pior, cont[r]);
            if (pior == possiveis.Count) continue;   // nao separa nada
            if (pior > Cabe(d - 1)) continue;
            ordem.Add((pior, g));
        }
        foreach (var (_, g) in ordem.OrderBy(x => x.pior).ThenBy(x => x.g))
        {
            var classes = new Dictionary<int, List<int>>();
            foreach (int s in possiveis)
            {
                int r = _j.Resposta(g, s);
                if (r == _j.Acerto) continue;
                if (!classes.TryGetValue(r, out var l)) classes[r] = l = new List<int>();
                l.Add(s);
            }
            bool ok = true;
            foreach (var l in classes.Values.OrderByDescending(l => l.Count))
                if (!Resolve(l, d - 1)) { ok = false; break; }
            if (ok) { _resolve.Add(chave + "|" + d); return true; }
        }
        _memo[chave] = Math.Max(falhou, d);
        return false;
    }
}
