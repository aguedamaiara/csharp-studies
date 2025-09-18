using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EntityLearn.Models;

namespace EntityLearn.Data
{
    public class EntityLearnContext : DbContext
    {
        public EntityLearnContext (DbContextOptions<EntityLearnContext> options)
            : base(options)
        {
        }

        public DbSet<EntityLearn.Models.Student> Student { get; set; } = default!;
        public DbSet<EntityLearn.Models.Grade> Grade { get; set; } = default!;
    }
}
