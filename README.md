# Touros e vacas

O avô do Mastermind. O segredo tem **4 algarismos diferentes** (5.040 segredos).
A cada palpite vem a resposta: **touros** são os algarismos certos no lugar certo,
**vacas** os certos no lugar errado. `1234` contra o segredo `1356` dá 1 touro e 1
vaca.

Este repositório joga **três estratégias contra todos os 5.040 segredos**,
árvore inteira, e mede quantos palpites cada uma gasta. Nas versões menores do
jogo, uma busca exaustiva acha o **pior caso ótimo**, o mínimo que qualquer
estratégia consegue, e compara com as três.

## Como rodar

```bash
dotnet test testes/TourosEVacas.Testes/TourosEVacas.Testes.csproj -c Release --filter "Category!=Pesado"
dotnet test testes/TourosEVacas.Testes/TourosEVacas.Testes.csproj -c Release --filter "Category=Pesado"   # ~3 min
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- classes
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- estrategias
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- otimo
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- otimo 10x3
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz
```

## As estratégias

- **PrimeiroPossivel**: chuta o primeiro segredo ainda possível, em ordem. Não
  pensa.
- **MenorPiorCaso**: a regra de Knuth para o Mastermind. Escolhe, entre **todos**
  os 5.040 palpites, o que deixa menos segredos na pior resposta.
- **MaisClasses**: escolhe o palpite que divide os possíveis no **maior número**
  de respostas diferentes.

Nos empates, primeiro vêm os palpites que ainda podem ser o segredo, e depois o
de menor índice. O primeiro palpite é sempre `0123`: por simetria, todos são
equivalentes.

## O juiz

- **Uma conta fechada** para quantos segredos dão cada resposta. Ela escolhe as
  posições que usam algarismos do palpite, quais delas são touros, os algarismos
  que vão nas outras sem cair em casa (por inclusão-exclusão) e os de fora. Bate
  com a contagem nas 15 combinações de touros e vacas, em cinco tamanhos de jogo.
- **A partida jogada**: o juiz joga contra um segredo de verdade, refiltrando os
  possíveis a cada palpite pela comparação dos algarismos, sem a tabela de
  respostas. Bate com a árvore em todos os 5.040 segredos da PrimeiroPossivel, numa
  amostra de 137 de cada uma das outras duas e em todos os segredos da versão de 6
  símbolos e 4 casas.

## As 14 respostas ao primeiro palpite

```
touros vacas  segredos        touros vacas  segredos
     0     0       360             1     3         8
     0     1     1.440             2     0       180
     0     2     1.260             2     1        72
     0     3       264             2     2         6
     0     4         9             3     0        24
     1     0       480             3     1         0
     1     1       720             4     0         1
     1     2       216
```

## As três estratégias

```
estrategia          total   media    pior   segredos achados em 1, 2, 3, ... palpites
PrimeiroPossivel    28.024  5,5603     9   1 13 108 596 1668 1768 752 129 5
MenorPiorCaso       27.139  5,3847     7   1 3 44 515 2124 2151 202
MaisClasses         26.751  5,3077     8   1 11 80 556 2277 1929 183 3
```

## O pior caso ótimo

Busca exaustiva com memória por conjunto de possíveis e um corte por contagem:
com `d` palpites e `R` respostas, dá para separar no máximo `1 + (R − 1)·f(d − 1)`
segredos. `N` é o número de símbolos e `K` o de casas.

```
 N  K  segredos  otimo        nos   primeiro  menorPior  maisClasses
 4  2        12      3         16          3          3            3
 5  2        20      4         51          4          4            4
 6  2        30      4         40          5          4            4
 4  3        24      4         62          4          4            4
 5  3        60      4         88          5          4            4
 6  3       120      5     13.248          6          5            5
 7  3       210      5        512          7          5            5
 5  4       120      5     14.583          6          5            5
 6  4       360      5     88.711          6          5            5
10  3       720      6    520.096          9          6            7
```

A busca não terminou em 5 minutos com 8 símbolos e 3 casas (336 segredos), nem com
7 e 4 (840). O jogo clássico, 10 e 4, ficou fora do alcance.

## O que isto mediu

1. **A melhor média não é o melhor pior caso.** A MaisClasses acha o segredo em
   5,3077 palpites na média, menos que a de Knuth (5,3847), mas deixa 3 segredos
   para o oitavo palpite. A de Knuth fecha todos em 7.
2. **Com 10 símbolos e 3 casas, o ótimo é 6, e a MaisClasses precisa de 7.** Em
   nenhuma das nove versões menores ela perdia do ótimo. A de Knuth acerta o ótimo
   em todas as dez versões medidas.
3. **Chutar o primeiro possível custa até 3 palpites a mais que o ótimo.** Com 10
   símbolos e 3 casas, ela chega a 9 palpites, contra 6. No jogo clássico, 5
   segredos só caem no nono.
4. **A resposta mais comum ao primeiro palpite é "0 touros e 1 vaca", com 1.440
   dos 5.040 segredos (28,6%).** "3 touros e 1 vaca" é impossível: se três
   algarismos estão no lugar, o quarto não tem para onde ir. Ficam 14 respostas
   possíveis.

## O que as medidas me corrigiram

Nada quebrou. A conta fechada e a contagem bateram de primeira, e a partida
jogada também. A única surpresa foi de tempo: a busca do ótimo terminou o 10×3
(720 segredos) em 173 segundos e não terminou o 8×3 (336) em 5 minutos. A
tabela registra só o que terminou.

## Licença

MIT.
