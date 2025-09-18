
using Books.Data;
using Books.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksApi.Repositories
{
    public class AuthorRepository : IRepository<Author>
    {
        private readonly AppBooksContext _context;

        public AuthorRepository(AppBooksContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors.Include(a => a.Books).ToListAsync();
        }

        public async Task<Author> GetByIdAsync(int id)
        {
            return await _context.Authors.Include(a => a.Books)
                                         .FirstOrDefaultAsync(a => a.AuthorId == id);
        }

        public async Task AddAsync(Author entity)
        {
            await _context.Authors.AddAsync(entity);
        }

        public void Update(Author entity)
        {
            _context.Authors.Update(entity);
        }

        public void Delete(Author entity)
        {
            _context.Authors.Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

}
