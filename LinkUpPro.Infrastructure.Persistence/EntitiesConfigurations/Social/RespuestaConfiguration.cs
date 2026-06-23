using LinkUpPro.Core.Domain.Entities.Social;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations.Social
{
    public class RespuestaConfiguration : IEntityTypeConfiguration<Respuesta>
    {
        public void Configure(EntityTypeBuilder<Respuesta> builder)
        {
            #region Basic Configuration
            builder.ToTable("Respuestas");
            builder.HasKey(r => r.Id);
            #endregion

            #region Property Configuration
            builder.Property(r => r.Contenido).IsRequired().HasMaxLength(500);
            builder.Property(r => r.EstaEditada).IsRequired().HasDefaultValue(false);
            builder.Property(r => r.EstaEliminada).IsRequired().HasDefaultValue(false);
            builder.Property(r => r.FechaCreacion).IsRequired();
            builder.Property(r => r.FechaEdicion);
            builder.Property(r => r.UsuarioId).IsRequired();
            #endregion

            #region Relationship Configuration
            builder.HasOne(r => r.Comentario)
                .WithMany(c => c.Respuestas)
                .HasForeignKey(r => r.ComentarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.RespuestaPadre)
                .WithMany(r => r.Respuestas)
                .HasForeignKey(r => r.RespuestaPadreId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.Notificaciones)
                .WithOne(n => n.Respuesta)
                .HasForeignKey(n => n.RespuestaId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}