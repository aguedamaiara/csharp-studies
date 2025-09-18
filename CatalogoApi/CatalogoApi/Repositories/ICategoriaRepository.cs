using CatalogoApi.Models;

namespace CatalogoApi.Repositories
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(int id);
        Task<Categoria> AddAsync(Categoria categoria);
        Task<Categoria> UpdateAsync(Categoria categoria);
        Task<bool> DeleteAsync(int id);
        Task<bool> SaveChangesAsync();

        Task<Categoria?> GetCategoriaComProdutosAsync(int id);
    }
}
