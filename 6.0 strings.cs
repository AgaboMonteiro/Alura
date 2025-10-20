using System;

class Program60
{
    static void Main()
    {
        string palavraChave = "C#";

        Console.WriteLine("Digite um texto");
        string texto = Console.ReadLine();

        bool valido = texto.Contains(palavraChave);// verifica se a string contém um texto específico;

        if (valido)
        {
            Console.WriteLine("A palavra-chave (C#) foi encontrada na pesquisa.");
        }
        else
        {
            Console.WriteLine("A palavra-chave (C#) NÃO foi encontrada na pesquisa.");
        }

        Console.WriteLine($"Tamanho da String: {texto.Length}"); //tamanho string
        Console.WriteLine($"Texto convertido para minucula: {texto.ToLower()}");//converte minusculas
        Console.WriteLine($"Texto convertido para maiscula: {texto.ToUpper()}");//converte maiusculas

        Console.WriteLine($"Texto começa com Começo? {texto.StartsWith("Começo")}"); // false or true
        Console.WriteLine($"Texto termina com End? {texto.EndsWith("End")}");

        int pos = texto.IndexOf('a'); // -1 (não existe)
        Console.WriteLine($"Posição da primeira letra a: {pos}");

        Console.WriteLine($"extrai uma parte de uma string: '{texto.Substring(3)}' ou '{texto.Substring(0, 3)}'");


        Console.WriteLine($"Remove os espaços em branco do começo e fim: {texto.Trim()}");       // removem espaços em branco;
        Console.WriteLine($"Remove os espaços em branco do começo: {texto.TrimStart()}");
        Console.WriteLine($"Remove os espaços em branco do fim {texto.TrimEnd()}");

        Console.WriteLine($"Substitui os 'a' por '@' {texto.Replace("a", "@")}");

        string nomes = "Ana,Bruno,Carlos"; //separa uma string de acordo com um padrão separador;
        string[] lista = nomes.Split(',');
        foreach (string nome in lista)
        Console.WriteLine(nome);

        string[] frutas = { "Maçã", "Banana", "Pera" }; //junta uma string seguindo um padrão.
        string resultado = string.Join(", ", frutas);
        Console.WriteLine(resultado); // "Maçã, Banana, Pera"
        int[] numeros = { 10, 20, 30 };
        Console.WriteLine(string.Join(" - ", numeros));

    }
}

