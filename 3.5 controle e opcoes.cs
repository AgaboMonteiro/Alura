using System;

class Program35
{
    static void Main()
    {
        string ADMIN_USER = "Admin";

        Console.WriteLine("Sistema de Autenticação");
        Console.WriteLine("-----------------------");
        Console.WriteLine("Digite seu nome de usuário: ");
        string nome = Console.ReadLine();

        if (nome == ADMIN_USER)
        {
            Console.WriteLine($"Bem-vindo, {nome}!");
        }
        else
        {
            Console.WriteLine("Usuário não cadastrado.");
            Console.WriteLine("Opções disponíveis:");
            Console.WriteLine("[1] Cadastrar novo usuário");
            Console.WriteLine("[2] Acessar como convidado");
            Console.WriteLine("[3] Sair");
            int opcao = int.Parse(Console.ReadLine());

            string mensagem = opcao switch
            {
                1 => $"Novo usuário {nome} cadastrado com sucesso!",
                2 => "Acesso concedido como convidado.",
                3 => "Saindo do sistema...",
                _ => "Operação inválida. O sistema será encerrado.",
            };
            Console.WriteLine(mensagem);
        }


    }
}