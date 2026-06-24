using LinkUpPro.Core.Domain.Entities.Battleship;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations.Battleship
{
    public class PosicionBarcoConfiguration : IEntityTypeConfiguration<PosicionBarco>
    {
        public void Configure(EntityTypeBuilder<PosicionBarco> builder)
        {
            builder.ToTable("PosicionesBarco");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Fila)
                .IsRequired();

            builder.Property(p => p.Columna)
                .IsRequired();

            builder.Property(p => p.Impactada)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasIndex(p => new { p.BarcoId, p.Fila, p.Columna })
                .IsUnique();
        }
    }
}