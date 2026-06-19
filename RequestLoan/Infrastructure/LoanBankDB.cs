using System.Reflection;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Domain;

namespace PruebaTecnica.Infrastructure
{
    public class LoanBankDB : DbContext
    {
        public LoanBankDB(DbContextOptions<LoanBankDB> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<LoanRequest> LoanRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplica las configuraciones (EntityConfigurations) automáticamente
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
