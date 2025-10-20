using System;

class Program43
{
    static void Main()
    {
        int numSecreto = 7;
        int numDigitado = 0;

        do
        {
            Console.WriteLine("Tente adivinhar o número entre 1 e 10:");
            numDigitado = int.Parse(Console.ReadLine());

            Console.WriteLine("Errado! Tente novamente");

        } while (numDigitado != numSecreto);

        Console.WriteLine($"Parabéns, você acertou!");

    }
}
/*int segredo = 7;
int tentativa;
 
while (true)
{
    Console.Write("Tente adivinhar o número entre 1 e 10: ");
    tentativa = int.Parse(Console.ReadLine());
 
    if (tentativa == segredo)
    {
        Console.WriteLine("Parabéns, você acertou!");
        break;
    }
    Console.WriteLine("Errado! Tente novamente.");
}*/