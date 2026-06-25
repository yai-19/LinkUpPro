using LinkUpPro.Core.Domain.Entities.Battleship;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations.Battleship
{
    public class PartidaConfiguration : IEntityTypeConfiguration<Partida>
    {
        public void Configure(EntityTypeBuilder<Partida> builder)
        {
            builder.ToTable("Partidas");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Estado)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(p => p.FechaInicio)
                .IsRequired();

            builder.Property(p => p.FechaAsignacionTurno)
                .IsRequired();

            builder.Property(p => p.NumeroJugadorTurnoActual)
                .IsRequired();

            builder.Property(p => p.Jugador1Id)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(p => p.Jugador2Id)
                .IsRequired()
                .HasMaxLength(450);

            builder.HasMany(p => p.Barcos)
                .WithOne(b => b.Partida)
                .HasForeignKey(b => b.PartidaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Ataques)
                .WithOne(a => a.Partida)
                .HasForeignKey(a => a.PartidaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(p => new { p.Jugador1Id, p.Jugador2Id, p.Estado });
        }
    }
}