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
    public class ProdutosController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 2500, QuantidadeEmEstoque = 10 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 50, QuantidadeEmEstoque = 30 },
            new Produto { Id = 3, Nome = "Teclado", Preco = 150, QuantidadeEmEstoque = 15 },
            new Produto { Id = 4, Nome = "Monitor", Preco = 1200, QuantidadeEmEstoque = 5 },
            new Produto { Id = 5, Nome = "Cadeira", Preco = 350, QuantidadeEmEstoque = 8 }
        };
        private static int nextId = 6;

        // 1) Endpoint GET que retorna uma lista de produtos
        [HttpGet("ObterListaProdutos")]
        public IActionResult ObterListaProdutos()
        {
            return Ok(produtos);
        }

        // 2) Endpoint GET que busca um produto pelo Id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound($"Produto com ID {id} não encontrado");
            return Ok(produto);
        }

        // 5) Endpoint GET que retorna apenas produtos com preço maior que 100
        [HttpGet("PrecoMaiorQue100")]
        public IActionResult GetPrecoMaiorQue100()
        {
            var produtosFiltrados = produtos.Where(p => p.Preco > 100).ToList();
            return Ok(produtosFiltrados);
        }

        // 6) Endpoint GET que pesquisa produtos pelo nome
        [HttpGet("Pesquisar")]
        public IActionResult PesquisarPorNome([FromQuery] string nome)
        {
            var produtosEncontrados = produtos
                .Where(p => p.Nome.ToLower().Contains(nome.ToLower()))
                .ToList();

            if (!produtosEncontrados.Any())
                return NotFound($"Nenhum produto encontrado com o nome: {nome}");

            return Ok(produtosEncontrados);
        }

        // 7) Endpoint POST para cadastrar um novo produto
        [HttpPost]
        public IActionResult CadastrarProduto([FromBody] Produto novoProduto)
        {
            if (novoProduto == null)
                return BadRequest("Produto inválido");

            novoProduto.Id = nextId++;
            produtos.Add(novoProduto);
            return CreatedAtAction(nameof(GetById), new { id = novoProduto.Id }, novoProduto);
        }

        // 13) Endpoint PUT para alterar o nome de um produto
        [HttpPut("{id}/Nome")]
        public IActionResult AlterarNome(int id, [FromQuery] string nome)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound($"Produto com ID {id} não encontrado");

            produto.Nome = nome;
            return Ok(produto);
        }

        // 14) Endpoint PUT para alterar o preço de um produto
        [HttpPut("{id}/Preco")]
        public IActionResult AlterarPreco(int id, [FromQuery] double preco)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound($"Produto com ID {id} não encontrado");

            produto.Preco = preco;
            return Ok(produto);
        }
        // 17) PUT retornando NoContent
        [HttpPut("{id}/estoque")]
        public IActionResult AtualizarEstoqueSemRetorno(int id, [FromQuery] int quantidade)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound($"Produto com ID {id} não encontrado");

            produto.QuantidadeEmEstoque = quantidade;
            return NoContent();
        }

        // 19) Endpoint DELETE para remover produto por Id
        [HttpDelete("{id}")]
        public IActionResult RemoverProduto(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound($"Produto com ID {id} não encontrado");

            produtos.Remove(produto);
            return NoContent();
        }
    }
}