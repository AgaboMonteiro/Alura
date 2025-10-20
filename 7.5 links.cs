using System.Text.RegularExpressions;
using System;

public class Program75
{
    public static void Main()
    {
        Console.WriteLine("Digite o texto:");
        string texto = Console.ReadLine();

        string regex = @"https?://\S+";
 
        string resultado = Regex.Replace(texto, regex, "[LINK]");
 
        Console.WriteLine(resultado);
    }

}

