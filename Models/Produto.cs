using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_09._06.Models
{
    public class Produto
    {
          public int Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int QuantidadeEmEstoque { get; set; }
    }
}