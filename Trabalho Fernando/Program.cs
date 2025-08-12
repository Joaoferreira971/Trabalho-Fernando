using System;
using Trabalho_Fernando;


    class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine();

        Console.Write("Digite o RA do aluno: ");
        string ra = Console.ReadLine();

        // Criando objeto
        Aluno aluno = new Aluno(nome, ra);

        Console.WriteLine("\n--- Informações do Aluno ---");
        aluno.MostrarNome();
        aluno.MostrarRA();

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}


