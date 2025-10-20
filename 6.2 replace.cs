using System;

class Program62
{
    static void Main()
    {
        Console.Write("Digite uma frase: ");
        string frase = Console.ReadLine();

        Console.Write("Qual palavra você quer substituir?");
        string tirar = Console.ReadLine();

        Console.Write("Por qual palavra?");
        string colocar = Console.ReadLine();
        

        Console.WriteLine(frase.Replace(tirar,colocar));
        

    }
}

