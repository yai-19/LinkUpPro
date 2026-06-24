using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Entities.Social;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Contexts
{
    public class LinkUpProDbContext: DbContext
    {
        public LinkUpProDbContext(DbContextOptions<LinkUpProDbContext> options) : base(options) { }

        public DbSet<Reaccion> Reacciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Amistad> Amistades { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }
        public DbSet<SolicitudAmistad> SolicitudesAmistad { get; set; }



        public DbSet<Partida> Partidas { get; set; }
        public DbSet<Barco> Barcos { get; set; }
        public DbSet<PosicionBarco> PosicionesBarco { get; set; }
        public DbSet<Ataque> Ataques { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LinkUpProDbContext).Assembly);

        }
    }
}
