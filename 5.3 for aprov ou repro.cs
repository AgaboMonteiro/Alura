using System;

class Program53
{
    static void Main()
    {
        List<int> notas = new List<int> { 4, 7, 5, 9, 6 };
        
        for (int i = 0; i < notas.Count; i++)
        {
            if (notas[i] < 6)
            {
                Console.WriteLine($"Nota {notas[i]} - Reprovado");
            }
            else
            {
                Console.WriteLine($"Nota {notas[i]} - Aprovado");
            }
            
        }
    }
}