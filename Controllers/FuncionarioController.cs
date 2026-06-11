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
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new List<Funcionario>();
        private static int _proximoId = 1;

        [HttpPost("Cadastrar")]
        public IActionResult CadastrarFuncionario([FromBody] Funcionario funcionario)
        {
            if (funcionario == null || string.IsNullOrWhiteSpace(funcionario.Nome))
                return BadRequest(new { sucesso = false, mensagem = "Nome é obrigatório" });

            funcionario.Id = _proximoId++;
            funcionario.DataContratacao = DateTime.Now;
            funcionario.Status = string.IsNullOrWhiteSpace(funcionario.Status) ? "Ativo" : funcionario.Status;
            
            funcionarios.Add(funcionario);
            
            return CreatedAtAction(nameof(ObterFuncionarioPorId), new { id = funcionario.Id }, 
                new { sucesso = true, mensagem = "Funcionário cadastrado com sucesso", data = funcionario });
        }

        [HttpGet("BuscarPorId/{id}")]
        public IActionResult ObterFuncionarioPorId(int id)
        {
            var funcionario = funcionarios.FirstOrDefault(f => f.Id == id);
            return funcionario == null ? NotFound() : Ok(funcionario);
        }
    }
}