using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations
{
    public class ReaccionConfiguration : IEntityTypeConfiguration<Reaccion>
    {
        public void Configure(EntityTypeBuilder<Reaccion> builder)
        {
            #region Basic Configuration
            builder.ToTable("Reacciones");
            builder.HasKey(r => r.Id);
            #endregion

            #region Property Configuration
            builder.Property(r => r.TipoReaccion).IsRequired();
            builder.Property(r => r.UsuarioId).IsRequired();
            builder.HasIndex(r => new { r.UsuarioId, r.PublicacionId }).IsUnique();
            #endregion

            #region Relationship Configuration
            builder.HasOne(r => r.Publicacion)
                .WithMany(p => p.Reacciones)
                .HasForeignKey(r => r.PublicacionId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}