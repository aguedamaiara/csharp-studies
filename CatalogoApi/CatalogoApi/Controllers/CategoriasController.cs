using CatalogoApi.Data;
using CatalogoApi.Models;
using CatalogoApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _repository;

        public CategoriasController(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        //[HttpGet("produtos")]
        //public async Task<ActionResult<IEnumerable<Categoria>>> GetCategoriasProdutos()
        //{
        //    var categoriasComProdutos = await _repository.GetCategoriasComProdutosAsync();
        //    return Ok(categoriasComProdutos);
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> Get()
        {
            var categorias = await _repository.GetAllAsync();
            return Ok(categorias);
        }


        //[HttpGet("{id:int}", Name = "ObterCategoria")]
        //public async Task<ActionResult<Categoria>> Get(int id)
        //{
        //    var categoria = await _repository.GetByIdAsync(id);
        //    if (categoria == null)
        //        return NotFound("Categoria não encontrada...");
        //    return Ok(categoria);
        //}

        // <<< MUDANÇA 1: Adicionar Name = "ObterCategoria" para o Post funcionar
        [HttpGet("{id:int}", Name = "ObterCategoria")]
        public async Task<ActionResult<Categoria>> GetAsync(int id)
        {
            // <<< MUDANÇA 2: Usar o novo método para buscar com produtos
            var categoria = await _repository.GetCategoriaComProdutosAsync(id);

            // <<< MUDANÇA 3: Validar se a categoria foi encontrada
            if (categoria is null)
            {
                return NotFound("Categoria não localizada.");
            }
            return Ok(categoria);
        }


        [HttpPost]
        public async Task<ActionResult<Categoria>> Post([FromBody] Categoria categoria)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var novaCategoria = await _repository.AddAsync(categoria);
            return CreatedAtRoute("ObterCategoria", new { id = categoria.CategoriaId }, categoria);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromBody] Categoria categoria)
        {
            if (id != categoria.CategoriaId)
                return BadRequest("Id da categoria não confere.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _repository.UpdateAsync(categoria);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
           var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
                return NotFound("Categoria não encontrada.");

            await _repository.SaveChangesAsync();
            return NoContent();
        }

        //private Categoria? BuscarCategoria(int id)
        //{
        //    return _context.Categorias
        //        .AsNoTracking()
        //        .FirstOrDefault(p => p.CategoriaId == id);
        //}
    }
}