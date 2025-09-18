using CatalogoApi.Data;
using CatalogoApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VendasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Venda>> Get()
        {
            var vendas = _context.Vendas
                .Include(v => v.Produto)
                .Include(v => v.Categoria)
                .AsNoTracking()
                .ToList();

            return Ok(vendas);
        }

        [HttpGet("{id:int}", Name = "ObterVenda")]
        public ActionResult<Venda> Get(int id)
        {
            var venda = _context.Vendas
                .Include(v => v.Produto)
                .Include(v => v.Categoria)
                .AsNoTracking()
                .FirstOrDefault(v => v.VendaId == id);

            if (venda is null)
                return NotFound("Venda não encontrada.");

            return Ok(venda);
        }

        [HttpPost]
        public ActionResult<Venda> Post([FromBody] Venda venda)
        {
            if (!_context.Produtos.Any(p => p.ProdutoId == venda.ProdutoId))
                return BadRequest($"ProdutoId {venda.ProdutoId} não encontrado.");

            if (!_context.Categorias.Any(c => c.CategoriaId == venda.CategoriaId))
                return BadRequest($"CategoriaId {venda.CategoriaId} não encontrado.");

            venda.DataVenda = DateTime.UtcNow;

            _context.Vendas.Add(venda);
            _context.SaveChanges();

            return CreatedAtRoute("ObterVenda", new { id = venda.VendaId }, venda);
        }
    }
}