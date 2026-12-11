namespace VidaPet.Dominio;

public class Consulta
{
    public Animal Animal { get; }
    public Veterinario Veterinario { get; }
    public DateOnly Data { get; }
    public TimeOnly Horario { get; }
    public SituacaoConsulta Situacao { get; private set; }
    public string Observacoes { get; private set; }

    public Consulta(Animal animal, Veterinario veterinario, DateOnly data, TimeOnly horario)
    {
        Animal = animal;
        Veterinario = veterinario;
        Data = data;
        Horario = horario;
        Situacao = SituacaoConsulta.Agendada;
        Observacoes = string.Empty;
    }

    public void ValidarCancelamento()
    {
        if (Situacao != SituacaoConsulta.Agendada)
            throw new RegraNegocioException("Consulta não está agendada");
    }

    public void Cancelar()
    {
        ValidarCancelamento();
        Situacao = SituacaoConsulta.Cancelada;
    }

    public void ValidarRealizacao(Veterinario solicitante)
    {
        if (Situacao != SituacaoConsulta.Agendada)
            throw new RegraNegocioException("Consulta não está agendada");

        if (Veterinario != solicitante)
            throw new RegraNegocioException("Consulta pertence a outro veterinário");
    }

    public void MarcarComoRealizada(Veterinario solicitante, string observacoes)
    {
        ValidarRealizacao(solicitante);
        Situacao = SituacaoConsulta.Realizada;
        Observacoes = observacoes;
    }

    public bool EstaAgendadaNoHorario(Veterinario veterinario, DateOnly data, TimeOnly horario)
    {
        return Situacao == SituacaoConsulta.Agendada
            && Veterinario == veterinario
            && Data == data
            && Horario == horario;
    }
}
