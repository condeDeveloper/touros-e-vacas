using Conde.TourosEVacas;

namespace Conde.TourosEVacas.Testes;

public class JogoTestes
{
    [Theory]
    [InlineData(10, 4, 5040)]
    [InlineData(10, 3, 720)]
    [InlineData(6, 4, 360)]
    [InlineData(4, 2, 12)]
    public void O_numero_de_segredos_e_o_de_arranjos(int n, int k, int total)
    {
        Assert.Equal(total, new Jogo(n, k).Total);
    }

    [Theory]
    [InlineData(new[] { 1, 2, 3, 4 }, new[] { 1, 2, 3, 4 }, 4, 0)]
    [InlineData(new[] { 1, 2, 3, 4 }, new[] { 4, 3, 2, 1 }, 0, 4)]
    [InlineData(new[] { 1, 2, 3, 4 }, new[] { 1, 3, 5, 6 }, 1, 1)]
    [InlineData(new[] { 1, 2, 3, 4 }, new[] { 5, 6, 7, 8 }, 0, 0)]
    [InlineData(new[] { 0, 1, 2, 3 }, new[] { 0, 1, 3, 2 }, 2, 2)]
    public void Touros_e_vacas_de_um_palpite(int[] palpite, int[] segredo, int touros, int vacas)
    {
        Assert.Equal((touros, vacas), Jogo.Compara(palpite, segredo));
    }

    [Fact]
    public void A_tabela_de_respostas_e_simetrica()
    {
        // touros e vacas nao dependem de quem e palpite e quem e segredo
        var j = new Jogo(6, 4);
        for (int a = 0; a < j.Total; a++)
            for (int b = 0; b < j.Total; b++)
                Assert.Equal(j.Resposta(a, b), j.Resposta(b, a));
    }

    [Fact]
    public void Os_segredos_saem_em_ordem_e_sem_repetir_simbolo()
    {
        var j = Jogo.Classico;
        Assert.Equal("0123", j.Texto(0));
        Assert.Equal("9876", j.Texto(j.Total - 1));
        Assert.All(j.Segredos, s => Assert.Equal(4, s.Distinct().Count()));
    }
}
