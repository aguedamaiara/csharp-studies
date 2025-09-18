namespace GerenciadorDeProjetos.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoriaRepository CategoriaRepository { get; }

        IProdutoRepository ProdutoRepository { get; }

        //Centralizar as operações de persistência em um único método.
        Task<int> CommitAsync();
    }
}
