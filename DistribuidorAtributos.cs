using System;

class DistribuidorAtributos
{
    public static int[] GerarAtributos(int metodo)
    {
        switch (metodo)
        {
            case 1:
                return MetodoAleatorio();

            case 2:
                return MetodoFixo();

            case 3:
                return MetodoCompra();

            default:
                return MetodoFixo();
        }
    }

    static int[] MetodoAleatorio()
    {
        Random r = new Random();

        int[] atributos = new int[6];

        for (int i = 0; i < 6; i++)
        {
            atributos[i] = r.Next(3, 19);
        }

        return atributos;
    }

    static int[] MetodoFixo()
    {
        return new int[] { 15, 14, 13, 12, 10, 8 };
    }

    static int[] MetodoCompra()
    {
        int[] atributos = new int[6];

        Console.WriteLine("\nDigite valores entre 3 e 18:");

        atributos[0] = LerAtributo("FOR");
        atributos[1] = LerAtributo("DES");
        atributos[2] = LerAtributo("CON");
        atributos[3] = LerAtributo("INT");
        atributos[4] = LerAtributo("SAB");
        atributos[5] = LerAtributo("CAR");

        return atributos;
    }

    static int LerAtributo(string nome)
    {
        int valor;

        do
        {
            Console.Write($"{nome}: ");
            valor = int.Parse(Console.ReadLine());

            if (valor < 3 || valor > 18)
            {
                Console.WriteLine("Valor inválido. Digite entre 3 e 18.");
            }

        } while (valor < 3 || valor > 18);

        return valor;
    }
}