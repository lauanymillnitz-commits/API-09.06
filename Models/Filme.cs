using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_09._06.Models
{
    public class Filme
    {
     public int Id { get; set; }
        public string Titulo { get; set; }
        public string Diretor { get; set; }
        public int Ano { get; set; }
        public string Genero { get; set; }
    }
}