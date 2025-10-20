using System;
using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;

class Program42
{
    static void Main()
    {
        int total = 0;
            Console.WriteLine("Deseja adicionar um produto ao estoque?");
            Console.WriteLine("1 - Sim | 0 - Não");
            int resposta = int.Parse(Console.ReadLine());

        while(resposta == 1)
        {
            
            
                Console.WriteLine("Quantidade:");
                int quantidade = int.Parse(Console.ReadLine());

                total += quantidade;

                Console.WriteLine($"Estoque atual: {total}");
                Console.WriteLine();
                Console.WriteLine("Deseja continuar?");
                Console.WriteLine("1 - Sim | 0 - Não");
                resposta = int.Parse(Console.ReadLine()); 

        }

            Console.WriteLine($"Obrigado por usar nosso sistema de estoque!");

    }
}