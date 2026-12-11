namespace VidaPet.Dominio;

public class Veterinario
{
    public string Nome { get; private set; }
    public string Crmv { get; private set; }

    public Veterinario(string nome, string crmv)
    {
        Nome = nome;
        Crmv = crmv;
    }
}
