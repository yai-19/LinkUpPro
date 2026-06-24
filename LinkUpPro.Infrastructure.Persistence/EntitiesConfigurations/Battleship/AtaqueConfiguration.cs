using LinkUpPro.Core.Domain.Entities.Battleship;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations.Battleship
{
    public class AtaqueConfiguration : IEntityTypeConfiguration<Ataque>
    {
        public void Configure(EntityTypeBuilder<Ataque> builder)
        {
            builder.ToTable("Ataques");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.NumeroJugadorAtacante)
                .IsRequired();

            builder.Property(a => a.Fila)
                .IsRequired();

            builder.Property(a => a.Columna)
                .IsRequired();

            builder.Property(a => a.Resultado)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(a => a.FechaHora)
                .IsRequired();

            builder.HasIndex(a => new { a.PartidaId, a.NumeroJugadorAtacante, a.Fila, a.Columna })
                .IsUnique();
        }
    }
}