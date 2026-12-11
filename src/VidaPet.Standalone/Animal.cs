namespace VidaPet.Dominio;

public class Animal
{
    public string Nome { get; private set; }
    public EspecieAnimal Especie { get; }
    public int Idade { get; private set; }
    public string NomeTutor { get; private set; }
    public string TelefoneTutor { get; private set; }

    public Animal(string nome, EspecieAnimal especie, int idade, string nomeTutor, string telefoneTutor)
    {
        Nome = nome;
        Especie = especie;
        Idade = idade;
        NomeTutor = nomeTutor;
        TelefoneTutor = telefoneTutor;
    }
}
