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
    public class JogoController : ControllerBase
    {
        private static List<Jogo> jogos = new List<Jogo>
        {
            new Jogo { Id = 1, Nome = "The Legend of Zelda", Genero = "Aventura", Plataforma = "Nintendo Switch", Desenvolvedora = "Nintendo", Ano = 2017, Preco = 299.90 },
            new Jogo { Id = 2, Nome = "God of War", Genero = "Ação", Plataforma = "PlayStation", Desenvolvedora = "Santa Monica Studio", Ano = 2018, Preco = 199.90 },
            new Jogo { Id = 3, Nome = "FIFA 24", Genero = "Esporte", Plataforma = "Multiplataforma", Desenvolvedora = "EA Sports", Ano = 2023, Preco = 249.90 }
        };
        private static int nextId = 4;

        // CREATE - Cadastrar jogo (POST)
        [HttpPost]
        public IActionResult CadastrarJogo([FromBody] Jogo novoJogo)
        {
            if (novoJogo == null)
                return BadRequest("Dados do jogo inválidos");

            if (string.IsNullOrEmpty(novoJogo.Nome))
                return BadRequest("O nome do jogo é obrigatório");

            if (string.IsNullOrEmpty(novoJogo.Genero))
                return BadRequest("O gênero do jogo é obrigatório");

            if (string.IsNullOrEmpty(novoJogo.Plataforma))
                return BadRequest("A plataforma do jogo é obrigatória");

            if (novoJogo.Ano <= 1950 || novoJogo.Ano > DateTime.Now.Year + 1)
                return BadRequest("Ano do jogo inválido");

            if (novoJogo.Preco <= 0)
                return BadRequest("O preço do jogo deve ser maior que zero");

            // Verificar se já existe um jogo com o mesmo nome
            if (jogos.Any(j => j.Nome.ToLower() == novoJogo.Nome.ToLower()))
                return BadRequest($"Já existe um jogo cadastrado com o nome: {novoJogo.Nome}");

            novoJogo.Id = nextId++;
            jogos.Add(novoJogo);
            
            return CreatedAtAction(nameof(BuscarJogoPorId), new { id = novoJogo.Id }, novoJogo);
        }

        // READ - Listar todos os jogos (GET)
        [HttpGet]
        public IActionResult ListarJogos()
        {
            return Ok(jogos);
        }

        // READ - Buscar jogo por ID (GET)
        [HttpGet("{id}")]
        public IActionResult BuscarJogoPorId(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            
            if (jogo == null)
                return NotFound($"Jogo com ID {id} não encontrado");
            
            return Ok(jogo);
        }

        // UPDATE - Atualizar jogo (PUT)
        [HttpPut("{id}")]
        public IActionResult AtualizarJogo(int id, [FromBody] Jogo jogoAtualizado)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            
            if (jogo == null)
                return NotFound($"Jogo com ID {id} não encontrado");

            if (jogoAtualizado == null)
                return BadRequest("Dados do jogo inválidos");

            if (string.IsNullOrEmpty(jogoAtualizado.Nome))
                return BadRequest("O nome do jogo é obrigatório");

            if (string.IsNullOrEmpty(jogoAtualizado.Genero))
                return BadRequest("O gênero do jogo é obrigatório");

            if (string.IsNullOrEmpty(jogoAtualizado.Plataforma))
                return BadRequest("A plataforma do jogo é obrigatória");

            if (jogoAtualizado.Ano <= 1950 || jogoAtualizado.Ano > DateTime.Now.Year + 1)
                return BadRequest("Ano do jogo inválido");

            if (jogoAtualizado.Preco <= 0)
                return BadRequest("O preço do jogo deve ser maior que zero");

            // Verificar se o nome já existe em outro jogo
            var nomeExistente = jogos.Any(j => j.Nome.ToLower() == jogoAtualizado.Nome.ToLower() && j.Id != id);
            if (nomeExistente)
                return BadRequest($"Já existe outro jogo cadastrado com o nome: {jogoAtualizado.Nome}");

            jogo.Nome = jogoAtualizado.Nome;
            jogo.Genero = jogoAtualizado.Genero;
            jogo.Plataforma = jogoAtualizado.Plataforma;
            jogo.Desenvolvedora = jogoAtualizado.Desenvolvedora;
            jogo.Ano = jogoAtualizado.Ano;
            jogo.Preco = jogoAtualizado.Preco;
            
            return Ok(jogo);
        }

        // DELETE - Remover jogo (DELETE)
        [HttpDelete("{id}")]
        public IActionResult RemoverJogo(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            
            if (jogo == null)
                return NotFound($"Jogo com ID {id} não encontrado");

            jogos.Remove(jogo);
            return NoContent();
        }
    }
}