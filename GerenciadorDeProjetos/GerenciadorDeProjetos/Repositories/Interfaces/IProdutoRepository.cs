using GerenciadorDeProjetos.Models;

namespace GerenciadorDeProjetos.Repositories.Interfaces
{
    public interface IProdutoRepository 

       {
            Task AddAsync(Produto produto);

        Task<IEnumerable<Produto>> GetAllAsync();
    }
    }
