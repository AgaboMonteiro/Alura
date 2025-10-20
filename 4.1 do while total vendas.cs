using System;
using System.Diagnostics.Contracts;

class Program41
{
    static void Main()
    {
        int total = 0;
        int valor;
        do
        {
            Console.WriteLine("Digite o valor da venda (ou 0 para encerrar");
            valor = int.Parse(Console.ReadLine());
            total += valor;

        } while (valor!=0);

        Console.WriteLine($"Total de vendas no dia: R${total}");

    }
}