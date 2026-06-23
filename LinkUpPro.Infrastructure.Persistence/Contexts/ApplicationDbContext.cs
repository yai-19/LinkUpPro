using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<SolicitudAmistad> SolicitudesAmistad { get; set; }
        public DbSet<Amistad> Amistades { get; set; }
        public DbSet<Reaccion> Reacciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("social");

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // ─── SolicitudAmistad ─────────────────────────────────────────────────
            modelBuilder.Entity<SolicitudAmistad>(e =>
            {
                e.ToTable("SolicitudesAmistad");
                e.HasKey(s => s.Id);

                e.Property(s => s.EmisorId).IsRequired().HasMaxLength(450);
                e.Property(s => s.ReceptorId).IsRequired().HasMaxLength(450);
                e.Property(s => s.Estado).IsRequired();
                e.Property(s => s.FechaEnvio).IsRequired();
                e.Property(s => s.VisibleParaEmisor).IsRequired().HasDefaultValue(true);

                // Índice: búsqueda rápida de solicitudes pendientes entre pareja
                e.HasIndex(s => new { s.EmisorId, s.ReceptorId, s.Estado });
            });
        }
    }
}
