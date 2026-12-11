# VidaPet: rastreabilidade modelo-código (TP2)

Fernando Leite Rodrigues · Projeto de Bloco: Desenvolvimento Back-End [26E4_5] · Instituto Infnet

## 1. Classes do diagrama e sua implementação

A tabela abaixo relaciona cada elemento do diagrama de classes (`docs/classes.puml`) ao arquivo que o implementa em `src/VidaPet.Standalone/` (todas sob o namespace `VidaPet.Dominio`, exceto a exceção base da biblioteca do .NET), conferindo propriedades, construtores, métodos e relacionamentos.

| Classe do diagrama      | Arquivo em `src/`                                 | Observação                                                   |
| ----------------------- | ------------------------------------------------- | ------------------------------------------------------------ |
| `EspecieAnimal`         | `src/VidaPet.Standalone/EspecieAnimal.cs`         | Corresponde ao enum do diagrama (`Cao`, `Gato`), usado por `Animal` e ligado à conversão/validação de entrada no menu (ver seção 2). |
| `SituacaoConsulta`      | `src/VidaPet.Standalone/SituacaoConsulta.cs`      | Corresponde ao enum do diagrama (`Agendada`, `Realizada`, `Cancelada`), controlando o ciclo de vida de `Consulta`. |
| `Exception`             | Biblioteca do .NET (`System.Exception`)           | Classe base externa (`<<library>>`) herdada por `RegraNegocioException`, sem arquivo próprio no projeto. |
| `RegraNegocioException` | `src/VidaPet.Standalone/RegraNegocioException.cs` | Herda de `Exception` com construtor por mensagem e é lançada por `Consulta` e `ClinicaAgenda` nas recusas de regra de negócio. |
| `Animal`                | `src/VidaPet.Standalone/Animal.cs`                | Corresponde ao diagrama com construtor de 5 parâmetros; `Especie` tem apenas `{ get; }` e as demais têm `{ get; private set; }` (ver seção 2 sobre a espécie). |
| `Veterinario`           | `src/VidaPet.Standalone/Veterinario.cs`           | Corresponde ao diagrama com `Nome` e `Crmv` em `{ get; private set; }` e construtor de 2 parâmetros. |
| `Consulta`              | `src/VidaPet.Standalone/Consulta.cs`              | Corresponde ao diagrama (`Animal`, `Veterinario`, `Data` e `Horario` somente leitura; `Situacao` e `Observacoes` com `{ get; private set; }`) e centraliza as regras de cancelamento, realização e ocupação de horário. |
| `ClinicaAgenda`         | `src/VidaPet.Standalone/ClinicaAgenda.cs`         | Corresponde ao diagrama, compondo as listas de `Animal`, `Veterinario` e `Consulta` e centralizando cadastros, consultas do dia, validação de disponibilidade e agendamento. |

`Program.cs` atua como camada de interface no console (representada como `Menu` nos diagramas de sequência e de comunicação) e não figura como classe no diagrama de classes.

## 2. Divergências e decisões

Regra do TP2: o código deriva do modelo. Quando os dois divergem, o diagrama muda
primeiro e a mudança é registrada aqui.

| Data       | Divergência                                                  | Decisão                                                      |
| ---------- | ------------------------------------------------------------ | ------------------------------------------------------------ |
| 09/12/2026 | A especificação do UC01 (passo 2 e fluxo 2a) diz que o sistema verifica se a espécie informada é cão ou gato e recusa outros valores, mas no modelo o tipo `EspecieAnimal` já restringe os valores possíveis a `Cao` e `Gato`, deslocando a rejeição de texto inválido (como "papagaio") para a conversão de entrada no menu antes da chamada ao construtor. | A verificação de texto inválido de espécie permanece no menu antes de instanciar `Animal`, mantendo `EspecieAnimal` restrito a `Cao` e `Gato` no modelo para que o domínio receba apenas valores já tipados e válidos. |
| 09/12/2026 | UC03 (Recusa na verificação de disponibilidade — ramos 6a–6c): o menu retorna à seleção de veterinário e data (passo 3) em vez de voltar apenas ao horário (passo 5). | Como `VerificarDisponibilidade` sinaliza recusas via `RegraNegocioException` única, o menu retorna ao passo 3, evitando reentrada em horário sem caminho de desistência e mantendo o modelo de exceções enxuto. |
| 09/12/2026 | UC04 (Agenda vazia no dia — fluxo 2a): o código avisa que não há consultas no dia e encerra a operação em vez de retornar ao passo 1. | O código encerra a operação, evitando um laço sem saída quando a data consultada não possui atendimentos e mantendo a navegação previsível no console. |