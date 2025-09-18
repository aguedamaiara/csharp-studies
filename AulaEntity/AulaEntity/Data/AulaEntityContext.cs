using Microsoft.EntityFrameworkCore;
using AulaEntity.Models;

namespace AulaEntity.Data
{
    public class AulaEntityContext : DbContext
    {
        public AulaEntityContext(DbContextOptions<AulaEntityContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Student { get; set; }
        public DbSet<Grade> Grade { get; set; }
    }
}