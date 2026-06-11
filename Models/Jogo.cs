using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_09._06.Models
{
    public class Jogo
    {
         public int Id { get; set; }
        public string Nome { get; set; }
        public string Genero { get; set; }
        public string Plataforma { get; set; }
        public string Desenvolvedora { get; set; }
        public int Ano { get; set; }
        public double Preco { get; set; }
    }
}