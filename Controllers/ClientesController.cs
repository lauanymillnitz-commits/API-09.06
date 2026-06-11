using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API_09._06.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace SuaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Nome = "João Silva", Email = "joao@email.com", Telefone = "(11) 99999-9999" },
            new Cliente { Id = 2, Nome = "Maria Santos", Email = "maria@email.com", Telefone = "(11) 88888-8888" },
            new Cliente { Id = 3, Nome = "Carlos Oliveira", Email = "carlos@email.com", Telefone = "(11) 77777-7777" }
        };
        private static int nextId = 4;

        // 3) Endpoint GET que retorna todos os clientes
        [HttpGet]
        public IActionResult ObterTodosClientes()
        {
            return Ok(clientes);
        }

        // 8) Endpoint POST para cadastrar um novo cliente
        [HttpPost]
        public IActionResult CadastrarCliente([FromBody] Cliente novoCliente)
        {
            if (novoCliente == null)
                return BadRequest("Dados do cliente inválidos");

            if (string.IsNullOrEmpty(novoCliente.Nome))
                return BadRequest("O nome do cliente é obrigatório");

            novoCliente.Id = nextId++;
            clientes.Add(novoCliente);
            
            return CreatedAtAction(nameof(ObterClientePorId), new { id = novoCliente.Id }, novoCliente);
        }

        // Método auxiliar para buscar cliente por Id (usado no CreatedAtAction)
        [HttpGet("{id}")]
        public IActionResult ObterClientePorId(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
                return NotFound($"Cliente com ID {id} não encontrado");
            return Ok(cliente);
        }

        // 15) Endpoint PUT para editar um cliente pelo Id
        [HttpPut("{id}")]
        public IActionResult EditarCliente(int id, [FromBody] Cliente clienteAtualizado)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            
            if (cliente == null)
                return NotFound($"Cliente com ID {id} não encontrado");

            if (string.IsNullOrEmpty(clienteAtualizado.Nome))
                return BadRequest("O nome do cliente é obrigatório");

            // Atualiza os dados
            cliente.Nome = clienteAtualizado.Nome;
            cliente.Email = clienteAtualizado.Email;
            cliente.Telefone = clienteAtualizado.Telefone;
            
            return Ok(cliente);
        }

        // 20) Endpoint DELETE para excluir cliente
        [HttpDelete("{id}")]
        public IActionResult ExcluirCliente(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            
            if (cliente == null)
                return NotFound($"Cliente com ID {id} não encontrado");

            clientes.Remove(cliente);
            return NoContent();
        }
    }
}