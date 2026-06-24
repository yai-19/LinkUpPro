using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfigurations
{
    public class SolicitudAmistadConfiguration : IEntityTypeConfiguration<SolicitudAmistad>
    {
        public void Configure(EntityTypeBuilder<SolicitudAmistad> builder)
        {
                #region Basic Configuration
                builder.ToTable("SolicitudesAmistad");
                builder.HasKey(s => s.Id);
                #endregion

                #region Property Configuration
                builder.Property(s => s.EmisorId).IsRequired().HasMaxLength(450);
                builder.Property(s => s.ReceptorId).IsRequired().HasMaxLength(450);
                builder.Property(s => s.Estado).IsRequired();
                builder.Property(s => s.FechaEnvio).IsRequired();
                builder.Property(s => s.VisibleParaEmisor).IsRequired().HasDefaultValue(true);
                #endregion

                #region Index
                builder.HasIndex(s => new { s.EmisorId, s.ReceptorId, s.Estado });
                #endregion
        }
    }
}