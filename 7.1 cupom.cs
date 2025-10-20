using System.Text.RegularExpressions;
using System;

public class Program71
{
    public static void Main()
    {
        Console.Write("Digite o código do cupom:");
        string codigo = Console.ReadLine();

        string codigoValido = "^[0-9]+$";
        string msg;

        if (Regex.IsMatch(codigo, codigoValido))
            msg = "O código é válido";
        else
            msg = "O código não é válido.";

        Console.WriteLine($"{msg}");
 
    }
}