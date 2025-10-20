using System;
using System.Formats.Asn1;

class Program7
{
    static void Main(string[] args)
    {

        Console.WriteLine("Vallor do raio no circulo: ");
        double raio = double.Parse(Console.ReadLine());

        double pi = 3.14159;

        double area = pi * raio * raio;
        double perimetro = 2 * pi * raio;


        Console.WriteLine("Raio: " + raio.ToString("F2"));
        Console.WriteLine("Area do Circulo: " + area.ToString("F2"));
        Console.WriteLine("Perimetro do Círculo: " + perimetro.ToString("F2"));
        
    }
}