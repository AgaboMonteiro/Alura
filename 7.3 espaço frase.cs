using System.Text.RegularExpressions;
using System;

public class Program73
{
    public static void Main()
    {
        string regex = @"\s+"; //remove qualquer tipo de espaço em branco (inclui espaço, tab, quebra de linha, etc.) e substitui quando há um ou mais seguidos.

        Console.WriteLine("Digite sua frase::");
        string frase = Console.ReadLine();

        string textoLimpo = Regex.Replace(frase, regex, " ").Trim();

        Console.WriteLine($"Texto limpo: {textoLimpo}");

    }
}