using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Interfaces.Battleship;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories.Battleship
{
    public class AtaqueRepository : GenericRepository<Ataque>, IAtaqueRepository
    {
        public AtaqueRepository(LinkUpProDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Ataque>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugadorAtacante)
        {
            return await _dbContext.Set<Ataque>()
                .Where(a => a.PartidaId == partidaId && a.NumeroJugadorAtacante == numeroJugadorAtacante)
                .ToListAsync();
        }

        public async Task<bool> ExisteAtaqueEnCeldaAsync(int partidaId, int numeroJugadorAtacante, int fila, int columna)
        {
            return await _dbContext.Set<Ataque>()
                .AnyAsync(a => a.PartidaId == partidaId
                               && a.NumeroJugadorAtacante == numeroJugadorAtacante
                               && a.Fila == fila
                               && a.Columna == columna);
        }
    }
}