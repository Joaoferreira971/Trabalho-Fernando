using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabalho_Fernando
{
    // Classe base
    public class Pessoa
    {
        public string Nome { get; set; }

        public Pessoa(string nome)
        {
            Nome = nome;
        }

        public void MostrarNome()
        {
            Console.WriteLine("Nome: " + Nome);
        }
    }
}
