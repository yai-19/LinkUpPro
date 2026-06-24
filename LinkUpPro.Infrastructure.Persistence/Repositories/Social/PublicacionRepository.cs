using LinkUpPro.Core.Domain.Common.Enums;
using LinkUpPro.Core.Domain.Entities.Social;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class PublicacionRepository : GenericRepository<Publicacion>, IPublicacionRepository
    {
        public PublicacionRepository(LinkUpProDbContext dbContext) : base(dbContext) { }

        public async Task<Publicacion?> GetByIdWithIncludesAsync(int id)
        {
            return await _dbContext.Set<Publicacion>()
                .Include(p => p.Comentarios.Where(c => !c.EstaEliminado))
                    .ThenInclude(c => c.Respuestas.Where(r => !r.EstaEliminada))
                        .ThenInclude(r => r.Respuestas.Where(sub => !sub.EstaEliminada))
                .Include(p => p.Reacciones)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Publicacion>> GetFeedAsync(List<string> amigosIds)
        {
            return await _dbContext.Set<Publicacion>()
                .Where(p => !p.EstaEliminada && amigosIds.Contains(p.UsuarioId))
                .Include(p => p.Comentarios.Where(c => !c.EstaEliminado))
                    .ThenInclude(c => c.Respuestas.Where(r => !r.EstaEliminada))
                        .ThenInclude(r => r.Respuestas.Where(sub => !sub.EstaEliminada))
                .Include(p => p.Reacciones)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }
        
        public async Task<List<Publicacion>> GetFeedAsync(List<string> amigosIds, string usuarioAutenticadoId)
        {
            return await _dbContext.Set<Publicacion>()
                .Where(p =>
                    !p.EstaEliminada &&
                    amigosIds.Contains(p.UsuarioId) &&
                    (p.Privacidad != Privacidad.SoloYo || p.UsuarioId == usuarioAutenticadoId))
                .Include(p => p.Comentarios.Where(c => !c.EstaEliminado))
                    .ThenInclude(c => c.Respuestas.Where(r => !r.EstaEliminada))
                        .ThenInclude(r => r.Respuestas.Where(sub => !sub.EstaEliminada))
                .Include(p => p.Reacciones)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }
    }
}