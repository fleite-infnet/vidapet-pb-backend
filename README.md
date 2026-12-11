# VidaPet: Sistema de Agendamento da Clínica Veterinária

**Aluno:** Fernando Leite Rodrigues
**Disciplina:** Projeto de Bloco: Desenvolvimento Back-End [26E4_5] · Instituto Infnet
**Trilha:** C# + ASP.NET Core (.NET 10)

## Estrutura

- `docs/`: documentação e diagramas UML (fontes em PlantUML, com exportação em SVG e PNG)
  - TP1: documento de requisitos (`requisitos.md`), diagrama de casos de uso
    (`casos-de-uso`) e justificativa do escopo (`justificativa-escopo.md`)
  - TP2: diagrama de classes (`classes`), diagramas de sequência (`sequencia-uc01`, `-uc03`,
    `-uc04`, `-uc06`), diagramas de comunicação (`comunicacao-uc01`, `-uc03`, `-uc04`,
    `-uc06`) e relatório de rastreabilidade modelo-código (`rastreabilidade.md`)
- `src/`: código-fonte da implementação orientada a objetos do programa standalone (TP2). A
  versão inicial, sem orientação a objetos (TP1), está no histórico, no commit `e6d180d`.

## Uso de IA

Ferramenta utilizada: Claude (Anthropic), via Claude Code, de outubro a dezembro de 2026.

De forma geral, o uso de IA seguiu a seguinte metodologia: **tutor de aprendizado**. A IA
apresentou o passo a passo com dicas e exemplos e, depois, revisou o que foi produzido, com
questionamentos de acordo com o contexto de competência exigido pela disciplina.

### TP1

No programa standalone (`src/`), todo o código foi escrito pelo aluno. A IA explicou conceitos e
sintaxe e revisou cada etapa, sem gerar a solução. Na documentação (`docs/`), a IA redigiu a
primeira versão dos requisitos, dos casos de uso e do diagrama PlantUML a partir do enunciado e das
decisões do aluno, que revisou e aprovou o conteúdo.

### TP2

O modelo de classes e os diagramas de sequência e de comunicação foram elaborados pelo aluno –
diante das dúvidas, a IA foi consultada. A IA atuou como par de programação: fez perguntas sobre
as decisões de design, explicou notação e sintaxe do PlantUML e revisou cada diagrama contra o
enunciado e os casos de uso do TP1. Nos quatro diagramas de comunicação, a IA fez um ajuste de
formatação autorizado pelo aluno: retirou a diretiva `left to right direction` e reexportou as
imagens, para que ficassem legíveis na página, sem alterar objetos, ligações ou mensagens.

Todas as classes e o menu (`src/`) foram escritos pelo aluno. A IA explicou conceitos e sintaxe e
revisou cada classe depois de compilada, sem escrever o código. Ao final, após alguns testes
realizados pelo aluno, a IA foi acionada para executar o programa completo em uma cópia, com dados
fictícios, para confirmar os testes de casos de uso e as recusas.

Em relação aos relatórios, a IA foi invocada para indicar os pontos essenciais do relatório de
rastreabilidade, escrito pelo aluno, e para redigir o esboço inicial das seções "Estrutura" e "Uso
de IA" deste README, revisado e alterado pelo aluno; também conferiu o diagrama de classes contra
o código e revisou as tabelas.

Os resultados da IA foram conferidos pelo aluno, compilando e testando o programa e revisando os
documentos.

## Dados

Todo nome e telefone de tutor neste repositório é fictício.
