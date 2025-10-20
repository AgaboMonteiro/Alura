using System;
using System.Formats.Asn1;

class Program3
{
    static void Main(string[] args)
    {

        Console.WriteLine("Digite largura");
        double largura = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite comprimento");
        double comprimento= double.Parse(Console.ReadLine());

        double area = largura * comprimento;

        Console.WriteLine("A area do terreno é " + area  + " metros quadrados");
        
    }
}