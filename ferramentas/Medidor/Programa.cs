using System.Diagnostics;
using Conde.TourosEVacas;

if (args.Length == 0)
{
    Console.WriteLine("medidor <classes|estrategias|otimo|juiz|tudo>");
    return 1;
}

var relogio = Stopwatch.StartNew();
bool falhou = false;
switch (args[0])
{
    case "classes": Classes(); break;
    case "estrategias": Estrategias(); break;
    case "otimo": OtimoPequenas(); break;
    case "juiz": JuizContraArvore(); break;
    case "tudo": Classes(); Estrategias(); OtimoPequenas(); JuizContraArvore(); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
Console.WriteLine($"({relogio.Elapsed.TotalSeconds:F1} s)");
return falhou ? 1 : 0;

void Classes()
{
    var j = Jogo.Classico;
    Console.WriteLine($"{j.Total} segredos; respostas ao primeiro palpite ({j.Texto(0)}), contra a conta fechada");
    Console.WriteLine("touros vacas  segredos   conta");
    foreach (var (t, v, n) in Medidas.Classes(j))
    {
        long conta = Juiz.Classe(10, 4, t, v);
        if (conta != n) falhou = true;
        Console.WriteLine($"{t,6} {v,5}  {n,8}   {(conta == n ? "bate" : $"NAO BATE ({conta})")}");
    }
}

void Estrategias()
{
    Console.WriteLine("as tres estrategias contra os 5040 segredos (o primeiro palpite e sempre 0123)");
    Console.WriteLine("estrategia          total   media    pior   segredos achados em 1, 2, 3, ... palpites");
    foreach (var e in Enum.GetValues<Estrategia>())
    {
        var r = Medidas.Estrategia(e);
        Console.WriteLine($"{e,-18} {r.Total,6}  {r.Media,6:F4}  {r.Pior,4}   {string.Join(" ", r.Histograma.Skip(1))}");
    }
}

void OtimoPequenas()
{
    Console.WriteLine("o pior caso OTIMO (busca exaustiva) contra o das tres estrategias");
    Console.WriteLine(" N  K  segredos  otimo        nos   primeiro  menorPior  maisClasses");
    var versoes = args.Length > 1
        ? args.Skip(1).Select(a => (int.Parse(a.Split('x')[0]), int.Parse(a.Split('x')[1]))).ToArray()
        : new[] { (4, 2), (5, 2), (6, 2), (4, 3), (5, 3), (6, 3), (7, 3), (5, 4), (6, 4) };
    foreach (var (n, k) in versoes)
    {
        var v = Medidas.Versao(n, k);
        Console.WriteLine($"{n,2} {k,2}  {v.segredos,8}  {v.otimo,5}  {v.nos,9:N0}   {v.primeiro,8}  {v.menorPior,9}  {v.maisClasses,11}");
    }
}

void JuizContraArvore()
{
    var j = Jogo.Classico;
    foreach (var e in Enum.GetValues<Estrategia>())
    {
        var arvore = Medidas.PalpitesClassico(e);
        int div = 0, jogadas = 0;
        for (int s = 0; s < j.Total; s += e == Estrategia.PrimeiroPossivel ? 1 : 37)
        {
            jogadas++;
            if (Juiz.Joga(j, e, s) != arvore[s]) div++;
        }
        if (div != 0) falhou = true;
        Console.WriteLine($"{e,-18}: {jogadas} partidas jogadas contra a arvore, {div} divergencias");
    }
    var cls = Medidas.Classes(j);
    int respostas = cls.Count(c => c.segredos > 0);
    Console.WriteLine($"respostas possiveis no jogo classico: {respostas} de {cls.Count} pares com touros + vacas <= 4");
}
