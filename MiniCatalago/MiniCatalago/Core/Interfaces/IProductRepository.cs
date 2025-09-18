namespace MiniCatalago.Core.Interfaces
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);
        Task AddSync(Product product);  
    }
}
