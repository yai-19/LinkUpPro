using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations
{
    public class NotificacionConfiguration : IEntityTypeConfiguration<Notificacion>
    {
        public void Configure(EntityTypeBuilder<Notificacion> builder)
        {
            #region Basic Configuration
            builder.ToTable("Notificaciones");
            builder.HasKey(n => n.Id);
            #endregion

            #region Property Configuration
            builder.Property(n => n.TipoNotificacion).IsRequired();
            builder.Property(n => n.Descripcion).IsRequired().HasMaxLength(500);
            builder.Property(n => n.EstaLeida).IsRequired().HasDefaultValue(false);
            builder.Property(n => n.FechaCreacion).IsRequired();
            builder.Property(n => n.UsuarioOrigenId).IsRequired();
            builder.Property(n => n.UsuarioDestinoId).IsRequired();
            #endregion

            #region Relationship Configuration
            builder.HasOne(n => n.Publicacion)
                .WithMany(p => p.Notificaciones)
                .HasForeignKey(n => n.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Comentario)
                .WithMany(c => c.Notificaciones)
                .HasForeignKey(n => n.ComentarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Respuesta)
                .WithMany(r => r.Notificaciones)
                .HasForeignKey(n => n.RespuestaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Reaccion)
                .WithMany()
                .HasForeignKey(n => n.ReaccionId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}