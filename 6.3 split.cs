using System;

class Program63
{
    static void Main()
    {
        
        string log = "2025-03-25,Erro,Arquivo não encontrado";

        string[] lista = log.Split(',');
        Console.WriteLine($"Data: {lista[0]}");
        Console.WriteLine($"Tipo de erro: {lista[1]}");
        Console.WriteLine($"Mensagem: {lista[2]}");

    }
}

