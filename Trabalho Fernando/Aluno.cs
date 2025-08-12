using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_Fernando
// Classe filha herdando de Pessoa
{ 
    public class Aluno : Pessoa
{
    public string RA { get; set; }

    public Aluno(string nome, string ra) : base(nome)
    {
        RA = ra;
    }

    public void MostrarRA()
    {
        Console.WriteLine($"O RA {RA} pertence ao aluno {Nome}");
    }
}
}
