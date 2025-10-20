using System;

class Program46
{
    static void Main()
    {

        int opcao;

        do
        {
        Console.WriteLine();
        Console.WriteLine("1 - Celsius para Fahrenheit");
        Console.WriteLine("2 - Fahrenheit para Celsius");
        Console.WriteLine("3 - Sair");
        Console.Write("Escolha uma opção: ");
        opcao = int.Parse(Console.ReadLine());
        
 
        switch (opcao)
        {
            case 1:
                Console.Write("Digite a temperatura em Celsius: ");
                double temperaturaC = double.Parse(Console.ReadLine());
                double conversaoC = (temperaturaC * 9 / 5) + 32;
                Console.Write($"{temperaturaC}C equivalem a {conversaoC}F ");
                break;
            case 2:
                Console.Write("Digite a temperatura em Fahrenheit: ");
                double temperaturaF = double.Parse(Console.ReadLine());
                double conversaoF = (temperaturaF-32)*5/9;
                Console.Write($"{temperaturaF}F equivalem a {conversaoF}C ");
                break;
            case 3:
                Console.WriteLine("Encerrando sistema.");
                break;
            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
        } while (opcao != 3);
            
    }
}
