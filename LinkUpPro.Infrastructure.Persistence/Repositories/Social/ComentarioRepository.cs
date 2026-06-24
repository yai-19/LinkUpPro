using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class ComentarioRepository : GenericRepository<Comentario>, IComentarioRepository
    {
        public ComentarioRepository(LinkUpProDbContext dbContext) : base(dbContext) { }

        public async Task<Comentario?> GetByIdWithRespuestasAsync(int id)
        {
            return await _dbContext.Set<Comentario>()
                .Include(c => c.Respuestas.Where(r => !r.EstaEliminada))
                    .ThenInclude(r => r.Respuestas.Where(sub => !sub.EstaEliminada))
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Comentario>> GetByPublicacionIdAsync(int publicacionId)
        {
            return await _dbContext.Set<Comentario>()
                .Where(c => c.PublicacionId == publicacionId && !c.EstaEliminado)
                .Include(c => c.Respuestas.Where(r => !r.EstaEliminada))
                    .ThenInclude(r => r.Respuestas.Where(sub => !sub.EstaEliminada))
                .OrderBy(c => c.FechaCreacion)
                .ToListAsync();
        }
    }
}