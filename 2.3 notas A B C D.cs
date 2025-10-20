using System;
using System.Formats.Asn1;

class Program23
{
    static void Main()
    {

        Console.WriteLine("Digite a nota do aluno:  ");
        double nota = double.Parse(Console.ReadLine());

        if (nota >= 9)
        {
            Console.WriteLine("O aluno recebeu nota A");
        }
        else if (nota >= 7 && nota < 9)
        {
            Console.WriteLine("O aluno recebeu nota B");
        }
        else if (nota >= 5 && nota < 7)
        {
            Console.WriteLine("O aluno recebeu nota C");
        }
        else if (nota < 5 && nota >= 0)
        {
            Console.WriteLine("O aluno recebeu nota D");
        }
        else
        {
            Console.WriteLine("Nota invalida");
        }

        
    }
}