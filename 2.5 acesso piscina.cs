using System;
using System.Formats.Asn1;

class Program25
{
    static void Main()
    {

        Console.WriteLine("Digite a idade: ");
        int idade = int.Parse(Console.ReadLine());

        if (idade >= 0 && idade <= 12)
        {
            Console.WriteLine("Infantil");
        }
        else if (idade >= 13 && idade <= 17)
        {
            Console.WriteLine("Adolescente");
        }
        else if (idade >= 18 && idade <= 59)
        {
            Console.WriteLine("Adulto");
        }
        else
        {
            Console.WriteLine("Idoso");
        }
    }
}