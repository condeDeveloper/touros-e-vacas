using Conde.TourosEVacas;

namespace Conde.TourosEVacas.Testes;

public class JuizTestes
{
    [Theory]
    [InlineData(10, 4)]
    [InlineData(10, 3)]
    [InlineData(6, 4)]
    [InlineData(7, 3)]
    [InlineData(5, 2)]
    public void A_conta_fechada_bate_com_a_contagem_em_toda_resposta(int n, int k)
    {
        var j = new Jogo(n, k);
        long soma = 0;
        foreach (var (t, v, segredos) in Medidas.Classes(j))
        {
            Assert.Equal(segredos, Juiz.Classe(n, k, t, v));
            soma += segredos;
        }
        Assert.Equal(j.Total, soma);
    }

    [Theory]
    [InlineData(Estrategia.PrimeiroPossivel)]
    [InlineData(Estrategia.MenorPiorCaso)]
    [InlineData(Estrategia.MaisClasses)]
    public void A_partida_jogada_bate_com_a_arvore(Estrategia e)
    {
        var j = Jogo.Classico;
        var arvore = Medidas.PalpitesClassico(e);
        for (int s = 0; s < j.Total; s += 401)
            Assert.Equal(arvore[s], Juiz.Joga(j, e, s));
    }

    [Fact]
    public void Na_versao_6_por_4_a_partida_bate_em_todo_segredo()
    {
        var j = new Jogo(6, 4);
        foreach (var e in Enum.GetValues<Estrategia>())
        {
            var arvore = Arvore.Palpites(j, e);
            for (int s = 0; s < j.Total; s++)
                Assert.Equal(arvore[s], Juiz.Joga(j, e, s));
        }
    }

    [Fact]
    public void O_otimo_nunca_e_pior_que_uma_estrategia()
    {
        foreach (var (n, k) in new[] { (5, 3), (6, 3), (5, 4) })
        {
            var v = Medidas.Versao(n, k);
            Assert.True(v.otimo <= v.menorPior && v.otimo <= v.maisClasses && v.otimo <= v.primeiro);
        }
    }
}
