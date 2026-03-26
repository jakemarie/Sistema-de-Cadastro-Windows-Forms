using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCadastro
{
    public class Pessoa
    {
        public string nome { get; set; }
        public string datadeNascimento { get; set; }
        public string estadoSivil { get; set; }
        public string telefone { get; set; }
        public bool casaPropria {  get; set; }
        public bool veiculo { get; set; }
        public char sexo { get; set; }

    }
}
