using System;

class Program31
{
    static void Main()
    {

        Console.WriteLine("Digite dois numeros: ");
        double num1 = double.Parse(Console.ReadLine());
        double num2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Qual a operação matemática deseja realizar (+, -, *, /).");
        char opcao = char.Parse(Console.ReadLine());

        switch (opcao)
        {
            case '+':
                Console.WriteLine(num1+num2);
                break;
             case '-':
                Console.WriteLine(num1-num2);
                break;
             case '*':
                Console.WriteLine(num1*num2);
                break;
             case '/':
                Console.WriteLine(num1/num2);
                break;
            default:
                Console.WriteLine("Operação inválida");
                break;
        }
    }
}