using FidelidadeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace FidelidadeService.Data.Mappings
{
    public class LojaMap : IEntityTypeConfiguration<Loja>
    { 
        public void Configure(EntityTypeBuilder<Loja> builder)
        {
            builder.ToTable("CHAVE_LOJA");

            builder.HasKey(i => i.Id);

            builder.Property(x => x.Chave)
                   .IsRequired()
                   .HasMaxLength(40)
                   .HasColumnType("nvarchar(40)");

            builder.Property(x => x.CodigoLoja)
                   .IsRequired()
                   .HasMaxLength(5)
                   .HasColumnType("nvarchar(5)");

            builder.HasData(new Loja(Guid.Empty, "4B335B6F-9C4D-47F7-B798-C46FFBC4881A", "1"));
        }
    }
}
