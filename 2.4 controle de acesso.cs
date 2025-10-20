using System;
using System.Formats.Asn1;

class Program24

{
    static void Main()
    {

        Console.WriteLine("Digite a senha: ");
        int senha = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite nivel de acesso ");
        int nivelAcesso= int.Parse(Console.ReadLine());

        if (senha == 42 && nivelAcesso >= 5)
        {
            Console.WriteLine("Acesso Liberado");
        }
        else
        {
            Console.WriteLine("Acesso negado");
        }
    }
}