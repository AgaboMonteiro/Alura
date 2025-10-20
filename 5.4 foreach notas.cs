using System;

class Program54
{
    static void Main()
    {
        List<double> notas = new List<double>
        {
            8.5,
            6.2,
            9.1,
            5.8,
            7.4
        };

        double mediaCorte = 7.0;

        foreach (var nota in notas)
        {
            if (nota < mediaCorte)
            {
                Console.WriteLine($"O aluno com a nota {nota} está abaixo da média!");
            }

            else
            {
                Console.WriteLine($"O aluno com a nota {nota} está indo muito bem!");
            }
        }
    }
}

/*
Usar um foreach elimina a necessidade de gerenciar índices manualmente, 
como acontece em um for. Isso reduz o risco de cometer erros, como acessar 
um índice fora do alcance ou esquecer de atualizar o índice corretamente. 
Além disso, o foreach é ideal quando você não precisa modificar a coleção 
durante a iteração (como seria o caso aqui, onde estamos apenas verificando 
os valores) e quando a ordem dos elementos não importa (no caso, estamos 
apenas verificando as notas de todos os alunos).*/