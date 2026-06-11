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
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>
        {
            new Filme { Id = 1, Titulo = "Matrix", Diretor = "Lana Wachowski", Ano = 1999, Genero = "Ficção" },
            new Filme { Id = 2, Titulo = "Interestelar", Diretor = "Christopher Nolan", Ano = 2014, Genero = "Ficção" },
            new Filme { Id = 3, Titulo = "O Poderoso Chefão", Diretor = "Francis Ford Coppola", Ano = 1972, Genero = "Drama" }
        };
        private static int nextId = 4;

        // 24) GET - Listar todos os filmes
        [HttpGet]
        public IActionResult ListarFilmes()
        {
            return Ok(filmes);
        }

        // 25) POST - Cadastrar novo filme
        [HttpPost]
        public IActionResult CadastrarFilme([FromBody] Filme novoFilme)
        {
            if (novoFilme == null)
                return BadRequest("Dados do filme inválidos");

            if (string.IsNullOrEmpty(novoFilme.Titulo))
                return BadRequest("O título é obrigatório");

            novoFilme.Id = nextId++;
            filmes.Add(novoFilme);
            
            return CreatedAtAction(nameof(BuscarFilmePorId), new { id = novoFilme.Id }, novoFilme);
        }

        // Método auxiliar para buscar filme por Id (usado no CreatedAtAction)
        [HttpGet("{id}")]
        public IActionResult BuscarFilmePorId(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            
            if (filme == null)
                return NotFound($"Filme com ID {id} não encontrado");
            
            return Ok(filme);
        }

        // 26) PUT - Editar filme
        [HttpPut("{id}")]
        public IActionResult EditarFilme(int id, [FromBody] Filme filmeAtualizado)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            
            if (filme == null)
                return NotFound($"Filme com ID {id} não encontrado");

            if (filmeAtualizado == null)
                return BadRequest("Dados do filme inválidos");

            if (string.IsNullOrEmpty(filmeAtualizado.Titulo))
                return BadRequest("O título é obrigatório");

            filme.Titulo = filmeAtualizado.Titulo;
            filme.Diretor = filmeAtualizado.Diretor;
            filme.Ano = filmeAtualizado.Ano;
            filme.Genero = filmeAtualizado.Genero;
            
            return Ok(filme);
        }

        // 27) DELETE - Excluir filme
        [HttpDelete("{id}")]
        public IActionResult ExcluirFilme(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            
            if (filme == null)
                return NotFound($"Filme com ID {id} não encontrado");

            filmes.Remove(filme);
            return NoContent();
        }
    }

}