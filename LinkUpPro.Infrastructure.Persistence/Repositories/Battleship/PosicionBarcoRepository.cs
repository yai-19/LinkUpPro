using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Interfaces.Battleship;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories.Battleship
{
    public class PosicionBarcoRepository : GenericRepository<PosicionBarco>, IPosicionBarcoRepository
    {
        public PosicionBarcoRepository(LinkUpProDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<PosicionBarco>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugador)
        {
            return await _dbContext.Set<PosicionBarco>()
                .Include(p => p.Barco)
                .Where(p => p.Barco.PartidaId == partidaId && p.Barco.NumeroJugador == numeroJugador)
                .ToListAsync();
        }
    }
}