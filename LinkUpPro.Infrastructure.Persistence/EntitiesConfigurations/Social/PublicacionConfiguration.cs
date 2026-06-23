using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities.Social;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations.Social
{
    public class PublicacionConfiguration : IEntityTypeConfiguration<Publicacion>
    {
        public void Configure(EntityTypeBuilder<Publicacion> builder)
        {
            #region Basic Configuration
            builder.ToTable("Publicaciones");
            builder.HasKey(p => p.Id);
            #endregion

            #region Property Configuration
            builder.Property(p => p.Contenido).IsRequired().HasMaxLength(1000);
            builder.Property(p => p.TipoContenido).IsRequired();
            builder.Property(p => p.RutaImagen).HasMaxLength(500);
            builder.Property(p => p.EnlaceYouTube).HasMaxLength(500);
            builder.Property(p => p.IdVideoYouTube).HasMaxLength(50);
            builder.Property(p => p.Privacidad).IsRequired().HasDefaultValue(Privacidad.SoloAmigos);
            builder.Property(p => p.PermiteComentarios).IsRequired().HasDefaultValue(true);
            builder.Property(p => p.EstaEditada).IsRequired().HasDefaultValue(false);
            builder.Property(p => p.EstaEliminada).IsRequired().HasDefaultValue(false);
            builder.Property(p => p.FechaCreacion).IsRequired();
            builder.Property(p => p.FechaEdicion);
            builder.Property(p => p.UsuarioId).IsRequired(); //fk a usuario
            #endregion

            #region Relationship Configuration
            builder.HasMany(p => p.Comentarios)
                .WithOne(c => c.Publicacion)
                .HasForeignKey(c => c.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Reacciones)
                .WithOne(r => r.Publicacion)
                .HasForeignKey(r => r.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Notificaciones)
                .WithOne(n => n.Publicacion)
                .HasForeignKey(n => n.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}