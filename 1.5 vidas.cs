using System;
using System.Formats.Asn1;

class Program5
{
    static void Main(string[] args)
    {

        Console.WriteLine("Digite o numero inicial de vidas: ");
        int vidas = int.Parse(Console.ReadLine());


        vidas --;
        vidas ++;
        vidas ++;
        int valorFinalVidas = vidas;

        Console.WriteLine("Vidas finais:" + valorFinalVidas);
        
    }
}