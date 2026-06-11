using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_09._06.Models
{
    public class Livro
    {
         public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Editora { get; set; }
        public int Ano { get; set; }
        public double Preco { get; set; }
    }
}