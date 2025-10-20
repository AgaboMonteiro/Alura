using System;
using System.Formats.Asn1;

class Program21
{
    static void Main(string[] args)
    {

        Console.WriteLine("Valor do saldo: ");
        double saldo = double.Parse(Console.ReadLine());

        if (saldo > 0)
        {
            Console.WriteLine("O saldo está positivo");
        }
        else if (saldo < 0)
        {
            Console.WriteLine("O saldo está negativo");
        }
        else {
            Console.WriteLine("O saldo é 0");
         }

        
    }
}