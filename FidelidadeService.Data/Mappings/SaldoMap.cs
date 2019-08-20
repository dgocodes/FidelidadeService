using FidelidadeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FidelidadeService.Data.Mappings
{
    public class SaldoMap : IEntityTypeConfiguration<Saldo>
    {
        public void Configure(EntityTypeBuilder<Saldo> builder)
        {
            builder.ToTable("SALDO_HISTORICO");

            builder.HasKey(i => i.Id);

            builder.Property(x => x.Cliente)
                   .IsRequired()
                   .HasMaxLength(40)
                   .HasColumnType("nvarchar(40)");

            builder.Property(x => x.SaldoPontos)
                   .IsRequired()
                   .HasColumnType("int");

            builder.Property(x => x.SaldoReais)
                   .IsRequired()
                   .HasColumnType("decimal(15,2)");
        }
    }
}
