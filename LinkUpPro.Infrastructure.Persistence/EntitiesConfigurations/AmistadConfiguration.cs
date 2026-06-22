using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations
{
    public class AmistadConfiguration : IEntityTypeConfiguration<Amistad>
    {
        public void Configure(EntityTypeBuilder<Amistad> builder)
        {
            #region Basic Configuration
            builder.ToTable("Amistades");
            builder.HasKey(a => a.Id);
            #endregion

            #region Property Configuration
            builder.Property(a => a.Estado).IsRequired();
            builder.Property(a => a.FechaCreacion).IsRequired();
            builder.Property(a => a.FechaEliminacion);
            builder.Property(a => a.UsuarioUnoId).IsRequired();
            builder.Property(a => a.UsuarioDosId).IsRequired();
            builder.HasIndex(a => new { a.UsuarioUnoId, a.UsuarioDosId }).IsUnique();
            #endregion

            #region Relationship Configuration
            // Si necesito definir la FK explícita hacia  usuario, iría aquí.
            #endregion
        }
    }
}