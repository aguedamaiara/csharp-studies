using Books.Data;
using Books.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksApi.Repositories
{
    public class BookRepository : IRepository<Book>
    {
        private readonly AppBooksContext _context;

        public BookRepository(AppBooksContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books.Include(b => b.Author).ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _context.Books.Include(b => b.Author)
                                       .FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task AddAsync(Book entity)
        {
            await _context.Books.AddAsync(entity);
        }

        public void Update(Book entity)
        {
            _context.Books.Update(entity);
        }

        public void Delete(Book entity)
        {
            _context.Books.Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

