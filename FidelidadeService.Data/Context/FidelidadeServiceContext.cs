using FidelidadeService.Data.Mappings;
using FidelidadeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FidelidadeService.Data.Context
{
    public class FidelidadeServiceContext : DbContext
    {
        public FidelidadeServiceContext(DbContextOptions<FidelidadeServiceContext> options) : base(options)
        {
        }

        public DbSet<Loja> Loja { get; set; }
        public DbSet<Saldo> Saldo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new LojaMap());
            modelBuilder.ApplyConfiguration(new SaldoMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}
