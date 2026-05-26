using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== CRIAÇÃO DE PERSONAGEM OLD DRAGON ===");

        Console.Write("Nome do personagem: ");
        string nome = Console.ReadLine();

        Console.WriteLine("\nEscolha a classe:");
        Console.WriteLine("1 - Guerreiro");
        Console.WriteLine("2 - Mago");
        Console.WriteLine("3 - Ladino");
        Console.WriteLine("4 - Clerigo");

        int escolhaClasse = int.Parse(Console.ReadLine());

        ClassePersonagem classe = null;

        switch (escolhaClasse)
        {
            case 1:
                classe = new Guerreiro();
                break;

            case 2:
                classe = new Mago();
                break;

            case 3:
                classe = new Ladino();
                break;

            case 4:
                classe = new Clerigo();
                break;

            default:
                Console.WriteLine("Classe inválida.");
                return;
        }

        Console.WriteLine("\nMétodo de atributos:");
        Console.WriteLine("1 - Aleatório");
        Console.WriteLine("2 - Valores fixos");
        Console.WriteLine("3 - Compra de pontos");

        int metodo = int.Parse(Console.ReadLine());

        int[] atributos = DistribuidorAtributos.GerarAtributos(metodo);

        Personagem p = new Personagem(
            nome,
            atributos[0],
            atributos[1],
            atributos[2],
            atributos[3],
            atributos[4],
            atributos[5],
            classe
        );

        p.MostrarFicha();

        Console.ReadKey();
    }
}