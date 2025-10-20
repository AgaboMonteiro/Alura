using System;
using System.Formats.Asn1;

class Program4
{
    static void Main(string[] args)
    {

        Console.WriteLine("Digite a Nota 1");
        float nota1 = float.Parse(Console.ReadLine());
        Console.WriteLine("Digite a Nota 2");
        float nota2 = float.Parse(Console.ReadLine());
        Console.WriteLine("Digite a Nota 3");
        float nota3 = float.Parse(Console.ReadLine());

        float media = (nota1 + nota2 + nota3) / 3;

        Console.WriteLine("A media das notas é:" + media);
        
    }
}