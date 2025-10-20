using System;
using System.Formats.Asn1;

class Program22
{
    static void Main(string[] args)
    {

        Console.WriteLine("Digite o código do produto (1 ou 2):  ");
        int codigo = int.Parse(Console.ReadLine());

        if (codigo == 1)
        {
            Console.WriteLine("Perecível");
        }
        else if (codigo == 2)
        {
            Console.WriteLine("Não perecível");
        }
        else
        {
            Console.WriteLine("Código invalido");
        }

        
    }
}