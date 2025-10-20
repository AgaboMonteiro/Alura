using System;

class Program65
{
    static void Main()
    {

        Console.WriteLine("Digite o nome do cliente:");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite o endereço:");
        string endereco = Console.ReadLine();

        Console.WriteLine("Digite o valor do frete:");
        double valor = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a data de entrega:");
        string data = Console.ReadLine();


        Console.WriteLine("========== RELATÓRIO DE ENTREGA ==========");
        Console.WriteLine();

        Console.WriteLine($"Cliente:        \"{nome}\"");
        Console.WriteLine($"Endereço:       \"{endereco}\"");
        Console.WriteLine($"Valor do frete: R$ {valor.ToString("0.00")}");
        Console.WriteLine($"Data:           {data}");

        Console.WriteLine();
        Console.WriteLine("==========================================");

        

    }
}

