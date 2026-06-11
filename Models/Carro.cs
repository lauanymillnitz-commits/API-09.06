using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_09._06.Models
{
    public class Carro
    {
        
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public string Placa { get; set; }
        public string Cor { get; set; }
        public double Preco { get; set; }
    }
}