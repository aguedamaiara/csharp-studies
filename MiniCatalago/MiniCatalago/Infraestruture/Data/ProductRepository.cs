using MiniCatalago.Core.Interfaces;

namespace MiniCatalago.Infraestruture.Data
{
    public class ProductRepository : IProductRepository
    {

        private readonly ProductDbContext _context;

        public ProductRepository(ProductDbContext context)
        {
            _context = context;
        }

        public Task AddAsync(Product product)
        {
            throw new NotImplementedException();
        }

        public Task AddSync(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
