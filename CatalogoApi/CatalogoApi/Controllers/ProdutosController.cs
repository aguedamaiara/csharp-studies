using CatalogoApi.Data;
using CatalogoApi.Models;
using CatalogoApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Controllers
{
    //[Route("[controller]")]
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        //INJETAR  A INSTÂNCIA DO CONTEXTO DO BANCO DE DADOS
        //ANTES: private readonly AppDbContext _context;//dependencia direta do entity framework core
        //public ProdutosController(AppDbContext context)
        //{
        //    _context = context;
        //}


        //INJETAR A INSTÂNCIA DO REPOSITÓRIO
        private readonly IRepository _repository;

        public ProdutosController(IRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> Get()
        {
            //BUSCAR TODOS OS PRODUTOS
            var produtos = await _repository.GetAllAsync<Produto>();
            return Ok(produtos);
        }

        [HttpGet("{id:int}", Name = "ObterProduto")]
        public async Task<ActionResult<Produto>> Get(int id)
        {
            var produto = await _repository.GetByIdAsync<Produto>(id);
            return Ok(produto);
        }

        //[HttpGet("{id:int}")]
        //public ActionResult<Produto> Get(int id)
        //{
        //    //usar o first ele retorna o primeiro elemento que satisfaz a condição ou Lança InvalidOperationException

        //    //usar o fristordefault ele retorna oRetorna null (referência) ou default(T) padrão dele Produto
        //    var produto = _context.Produtos.FirstOrDefault(p => p.ProdutoId == id);
        //    if (produto is null)
        //    {
        //        return NotFound("Produto não encontrado");
        //    }
        //    return (produto);
        //}

        //[HttpPost]
        //public async Task<ActionResult<Produto>> PostAsync(Produto produto)
        //{
        //    if (produto is null) return BadRequest();

        //    //var categoriaExiste = _repository.Categorias.Any(c => c.CategoriaId == produto.CategoriaId);

        //    //if (!categoriaExiste)
        //    //{
        //    //    return BadRequest($"CategoriaId {produto.CategoriaId} não existe.");
        //    //}

        //    await _repository.AddAsync(produto);
        //    await _repository.SaveChangesAsync();
        //    return new CreatedAtRouteResult("ObterProduto", new { id = produto.ProdutoId }, produto);
        //}

        [HttpPost]
        public async Task<ActionResult<Produto>> Post(Produto produto)
        {
            if (produto is null) return BadRequest();

            // Verifica se o produto já existe
            await _repository.AddAsync(produto);
            //SALVAR AS ALTERAÇÕES NO BANCO DE DADOS    
            await _repository.SaveChangesAsync();// Espera a tarefa ser concluída
            return new CreatedAtRouteResult("ObterProduto", new { id = produto.ProdutoId }, produto);
            //return StatusCode(201);
        }

        [HttpPut("{id:int}")]
        public  async Task<ActionResult> PutAsync(int id, Produto produto)
        {

            if (id != produto.ProdutoId)
            {
                return BadRequest("o id não localizado");
            }

            await _repository.UpdateAsync(produto);
            await _repository.SaveChangesAsync();
            return Ok(produto);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = _repository.DeleteAsync<Produto>(id).Result;

            if (!deleted)
            {
                return NotFound("produto não localizado");
            }

            await _repository.SaveChangesAsync();
            return NoContent();
        }
    }
}
