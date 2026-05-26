using System;

class Personagem
{
    public string Nome;

    public int Forca;
    public int Destreza;
    public int Constituicao;
    public int Inteligencia;
    public int Sabedoria;
    public int Carisma;

    public int Vida;

    public ClassePersonagem Classe;

    public Personagem(
        string nome,
        int forca,
        int destreza,
        int constituicao,
        int inteligencia,
        int sabedoria,
        int carisma,
        ClassePersonagem classe)
    {
        Nome = nome;

        Forca = forca;
        Destreza = destreza;
        Constituicao = constituicao;
        Inteligencia = inteligencia;
        Sabedoria = sabedoria;
        Carisma = carisma;

        Classe = classe;

        Vida = CalcularVida();
    }

    public int Modificador(int atributo)
    {
        return (atributo - 10) / 2;
    }

    public int CalcularVida()
    {
        return Classe.VidaBase + Modificador(Constituicao);
    }

    public void MostrarFicha()
    {
        Console.WriteLine("\n=== FICHA ===");

        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Classe: {Classe.Nome}");

        Console.WriteLine($"\nFOR: {Forca} | Modificador: {Modificador(Forca)}");
        Console.WriteLine($"DES: {Destreza} | Modificador: {Modificador(Destreza)}");
        Console.WriteLine($"CON: {Constituicao} | Modificador: {Modificador(Constituicao)}");
        Console.WriteLine($"INT: {Inteligencia} | Modificador: {Modificador(Inteligencia)}");
        Console.WriteLine($"SAB: {Sabedoria} | Modificador: {Modificador(Sabedoria)}");
        Console.WriteLine($"CAR: {Carisma} | Modificador: {Modificador(Carisma)}");

        Console.WriteLine($"\nPontos de Vida: {Vida}");

        Console.WriteLine("\nDescrição da Classe:");
        Console.WriteLine(Classe.Descricao);
    }
}