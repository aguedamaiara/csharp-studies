using ApiCatalogo.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCatalogo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<Models.Produto> Produtos { get; set; } = null!;

        public DbSet<Models.Categoria> Categorias { get; set; } = null!;

    }
}