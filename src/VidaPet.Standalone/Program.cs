// ==========================================
// VidaPet.Standalone - TP2 Projeto de Bloco: Desenvolvimento Back-End [26E4_5] - Instituto Infnet
// Fernando Leite Rodrigues
// 09/12/2026
// ==========================================

using System.Globalization;
using VidaPet.Dominio;

ClinicaAgenda agenda = new ClinicaAgenda();
bool executando = true;

while (executando)
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("         SISTEMA VIDAPET - TP2          ");
    Console.WriteLine("========================================");
    Console.WriteLine("1. Cadastrar animal (UC01)");
    Console.WriteLine("2. Cadastrar veterinário (UC02)");
    Console.WriteLine("3. Agendar consulta (UC03)");
    Console.WriteLine("4. Cancelar consulta (UC04)");
    Console.WriteLine("5. Agenda do dia (UC05)");
    Console.WriteLine("6. Registrar consulta realizada (UC06)");
    Console.WriteLine("0. Sair");
    Console.WriteLine("----------------------------------------");
    Console.Write("Escolha uma opção (0-6): ");

    string? opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            CadastrarAnimal();
            break;

        case "2":
            CadastrarVeterinario();
            break;

        case "3":
            AgendarConsulta();
            break;

        case "4":
            CancelarConsulta();
            break;

        case "5":
            ExibirAgendaDia();
            break;

        case "6":
            RegistrarConsultaRealizada();
            break;

        case "0":
            executando = false;
            Console.WriteLine("\nEncerrando o programa. Até logo!");
            break;

        default:
            Console.WriteLine("\n[Falha] Opção inválida! Escolha um número entre 0 e 6.");
            Pausar();
            break;
    }
}

// ==========================================
// FUNÇÕES LOCAIS DE OPERAÇÃO (UC01 - UC06)
// ==========================================

void CadastrarAnimal()
{
    Console.Clear();
    Console.WriteLine("--- UC01: Cadastrar Animal ---");

    Console.Write("Nome do animal: ");
    string nome = Console.ReadLine()?.Trim() ?? string.Empty;

    EspecieAnimal especie = LerEspecie();
    int idade = LerInteiro("Idade (anos): ");

    Console.Write("Nome do tutor: ");
    string nomeTutor = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("Telefone do tutor: ");
    string telefoneTutor = Console.ReadLine()?.Trim() ?? string.Empty;

    Animal animal = agenda.CadastrarAnimal(nome, especie, idade, nomeTutor, telefoneTutor);

    Console.WriteLine("\n[Sucesso] Animal cadastrado:");
    Console.WriteLine($" - Nome: {animal.Nome}");
    Console.WriteLine($" - Espécie: {animal.Especie}");
    Console.WriteLine($" - Idade: {animal.Idade}");
    Console.WriteLine($" - Tutor: {animal.NomeTutor}");
    Console.WriteLine($" - Telefone: {animal.TelefoneTutor}");

    Pausar();
}

void CadastrarVeterinario()
{
    Console.Clear();
    Console.WriteLine("--- UC02: Cadastrar Veterinário ---");

    Console.Write("Nome do veterinário: ");
    string nome = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("CRMV: ");
    string crmv = Console.ReadLine()?.Trim() ?? string.Empty;

    Veterinario veterinario = agenda.CadastrarVeterinario(nome, crmv);

    Console.WriteLine("\n[Sucesso] Veterinário cadastrado:");
    Console.WriteLine($" - Nome: {veterinario.Nome}");
    Console.WriteLine($" - CRMV: {veterinario.Crmv}");

    Pausar();
}

void AgendarConsulta()
{
    Console.Clear();
    Console.WriteLine("--- UC03: Agendar Consulta ---");

    // Passos 1–2: escolha do animal
    Animal? animal = EscolherAnimal();
    if (animal is null)
    {
        Pausar();
        return;
    }

    Console.WriteLine($"\nAnimal selecionado: {animal.Nome} | Tutor: {animal.NomeTutor}");

    // Declaração antes do laço para uso nos passos 7 e 8
    Veterinario veterinario;
    DateOnly data;
    TimeOnly horario;

    // Passos 3–6: veterinário, data, agenda do dia, horário e verificação
    while (true)
    {
        Veterinario? veterinarioEscolhido = EscolherVeterinario();
        if (veterinarioEscolhido is null)
        {
            Pausar();
            return;
        }

        veterinario = veterinarioEscolhido;
        data = LerData("Data da consulta");

        IReadOnlyList<Consulta> consultasDoDia = agenda.ObterAgendaDia(veterinario, data);
        Console.WriteLine($"\nAgenda de {veterinario.Nome} em {data:dd/MM/yyyy}:");
        MostrarConsultas(consultasDoDia);

        horario = LerHorario("Horário da consulta");

        try
        {
            agenda.VerificarDisponibilidade(veterinario, data, horario);
            break;
        }
        catch (RegraNegocioException ex)
        {
            Console.WriteLine($"\n[Recusa] {ex.Message}");
            Console.WriteLine("Retornando à escolha de veterinário e data...\n");
        }
    }

    // Passo 7: confirmação
    Console.Write("\nConfirmar agendamento (S/N)? ");
    string confirmacao = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

    if (confirmacao != "S")
    {
        Console.WriteLine("\n[Cancelado] Nada foi registrado.");
        Pausar();
        return;
    }

    // Passo 8: efetivação com revalidação no domínio
    try
    {
        Consulta consulta = agenda.AgendarConsulta(animal, veterinario, data, horario);

        Console.WriteLine("\n[Sucesso] Consulta agendada:");
        Console.WriteLine($" - Animal: {consulta.Animal.Nome}");
        Console.WriteLine($" - Veterinário: {consulta.Veterinario.Nome}");
        Console.WriteLine($" - Data: {consulta.Data:dd/MM/yyyy}");
        Console.WriteLine($" - Horário: {consulta.Horario:HH:mm}");
        Console.WriteLine($" - Situação: {consulta.Situacao}");
    }
    catch (RegraNegocioException ex)
    {
        Console.WriteLine($"\n[Falha] {ex.Message}");
    }

    Pausar();
}

void CancelarConsulta()
{
    Console.Clear();
    Console.WriteLine("--- UC04: Cancelar Consulta ---");

    // Passo 1: veterinário e data
    Veterinario? veterinario = EscolherVeterinario();
    if (veterinario is null)
    {
        Pausar();
        return;
    }

    DateOnly data = LerData("Data da consulta");

    // Passos 2 e 3 (e fluxo alternativo 2a: lista vazia -> null)
    IReadOnlyList<Consulta> consultasDoDia = agenda.ObterAgendaDia(veterinario, data);
    Consulta? consulta = EscolherConsulta(consultasDoDia);
    if (consulta is null)
    {
        Pausar();
        return;
    }

    // Passo 4 e fluxo alternativo 4a
    try
    {
        consulta.ValidarCancelamento();
    }
    catch (RegraNegocioException ex)
    {
        Console.WriteLine($"\n[Recusa] {ex.Message} (Situação atual: {consulta.Situacao}).");
        Pausar();
        return;
    }

    // Passo 5 e fluxo alternativo 5a
    Console.Write("\nConfirmar cancelamento (S/N)? ");
    string confirmacao = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

    if (confirmacao != "S")
    {
        Console.WriteLine("\n[Cancelado] Nada foi alterado.");
        Pausar();
        return;
    }

    // Efetivação com revalidação
    try
    {
        consulta.Cancelar();
        Console.WriteLine($"\n[Sucesso] Consulta de {consulta.Animal.Nome} às {consulta.Horario:HH:mm} cancelada. Situação: {consulta.Situacao}.");
    }
    catch (RegraNegocioException ex)
    {
        Console.WriteLine($"\n[Falha] {ex.Message} (Situação atual: {consulta.Situacao}).");
    }

    Pausar();
}

void ExibirAgendaDia()
{
    Console.Clear();
    Console.WriteLine("--- UC05: Agenda do Dia ---");

    Veterinario? veterinario = EscolherVeterinario();
    if (veterinario is null)
    {
        Pausar();
        return;
    }

    DateOnly data = LerData("Data da agenda");
    IReadOnlyList<Consulta> consultasDoDia = agenda.ObterAgendaDia(veterinario, data);

    Console.WriteLine($"\nConsultas de {veterinario.Nome} em {data:dd/MM/yyyy}:");
    MostrarConsultas(consultasDoDia);

    Pausar();
}

void RegistrarConsultaRealizada()
{
    Console.Clear();
    Console.WriteLine("--- UC06: Registrar Consulta Realizada ---");

    // Passo 1: veterinário solicitante e data
    Veterinario? solicitante = EscolherVeterinario();
    if (solicitante is null)
    {
        Pausar();
        return;
    }

    DateOnly data = LerData("Data da consulta");

    // Passos 2 e 3 (e fluxo alternativo 2a: lista vazia -> null)
    IReadOnlyList<Consulta> consultasDoDia = agenda.ObterAgendaDia(solicitante, data);
    Consulta? consulta = EscolherConsulta(consultasDoDia);
    if (consulta is null)
    {
        Pausar();
        return;
    }

    // Passo 4 e fluxos alternativos 4a e 4b
    try
    {
        consulta.ValidarRealizacao(solicitante);
    }
    catch (RegraNegocioException ex)
    {
        Console.WriteLine($"\n[Recusa] {ex.Message} (Situação atual: {consulta.Situacao}).");
        Pausar();
        return;
    }

    // Passo 5 e fluxo alternativo 5a (observações vazias cancelam o registro)
    Console.Write("\nObservações do atendimento (deixe em branco para desistir): ");
    string observacoes = (Console.ReadLine() ?? string.Empty).Trim();

    if (string.IsNullOrWhiteSpace(observacoes))
    {
        Console.WriteLine("\n[Cancelado] Nenhuma observação informada; consulta não marcada como realizada.");
        Pausar();
        return;
    }

    // Efetivação com revalidação
    try
    {
        consulta.MarcarComoRealizada(solicitante, observacoes);
        Console.WriteLine($"\n[Sucesso] Consulta de {consulta.Animal.Nome} às {consulta.Horario:HH:mm} marcada como {consulta.Situacao}.");
        Console.WriteLine($" - Observações: {consulta.Observacoes}");
    }
    catch (RegraNegocioException ex)
    {
        Console.WriteLine($"\n[Falha] {ex.Message} (Situação atual: {consulta.Situacao}).");
    }

    Pausar();
}

// ==========================================
// FUNÇÕES LOCAIS DE LEITURA E SELEÇÃO
// ==========================================

int LerInteiro(string rotulo)
{
    while (true)
    {
        Console.Write(rotulo);
        string? entrada = Console.ReadLine();

        if (int.TryParse(entrada, out int valor))
            return valor;

        Console.WriteLine("[Falha] Digite um número inteiro válido.");
    }
}

DateOnly LerData(string rotulo)
{
    while (true)
    {
        Console.Write($"{rotulo} (dd/MM/yyyy): ");
        string? entrada = Console.ReadLine()?.Trim();

        if (!string.IsNullOrEmpty(entrada) &&
            DateOnly.TryParseExact(entrada, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly data))
        {
            return data;
        }

        Console.WriteLine("[Falha] Data inválida. Use o formato dd/MM/yyyy.");
    }
}

TimeOnly LerHorario(string rotulo)
{
    while (true)
    {
        Console.Write($"{rotulo} (HH:mm): ");
        string? entrada = Console.ReadLine()?.Trim();

        if (!string.IsNullOrEmpty(entrada) &&
            TimeOnly.TryParseExact(entrada, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly horario))
        {
            return horario;
        }

        Console.WriteLine("[Falha] Horário inválido. Use o formato HH:mm.");
    }
}

EspecieAnimal LerEspecie()
{
    while (true)
    {
        Console.Write("Espécie (Cão/Cao ou Gato): ");
        string? entrada = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (entrada == "cao" || entrada == "cão")
            return EspecieAnimal.Cao;

        if (entrada == "gato")
            return EspecieAnimal.Gato;

        Console.WriteLine("[Falha] Espécie não aceita pela clínica (apenas Cão ou Gato).");
    }
}

Animal? EscolherAnimal()
{
    IReadOnlyList<Animal> animais = agenda.ListarAnimais();

    if (animais.Count == 0)
    {
        Console.WriteLine("[Aviso] Nenhum animal cadastrado.");
        return null;
    }

    Console.WriteLine("\nAnimais cadastrados:");
    for (int i = 0; i < animais.Count; i++)
    {
        Animal a = animais[i];
        Console.WriteLine($"{i + 1}. {a.Nome} ({a.Especie}, {a.Idade} ano(s)) - Tutor: {a.NomeTutor}");
    }

    while (true)
    {
        int escolha = LerInteiro("Escolha o número do animal: ");
        if (escolha >= 1 && escolha <= animais.Count)
            return animais[escolha - 1];

        Console.WriteLine($"[Falha] Escolha um número entre 1 e {animais.Count}.");
    }
}

Veterinario? EscolherVeterinario()
{
    IReadOnlyList<Veterinario> veterinarios = agenda.ListarVeterinarios();

    if (veterinarios.Count == 0)
    {
        Console.WriteLine("[Aviso] Nenhum veterinário cadastrado.");
        return null;
    }

    Console.WriteLine("\nVeterinários cadastrados:");
    for (int i = 0; i < veterinarios.Count; i++)
    {
        Veterinario v = veterinarios[i];
        Console.WriteLine($"{i + 1}. {v.Nome} (CRMV: {v.Crmv})");
    }

    while (true)
    {
        int escolha = LerInteiro("Escolha o número do veterinário: ");
        if (escolha >= 1 && escolha <= veterinarios.Count)
            return veterinarios[escolha - 1];

        Console.WriteLine($"[Falha] Escolha um número entre 1 e {veterinarios.Count}.");
    }
}

Consulta? EscolherConsulta(IReadOnlyList<Consulta> consultas)
{
    if (consultas.Count == 0)
    {
        Console.WriteLine("[Aviso] Nenhuma consulta encontrada.");
        return null;
    }

    Console.WriteLine("\nConsultas:");
    for (int i = 0; i < consultas.Count; i++)
    {
        Consulta c = consultas[i];
        Console.WriteLine($"{i + 1}. {c.Horario:HH:mm} - {c.Animal.Nome} ({c.Animal.Especie}) | Situação: {c.Situacao}");
    }

    while (true)
    {
        int escolha = LerInteiro("Escolha o número da consulta: ");
        if (escolha >= 1 && escolha <= consultas.Count)
            return consultas[escolha - 1];

        Console.WriteLine($"[Falha] Escolha um número entre 1 e {consultas.Count}.");
    }
}

void MostrarConsultas(IReadOnlyList<Consulta> consultas)
{
    if (consultas.Count == 0)
    {
        Console.WriteLine("Nenhuma consulta cadastrada para este dia.");
        return;
    }

    foreach (Consulta consulta in consultas)
    {
        Console.WriteLine($" - {consulta.Horario:HH:mm} | Animal: {consulta.Animal.Nome} | Situação: {consulta.Situacao}");
    }
}

void Pausar()
{
    Console.WriteLine("\nPressione qualquer tecla para retornar ao menu...");
    Console.ReadKey();
}
