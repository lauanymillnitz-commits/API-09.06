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
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>
        {
            new Livro { Id = 1, Titulo = "Dom Casmurro", Autor = "Machado de Assis", Editora = "Editora A", Ano = 1899, Preco = 49.90 },
            new Livro { Id = 2, Titulo = "Senhor dos Anéis", Autor = "J.R.R. Tolkien", Editora = "Editora B", Ano = 1954, Preco = 99.90 },
            new Livro { Id = 3, Titulo = "Harry Potter", Autor = "J.K. Rowling", Editora = "Editora C", Ano = 1997, Preco = 59.90 }
        };
        private static int nextId = 4;

        // CREATE - Cadastrar livro (POST)
        [HttpPost]
        public IActionResult CadastrarLivro([FromBody] Livro novoLivro)
        {
            if (novoLivro == null)
                return BadRequest("Dados do livro inválidos");

            if (string.IsNullOrEmpty(novoLivro.Titulo))
                return BadRequest("O título do livro é obrigatório");

            if (string.IsNullOrEmpty(novoLivro.Autor))
                return BadRequest("O autor do livro é obrigatório");

            if (novoLivro.Ano <= 0)
                return BadRequest("Ano de publicação inválido");

            if (novoLivro.Preco <= 0)
                return BadRequest("O preço deve ser maior que zero");

            novoLivro.Id = nextId++;
            livros.Add(novoLivro);
            
            return CreatedAtAction(nameof(BuscarLivroPorId), new { id = novoLivro.Id }, novoLivro);
        }

        // READ - Listar todos os livros (GET)
        [HttpGet]
        public IActionResult ListarLivros()
        {
            return Ok(livros);
        }

        // READ - Buscar livro por ID (GET)
        [HttpGet("{id}")]
        public IActionResult BuscarLivroPorId(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            
            if (livro == null)
                return NotFound($"Livro com ID {id} não encontrado");
            
            return Ok(livro);
        }

        // UPDATE - Atualizar livro (PUT)
        [HttpPut("{id}")]
        public IActionResult AtualizarLivro(int id, [FromBody] Livro livroAtualizado)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            
            if (livro == null)
                return NotFound($"Livro com ID {id} não encontrado");

            if (livroAtualizado == null)
                return BadRequest("Dados do livro inválidos");

            if (string.IsNullOrEmpty(livroAtualizado.Titulo))
                return BadRequest("O título do livro é obrigatório");

            if (string.IsNullOrEmpty(livroAtualizado.Autor))
                return BadRequest("O autor do livro é obrigatório");

            if (livroAtualizado.Ano <= 0)
                return BadRequest("Ano de publicação inválido");

            if (livroAtualizado.Preco <= 0)
                return BadRequest("O preço deve ser maior que zero");

            livro.Titulo = livroAtualizado.Titulo;
            livro.Autor = livroAtualizado.Autor;
            livro.Editora = livroAtualizado.Editora;
            livro.Ano = livroAtualizado.Ano;
            livro.Preco = livroAtualizado.Preco;
            
            return Ok(livro);
        }

        // DELETE - Remover livro (DELETE)
        [HttpDelete("{id}")]
        public IActionResult RemoverLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            
            if (livro == null)
                return NotFound($"Livro com ID {id} não encontrado");

            livros.Remove(livro);
            return NoContent();
        }
    }
}