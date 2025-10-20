using System;
using System.Formats.Asn1;

class Program1
{
    static void Main(string[] args)
    {

        Console.WriteLine("Digite o peso em torneladas: ");
        decimal torneladas = decimal.Parse(Console.ReadLine());


        int veiculos = (int)torneladas;

        Console.WriteLine("Veiculos necessários:" + veiculos);
        
    }
}