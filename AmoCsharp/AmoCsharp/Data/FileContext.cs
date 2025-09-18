using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AmoCsharp.Models;

namespace AmoCsharp.Data
{
    public class FileContext : DbContext
    {
        public FileContext (DbContextOptions<FileContext> options)
            : base(options)
        {
        }

        public DbSet<AmoCsharp.Models.Produto> Produto { get; set; } = default!;
    }
}
