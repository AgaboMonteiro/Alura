using System;

class Program32
{
    static void Main()
    {

        Console.WriteLine("Qual o momento do dia (1 - manhã, 2 - tarde ou 3 - noite) : ");
        int opcao = int.Parse(Console.ReadLine());

        Console.WriteLine("Qual o seu nome? ");
        String nome = Console.ReadLine();

        switch (opcao)
        {
            case 1:
                Console.WriteLine($"Bom dia, {nome}");
                break;
             case 2:
                Console.WriteLine($"Boa tarde, {nome}");
                break;
             case 3:
                Console.WriteLine($"Boa noite, {nome}");
                break;
            default:
                Console.WriteLine("Operação inválida");
                break;
        }
    }
}