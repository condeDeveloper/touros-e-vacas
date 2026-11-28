using Conde.TourosEVacas;

namespace Conde.TourosEVacas.Testes;

/// <summary>Todo numero do README esta preso aqui. Os valores sairam do medidor.</summary>
public class MedidasTestes
{
    [Theory]
    [InlineData(0, 0, 360)]
    [InlineData(0, 1, 1440)]
    [InlineData(0, 2, 1260)]
    [InlineData(0, 3, 264)]
    [InlineData(0, 4, 9)]
    [InlineData(1, 0, 480)]
    [InlineData(1, 1, 720)]
    [InlineData(1, 2, 216)]
    [InlineData(1, 3, 8)]
    [InlineData(2, 0, 180)]
    [InlineData(2, 1, 72)]
    [InlineData(2, 2, 6)]
    [InlineData(3, 0, 24)]
    [InlineData(3, 1, 0)]
    [InlineData(4, 0, 1)]
    public void As_respostas_ao_primeiro_palpite(int touros, int vacas, int segredos)
    {
        Assert.Contains((touros, vacas, segredos), Medidas.Classes(Jogo.Classico));
    }

    [Fact]
    public void Sao_14_respostas_possiveis_e_a_maior_tem_1440()
    {
        var c = Medidas.Classes(Jogo.Classico);
        Assert.Equal(14, c.Count(x => x.segredos > 0));
        Assert.Equal(1440, c.Max(x => x.segredos));
    }

    [Theory]
    [InlineData(Estrategia.PrimeiroPossivel, 28024, "5.5603", 9, new[] { 1, 13, 108, 596, 1668, 1768, 752, 129, 5 })]
    [InlineData(Estrategia.MenorPiorCaso, 27139, "5.3847", 7, new[] { 1, 3, 44, 515, 2124, 2151, 202 })]
    [InlineData(Estrategia.MaisClasses, 26751, "5.3077", 8, new[] { 1, 11, 80, 556, 2277, 1929, 183, 3 })]
    public void As_tres_estrategias(Estrategia e, int total, string media, int pior, int[] histograma)
    {
        var r = Medidas.Estrategia(e);
        Assert.Equal(total, r.Total);
        Assert.Equal(media, r.Media.ToString("F4", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(pior, r.Pior);
        Assert.Equal(histograma, r.Histograma.Skip(1));
        Assert.Equal(5040, histograma.Sum());
    }

    // N, K, segredos, otimo, nos da busca, primeiro possivel, menor pior caso, mais classes
    [Theory]
    [InlineData(4, 2, 12, 3, 16, 3, 3, 3)]
    [InlineData(5, 2, 20, 4, 51, 4, 4, 4)]
    [InlineData(6, 2, 30, 4, 40, 5, 4, 4)]
    [InlineData(4, 3, 24, 4, 62, 4, 4, 4)]
    [InlineData(5, 3, 60, 4, 88, 5, 4, 4)]
    [InlineData(6, 3, 120, 5, 13248, 6, 5, 5)]
    [InlineData(7, 3, 210, 5, 512, 7, 5, 5)]
    [InlineData(5, 4, 120, 5, 14583, 6, 5, 5)]
    [InlineData(6, 4, 360, 5, 88711, 6, 5, 5)]
    public void O_pior_caso_otimo_nas_versoes_pequenas(int n, int k, int segredos, int otimo, long nos,
                                                        int primeiro, int menorPior, int maisClasses)
    {
        Assert.Equal((segredos, otimo, nos, primeiro, menorPior, maisClasses), Medidas.Versao(n, k));
    }

    [Fact]
    [Trait("Category", "Pesado")]
    public void Dez_simbolos_e_tres_casas_o_otimo_e_6_e_mais_classes_precisa_de_7()
    {
        Assert.Equal((720, 6, 520_096L, 9, 6, 7), Medidas.Versao(10, 3));
    }
}
