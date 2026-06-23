using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations.Social
{
    public class ComentarioConfiguration : IEntityTypeConfiguration<Comentario>
    {
        public void Configure(EntityTypeBuilder<Comentario> builder)
        {
            #region Basic Configuration
            builder.ToTable("Comentarios");
            builder.HasKey(c => c.Id);
            #endregion

            #region Property Configuration
            builder.Property(c => c.Contenido).IsRequired().HasMaxLength(500);
            builder.Property(c => c.EstaEditado).IsRequired().HasDefaultValue(false);
            builder.Property(c => c.EstaEliminado).IsRequired().HasDefaultValue(false);
            builder.Property(c => c.FechaCreacion).IsRequired();
            builder.Property(c => c.FechaEdicion);
            builder.Property(c => c.UsuarioId).IsRequired();
            #endregion

            #region Relationship Configuration
            builder.HasOne(c => c.Publicacion)
                .WithMany(p => p.Comentarios)
                .HasForeignKey(c => c.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Respuestas)
                .WithOne(r => r.Comentario)
                .HasForeignKey(r => r.ComentarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Notificaciones)
                .WithOne(n => n.Comentario)
                .HasForeignKey(n => n.ComentarioId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}