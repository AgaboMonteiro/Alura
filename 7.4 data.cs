using System.Text.RegularExpressions;
using System;

public class Program74
{
    public static void Main()
    {
        Console.WriteLine("Digite a data (dd/mm/aaaa):");
        string data = Console.ReadLine();

        string verificarData = @"^\d{2}\/\d{2}\/\d{4}$";
        bool formatoCorreto = Regex.IsMatch(data, verificarData);

        string[] dma = data.Split('/');
        int dia = int.Parse(dma[0]);//conversão para int
        int mes = int.Parse(dma[1]);


        if (dia < 1 || dia > 31 || mes < 1 || mes > 12)
        {
             Console.WriteLine($"Data Inválida");
        }

        else {
            if (formatoCorreto)
                Console.WriteLine($"A data está no formato correto.");
            else
                Console.WriteLine($"Formato inválido! Use dd/mm/aaaa.");
        }
    }
}


