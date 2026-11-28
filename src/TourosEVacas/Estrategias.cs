namespace Conde.TourosEVacas;

/// <summary>Como escolher o proximo palpite, dados os segredos que ainda sao possiveis.</summary>
public enum Estrategia
{
    /// <summary>O primeiro segredo ainda possivel, em ordem lexicografica. Nao pensa.</summary>
    PrimeiroPossivel,
    /// <summary>A de Knuth para o Mastermind: o palpite cuja PIOR resposta deixa menos segredos.</summary>
    MenorPiorCaso,
    /// <summary>O palpite que divide os possiveis em MAIS classes de resposta.</summary>
    MaisClasses,
}

/// <summary>
/// Monta a arvore inteira de uma estrategia contra todos os segredos e devolve, para cada
/// segredo, em quantos palpites ele e descoberto (contando o palpite certo).
/// Empates na escolha: primeiro os palpites que ainda podem ser o segredo, depois o menor indice.
/// </summary>
public static class Arvore
{
    public static int[] Palpites(Jogo j, Estrategia e, int primeiro = 0)
    {
        var saida = new int[j.Total];
        Desce(j, e, Enumerable.Range(0, j.Total).ToList(), 1, saida, primeiro);
        return saida;
    }

    static void Desce(Jogo j, Estrategia e, List<int> possiveis, int nivel, int[] saida, int? forcado)
    {
        int g = forcado ?? Escolhe(j, e, possiveis);
        var classes = new Dictionary<int, List<int>>();
        foreach (int s in possiveis)
        {
            int r = j.Resposta(g, s);
            if (!classes.TryGetValue(r, out var l)) classes[r] = l = new List<int>();
            l.Add(s);
        }
        foreach (var (r, l) in classes)
        {
            if (r == j.Acerto) { saida[l[0]] = nivel; continue; }
            Desce(j, e, l, nivel + 1, saida, null);
        }
    }

    public static int Escolhe(Jogo j, Estrategia e, List<int> possiveis)
    {
        if (possiveis.Count <= 2 || e == Estrategia.PrimeiroPossivel) return possiveis[0];
        var possivel = new bool[j.Total];
        foreach (int s in possiveis) possivel[s] = true;
        var cont = new int[j.Respostas];
        int melhor = -1;
        long melhorNota = long.MaxValue;
        for (int g = 0; g < j.Total; g++)
        {
            Array.Clear(cont);
            foreach (int s in possiveis) cont[j.Resposta(g, s)]++;
            long nota = e == Estrategia.MenorPiorCaso ? cont.Max() : -cont.Count(c => c > 0);
            // empate: palpite que ainda pode ser o segredo vem antes
            nota = nota * 2 + (possivel[g] ? 0 : 1);
            if (nota < melhorNota) { melhorNota = nota; melhor = g; }
        }
        return melhor;
    }
}
