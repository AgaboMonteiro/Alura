using System;
using System.Formats.Asn1;

class Program6
{
    static void Main(string[] args)
    {

        Console.WriteLine("Digite o salario atual: ");
        decimal salarioAtual = decimal.Parse(Console.ReadLine());


        Console.WriteLine("Digite o percentual de aumento: ");
        decimal percentualAumento = decimal.Parse(Console.ReadLine());

        decimal novoSalario = salarioAtual + (salarioAtual * percentualAumento) / 100;

        Console.WriteLine("O novo salario é de R$:" + novoSalario.ToString("F2"));

    }
}