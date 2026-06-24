using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class NotificacionRepository : GenericRepository<Notificacion>, INotificacionRepository
    {
        public NotificacionRepository(LinkUpProDbContext dbContext) : base(dbContext) { }

        public async Task<List<Notificacion>> GetByDestinoOrdenadoAsync(string usuarioDestinoId)
        {
            return await _dbContext.Set<Notificacion>()
                .Where(n => n.UsuarioDestinoId == usuarioDestinoId)
                .OrderByDescending(n => n.FechaCreacion)
                .ToListAsync();
        }

        public async Task<int> ContarNoLeidasAsync(string usuarioDestinoId)
        {
            return await _dbContext.Set<Notificacion>()
                .CountAsync(n => n.UsuarioDestinoId == usuarioDestinoId && !n.EstaLeida);
        }
    }
}