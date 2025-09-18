using Microsoft.EntityFrameworkCore;
using ClinicaApp.Models;
namespace ClinicaApp.Data
{
    public class ClinicaContext: DbContext
    {
        public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
        {
        }
    
        public DbSet<Models.Cliente> Clientes { get; set; }


        public DbSet<Models.Agendamento> Agendamentos { get; set; }
    }
}
