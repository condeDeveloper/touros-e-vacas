namespace Conde.TourosEVacas;

/// <summary>
/// Touros e vacas (Bulls and Cows): o segredo tem K simbolos diferentes, tirados de N
/// (no jogo de sempre, 4 algarismos diferentes de 0 a 9: 5.040 segredos). A cada palpite
/// vem a resposta: touros = simbolos certos no lugar certo; vacas = simbolos certos no
/// lugar errado.
/// </summary>
public sealed class Jogo
{
    public int N { get; }
    public int K { get; }

    /// <summary>Todos os segredos, em ordem lexicografica, como vetores de simbolos.</summary>
    public IReadOnlyList<int[]> Segredos { get; }

    readonly byte[] _resposta;   // [palpite * total + segredo] = touros * (K+1) + vacas

    public int Total => Segredos.Count;

    public static readonly Jogo Classico = new(10, 4);

    public Jogo(int n, int k)
    {
        N = n; K = k;
        var lista = new List<int[]>();
        Gera(new int[k], 0, 0, lista);
        Segredos = lista;
        int t = lista.Count;
        _resposta = new byte[t * t];
        for (int g = 0; g < t; g++)
            for (int s = 0; s < t; s++)
            {
                var (b, c) = Compara(lista[g], lista[s]);
                _resposta[g * t + s] = (byte)(b * (k + 1) + c);
            }
    }

    void Gera(int[] atual, int pos, int usados, List<int[]> saida)
    {
        if (pos == K) { saida.Add((int[])atual.Clone()); return; }
        for (int d = 0; d < N; d++)
        {
            if ((usados >> d & 1) != 0) continue;
            atual[pos] = d;
            Gera(atual, pos + 1, usados | 1 << d, saida);
        }
    }

    public static (int touros, int vacas) Compara(int[] palpite, int[] segredo)
    {
        int touros = 0, comuns = 0;
        for (int i = 0; i < palpite.Length; i++)
        {
            if (palpite[i] == segredo[i]) touros++;
            if (Array.IndexOf(segredo, palpite[i]) >= 0) comuns++;
        }
        return (touros, comuns - touros);
    }

    public int Resposta(int palpite, int segredo) => _resposta[palpite * Total + segredo];

    /// <summary>A resposta de acerto: K touros.</summary>
    public int Acerto => K * (K + 1);

    public int Respostas => (K + 1) * (K + 1);

    public string Texto(int segredo) => string.Concat(Segredos[segredo]);
}
