using System;

class Program33
{
    static void Main()
    {

        Console.WriteLine("Digite o código de recompensa (DOBRAR, CURAR, OURO, ESPECIAL): ");
        String codigo = Console.ReadLine();

        string mensagem = codigo switch
        {
            "DOBRAR" => "Ganhar 2x EXP por 1 hora Desbloqueado",
            "CURAR:" => "Poção de cura Desbloqueado",
            "OURO" => "1000 moedas de ouro Desbloqueado",
            "ESPECIAL" => "Item lendário desbloqueado!",
            _ => "Operação inválida",
        };

        Console.WriteLine(mensagem);
    }
}