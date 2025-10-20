using System;

class Program34
{
    static void Main()
    {

        Console.WriteLine("Digite o código do livro: ");
        int codigo = int.Parse(Console.ReadLine());

        int primeiroNumero = codigo / 100;

        string mensagem = primeiroNumero switch
        {
            1 => "Ficção Científica",
            2 => "Literatura Clássica",
            3 => "Fantasia",
            4 => "Romance",
            5 => "Suspense/Mistério",
            6 => "Não ficção",
            7 => "Biografias/Memórias",
            8 => "Distopia",
            9 => "Infantojuvenil",
            _ => "Operação inválida",
        };

        Console.WriteLine(mensagem);
    }
}