# VidaPet: rastreabilidade modelo-código (TP2)

Fernando Leite Rodrigues · Projeto de Bloco: Desenvolvimento Back-End [26E4_5] · Instituto Infnet

## 1. Classes do diagrama e sua implementação

Preenchida na etapa 4, quando o código existir.

| Classe do diagrama | Arquivo em `src/` | Observação |
|---|---|---|

## 2. Divergências e decisões

Regra do TP2: o código deriva do modelo. Quando os dois divergem, o diagrama muda
primeiro e a mudança é registrada aqui.

| Data | Divergência | Decisão |
|---|---|---|
| 09/12/2026 | A especificação do UC01 (passo 2 e fluxo 2a) diz que o sistema verifica se a espécie informada é cão ou gato e recusa outros valores, mas no modelo o tipo `EspecieAnimal` já restringe os valores possíveis a `Cao` e `Gato`, deslocando a rejeição de texto inválido (como "papagaio") para a conversão de entrada no menu antes da chamada ao construtor. | A verificação de texto inválido de espécie permanece no menu antes de instanciar `Animal`, mantendo `EspecieAnimal` restrito a `Cao` e `Gato` no modelo para que o domínio receba apenas valores já tipados e válidos. |
