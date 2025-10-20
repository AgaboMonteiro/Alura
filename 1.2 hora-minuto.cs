using System;

class Program2
{
    static void Main(string[] args)
    {

        Console.WriteLine("Digite a quantidade de minutos");
        int minutos = int.Parse(Console.ReadLine());

        int horas = minutos / 60;
        int minutosresto = minutos % 60;

        Console.WriteLine($"Tempo de {horas} horas e {minutosresto} minutos");
        
    }
}