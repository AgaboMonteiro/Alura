using System.Text.RegularExpressions;
using System;

public class Program72
{
    public static void Main()
    {
        Console.Write("Digite o texto do recibo:");
        string recibo = Console.ReadLine();



        string valor = @"\d{2}\,\d{2}"; //Se você quer procurar um valor dentro de um texto maior, remova o ^ e o $, que significam “início” e “fim da string”.
        Match m = Regex.Match(recibo, valor);

        if (m.Success)
            Console.WriteLine($"Valor encontrado: R${m.Value}");
        else
            Console.WriteLine("Nenhum valor encontrado.");

    }
}