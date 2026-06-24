using LinkUpPro.Core.Domain.Entities.Battleship;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations.Battleship
{
    public class BarcoConfiguration : IEntityTypeConfiguration<Barco>
    {
        public void Configure(EntityTypeBuilder<Barco> builder)
        {
            builder.ToTable("Barcos");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Tipo)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(b => b.NumeroJugador)
                .IsRequired();

            builder.Property(b => b.Posicionado)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasMany(b => b.Posiciones)
                .WithOne(p => p.Barco)
                .HasForeignKey(p => p.BarcoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(b => new { b.PartidaId, b.NumeroJugador });
        }
    }
}