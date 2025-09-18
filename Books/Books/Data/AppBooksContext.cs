using Microsoft.EntityFrameworkCore;
using Books.Models;

namespace Books.Data

{
    public class AppBooksContext: DbContext
    { 
        public AppBooksContext(DbContextOptions<AppBooksContext> options): base(options)
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
    }
}
