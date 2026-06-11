using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API_09._06.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_09._06.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>
        {
            new Carro { Id = 1, Marca = "Toyota", Modelo = "Corolla", Ano = 2022, Placa = "ABC-1234", Cor = "Prata", Preco = 120000 },
            new Carro { Id = 2, Marca = "Honda", Modelo = "Civic", Ano = 2021, Placa = "DEF-5678", Cor = "Preto", Preco = 110000 },
            new Carro { Id = 3, Marca = "Volkswagen", Modelo = "Golf", Ano = 2023, Placa = "GHI-9012", Cor = "Branco", Preco = 130000 }
        };
        private static int nextId = 4;

        // CREATE - Cadastrar carro (POST)
        [HttpPost]
        public IActionResult CadastrarCarro([FromBody] Carro novoCarro)
        {
            if (novoCarro == null)
                return BadRequest("Dados do carro inválidos");

            if (string.IsNullOrEmpty(novoCarro.Marca))
                return BadRequest("A marca do carro é obrigatória");

            if (string.IsNullOrEmpty(novoCarro.Modelo))
                return BadRequest("O modelo do carro é obrigatório");

            if (novoCarro.Ano <= 1900 || novoCarro.Ano > DateTime.Now.Year + 1)
                return BadRequest("Ano do carro inválido");

            if (string.IsNullOrEmpty(novoCarro.Placa))
                return BadRequest("A placa do carro é obrigatória");

            // Verificar se placa já existe
            if (carros.Any(c => c.Placa.ToLower() == novoCarro.Placa.ToLower()))
                return BadRequest($"Já existe um carro com a placa {novoCarro.Placa}");

            if (novoCarro.Preco <= 0)
                return BadRequest("O preço do carro deve ser maior que zero");

            novoCarro.Id = nextId++;
            carros.Add(novoCarro);
            
            return CreatedAtAction(nameof(BuscarCarroPorId), new { id = novoCarro.Id }, novoCarro);
        }

        // READ - Listar todos os carros (GET)
        [HttpGet]
        public IActionResult ListarCarros()
        {
            return Ok(carros);
        }

        // READ - Buscar carro por ID (GET)
        [HttpGet("{id}")]
        public IActionResult BuscarCarroPorId(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);
            
            if (carro == null)
                return NotFound($"Carro com ID {id} não encontrado");
            
            return Ok(carro);
        }

        // UPDATE - Atualizar carro (PUT)
        [HttpPut("{id}")]
        public IActionResult AtualizarCarro(int id, [FromBody] Carro carroAtualizado)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);
            
            if (carro == null)
                return NotFound($"Carro com ID {id} não encontrado");

            if (carroAtualizado == null)
                return BadRequest("Dados do carro inválidos");

            if (string.IsNullOrEmpty(carroAtualizado.Marca))
                return BadRequest("A marca do carro é obrigatória");

            if (string.IsNullOrEmpty(carroAtualizado.Modelo))
                return BadRequest("O modelo do carro é obrigatório");

            if (carroAtualizado.Ano <= 1900 || carroAtualizado.Ano > DateTime.Now.Year + 1)
                return BadRequest("Ano do carro inválido");

            if (string.IsNullOrEmpty(carroAtualizado.Placa))
                return BadRequest("A placa do carro é obrigatória");

            // Verificar se placa já existe em outro carro
            var placaExistente = carros.Any(c => c.Placa.ToLower() == carroAtualizado.Placa.ToLower() && c.Id != id);
            if (placaExistente)
                return BadRequest($"Já existe um carro com a placa {carroAtualizado.Placa}");

            if (carroAtualizado.Preco <= 0)
                return BadRequest("O preço do carro deve ser maior que zero");

            carro.Marca = carroAtualizado.Marca;
            carro.Modelo = carroAtualizado.Modelo;
            carro.Ano = carroAtualizado.Ano;
            carro.Placa = carroAtualizado.Placa;
            carro.Cor = carroAtualizado.Cor;
            carro.Preco = carroAtualizado.Preco;
            
            return Ok(carro);
        }

        // DELETE - Remover carro (DELETE)
        [HttpDelete("{id}")]
        public IActionResult RemoverCarro(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);
            
            if (carro == null)
                return NotFound($"Carro com ID {id} não encontrado");

            carros.Remove(carro);
            return NoContent();
        }
    }
}