using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_09._06.Models
{
    public class Funcionario
    {
         public int Id { get; set; }
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public decimal Salario { get; set; }
        public DateTime DataContratacao { get; set; }
        public string Status { get; set; }
    }
}