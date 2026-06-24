using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Interfaces.Battleship;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories.Battleship
{
    public class BarcoRepository : GenericRepository<Barco>, IBarcoRepository
    {
        public BarcoRepository(LinkUpProDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Barco>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugador)
        {
            return await _dbContext.Set<Barco>()
                .Include(b => b.Posiciones)
                .Where(b => b.PartidaId == partidaId && b.NumeroJugador == numeroJugador)
                .ToListAsync();
        }

        public async Task<List<Barco>> ObtenerNoPosicionadosAsync(int partidaId, int numeroJugador)
        {
            return await _dbContext.Set<Barco>()
                .Where(b => b.PartidaId == partidaId
                            && b.NumeroJugador == numeroJugador
                            && !b.Posicionado)
                .ToListAsync();
        }
    }
}