namespace VidaPet.Dominio;

public class ClinicaAgenda
{
    private List<Animal> animais = new List<Animal>();
    private List<Veterinario> veterinarios = new List<Veterinario>();
    private List<Consulta> consultas = new List<Consulta>();

    public ClinicaAgenda() { }

    public Animal CadastrarAnimal(string nome, EspecieAnimal especie, int idade, string nomeTutor, string telefoneTutor)
    {
        Animal animal = new Animal(nome, especie, idade, nomeTutor, telefoneTutor);
        animais.Add(animal);
        return animal;
    }

    public Veterinario CadastrarVeterinario(string nome, string crmv)
    {
        Veterinario veterinario = new Veterinario(nome, crmv);
        veterinarios.Add(veterinario);
        return veterinario;
    }

    public IReadOnlyList<Animal> ListarAnimais()
    {
        return animais.AsReadOnly();
    }

    public IReadOnlyList<Veterinario> ListarVeterinarios()
    {
        return veterinarios.AsReadOnly();
    }

    public IReadOnlyList<Consulta> ObterAgendaDia(Veterinario veterinario, DateOnly data)
    {
        List<Consulta> consultasDoDia = new List<Consulta>();

        foreach (Consulta consulta in consultas)
        {
            if (consulta.Veterinario == veterinario && consulta.Data == data)
            {
                consultasDoDia.Add(consulta);
            }
        }

        return consultasDoDia.AsReadOnly();
    }

    public void VerificarDisponibilidade(Veterinario veterinario, DateOnly data, TimeOnly horario)
    {
        ValidarJanelaAtendimento(data, horario);
        ValidarDataFutura(data, horario);
        ValidarConflitoVeterinario(veterinario, data, horario);
    }

    public Consulta AgendarConsulta(Animal animal, Veterinario veterinario, DateOnly data, TimeOnly horario)
    {
        VerificarDisponibilidade(veterinario, data, horario);
        Consulta consulta = new Consulta(animal, veterinario, data, horario);
        consultas.Add(consulta);
        return consulta;
    }

    private void ValidarJanelaAtendimento(DateOnly data, TimeOnly horario)
    {
        if (data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
            throw new RegraNegocioException("Fora da janela de atendimento");

        TimeOnly inicioJanela = new TimeOnly(8, 0);
        TimeOnly ultimoInicio = new TimeOnly(17, 30);

        if (horario < inicioJanela || horario > ultimoInicio)
            throw new RegraNegocioException("Fora da janela de atendimento");

        if (horario.Minute != 0 && horario.Minute != 30)
            throw new RegraNegocioException("Fora da janela de atendimento");
    }

    private void ValidarDataFutura(DateOnly data, TimeOnly horario)
    {
        DateTime dataHoraAgendamento = data.ToDateTime(horario);
        if (dataHoraAgendamento <= DateTime.Now)
            throw new RegraNegocioException("Data ou horário já passados");
    }

    private void ValidarConflitoVeterinario(Veterinario veterinario, DateOnly data, TimeOnly horario)
    {
        foreach (Consulta consulta in consultas)
        {
            if (consulta.EstaAgendadaNoHorario(veterinario, data, horario))
                throw new RegraNegocioException("Veterinário já possui consulta agendada neste horário");
        }
    }
}
