using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using API_09._06.Models;


namespace API_09._06.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>
        {
            new Aluno { Id = 1, Nome = "Pedro Souza", Idade = 20, Curso = "Engenharia", Matricula = "2021001" },
            new Aluno { Id = 2, Nome = "Ana Lima", Idade = 22, Curso = "Medicina", Matricula = "2021002" },
            new Aluno { Id = 3, Nome = "Lucas Mendes", Idade = 19, Curso = "Direito", Matricula = "2021003" }
        };
        private static int nextId = 4;

        // Listar todos os alunos (auxiliar)
        [HttpGet]
        public IActionResult ObterTodosAlunos()
        {
            return Ok(alunos);
        }

        // 4) Endpoint GET que busque um aluno pelo Id
        [HttpGet("{id}")]
        public IActionResult BuscarAlunoPorId(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound($"Aluno com ID {id} não encontrado");

            return Ok(aluno);
        }

        // 9) Endpoint POST para cadastrar um aluno
        [HttpPost]
        public IActionResult CadastrarAluno([FromBody] Aluno novoAluno)
        {
            if (novoAluno == null)
                return BadRequest("Dados do aluno inválidos");

            if (string.IsNullOrEmpty(novoAluno.Nome))
                return BadRequest("O nome do aluno é obrigatório");

            if (novoAluno.Idade <= 0)
                return BadRequest("A idade do aluno deve ser maior que zero");

            if (string.IsNullOrEmpty(novoAluno.Curso))
                return BadRequest("O curso do aluno é obrigatório");

            novoAluno.Id = nextId++;

            // Gerar matrícula automaticamente se não for fornecida
            if (string.IsNullOrEmpty(novoAluno.Matricula))
            {
                novoAluno.Matricula = $"MAT{novoAluno.Id:D4}";
            }

            alunos.Add(novoAluno);

            return CreatedAtAction(nameof(BuscarAlunoPorId), new { id = novoAluno.Id }, novoAluno);
        }

        // 16) Endpoint PUT para atualizar os dados de um aluno
        [HttpPut("{id}")]
        public IActionResult AtualizarAluno(int id, [FromBody] Aluno alunoAtualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound($"Aluno com ID {id} não encontrado");

            if (alunoAtualizado == null)
                return BadRequest("Dados do aluno inválidos");

            if (string.IsNullOrEmpty(alunoAtualizado.Nome))
                return BadRequest("O nome do aluno é obrigatório");

            if (alunoAtualizado.Idade <= 0)
                return BadRequest("A idade do aluno deve ser maior que zero");

            if (string.IsNullOrEmpty(alunoAtualizado.Curso))
                return BadRequest("O curso do aluno é obrigatório");

            // Atualiza os dados
            aluno.Nome = alunoAtualizado.Nome;
            aluno.Idade = alunoAtualizado.Idade;
            aluno.Curso = alunoAtualizado.Curso;

            // Atualiza matrícula apenas se for fornecida
            if (!string.IsNullOrEmpty(alunoAtualizado.Matricula))
            {
                aluno.Matricula = alunoAtualizado.Matricula;
            }

            return Ok(aluno);
        }

        // 21) Endpoint DELETE para remover aluno pelo Id
        [HttpDelete("{id}")]
        public IActionResult RemoverAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound($"Aluno com ID {id} não encontrado");

            alunos.Remove(aluno);
            return NoContent();
        }
    }
}
