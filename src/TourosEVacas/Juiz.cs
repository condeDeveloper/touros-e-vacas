namespace Conde.TourosEVacas;

/// <summary>
/// Duas conferencias que nao passam pela tabela de respostas nem pela arvore.
/// </summary>
public static class Juiz
{
    /// <summary>
    /// Quantos segredos dao a resposta (touros, vacas) a um palpite qualquer, por conta:
    /// escolhem-se as k = t + v posicoes do segredo que usam simbolos do palpite (C(K,k)),
    /// quais delas sao touros (C(k,t)), os simbolos do palpite que vao nas outras k - t sem
    /// cair em casa (inclusao-exclusao) e os simbolos de fora nas K - k posicoes restantes.
    /// </summary>
    public static long Classe(int n, int kk, int t, int v)
    {
        int k = t + v;
        if (k > kk || t > kk) return 0;
        // arranjos de m posicoes nao-touro com simbolos do palpite, sem nenhuma em casa:
        // cada posicao tem 1 simbolo proibido (o dela), e sobram kk - t simbolos do palpite
        int m = k - t, disp = kk - t;
        long semCasa = 0;
        for (int j = 0; j <= m; j++)
        {
            long termo = Binom(m, j) * Arranjos(disp - j, m - j);
            semCasa += j % 2 == 0 ? termo : -termo;
        }
        return Binom(kk, k) * Binom(k, t) * semCasa * Arranjos(n - kk, kk - k);
    }

    static long Binom(int a, int b)
    {
        if (b < 0 || b > a) return 0;
        long r = 1;
        for (int i = 1; i <= b; i++) r = r * (a - b + i) / i;
        return r;
    }

    static long Arranjos(int a, int b)
    {
        if (b < 0 || b > a) return 0;
        long r = 1;
        for (int i = 0; i < b; i++) r *= a - i;
        return r;
    }

    /// <summary>
    /// Joga a partida de verdade contra um segredo: a cada palpite filtra os possiveis
    /// comparando os vetores de simbolos de novo (sem a tabela), ate acertar.
    /// </summary>
    public static int Joga(Jogo j, Estrategia e, int segredo, int primeiro = 0)
    {
        var possiveis = Enumerable.Range(0, j.Total).ToList();
        int g = primeiro;
        for (int palpites = 1; ; palpites++)
        {
            var resp = Jogo.Compara(j.Segredos[g], j.Segredos[segredo]);
            if (resp.touros == j.K) return palpites;
            possiveis = possiveis.Where(s => Jogo.Compara(j.Segredos[g], j.Segredos[s]) == resp).ToList();
            g = Arvore.Escolhe(j, e, possiveis);
        }
    }
}
