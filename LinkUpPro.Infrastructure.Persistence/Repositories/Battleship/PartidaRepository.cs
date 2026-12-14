using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Interfaces.Battleship;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories.Battleship
{
    public class PartidaRepository : GenericRepository<Partida>, IPartidaRepository
    {
        public PartidaRepository(LinkUpProDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Partida?> ObtenerPorIdConBarcosYAtaquesAsync(int id)
        {
            return await _dbContext.Set<Partida>()
                .Include(p => p.Barcos)
                    .ThenInclude(b => b.Posiciones)
                .Include(p => p.Ataques)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Partida>> ObtenerActivasPorUsuarioAsync(string usuarioId)
        {
            return await _dbContext.Set<Partida>()
                .Include(p => p.Barcos)
                    .ThenInclude(b => b.Posiciones)
                .Include(p => p.Ataques)
                .Where(p => (p.Jugador1Id == usuarioId || p.Jugador2Id == usuarioId)
                            && p.Estado != EstadoPartida.Finalizada)
                .OrderByDescending(p => p.FechaInicio)
                .ToListAsync();
        }

        public async Task<List<Partida>> ObtenerHistorialPorUsuarioAsync(string usuarioId)
        {
            return await _dbContext.Set<Partida>()
                .Include(p => p.Barcos)
                    .ThenInclude(b => b.Posiciones)
                .Include(p => p.Ataques)
                .Where(p => (p.Jugador1Id == usuarioId || p.Jugador2Id == usuarioId)
                            && p.Estado == EstadoPartida.Finalizada)
                .OrderByDescending(p => p.FechaFin)
                .ToListAsync();
        }

        public async Task<bool> ExistePartidaActivaEntreUsuariosAsync(string usuario1Id, string usuario2Id)
        {
            return await _dbContext.Set<Partida>()
                .AnyAsync(p =>
                    p.Estado != EstadoPartida.Finalizada &&
                    ((p.Jugador1Id == usuario1Id && p.Jugador2Id == usuario2Id) ||
                     (p.Jugador1Id == usuario2Id && p.Jugador2Id == usuario1Id)));
        }

        public async Task<List<Partida>> ObtenerEnCursoParaValidarAbandonoAsync()
        {
            return await _dbContext.Set<Partida>()
                .Include(p => p.Barcos)
                    .ThenInclude(b => b.Posiciones)
                .Include(p => p.Ataques)
                .Where(p => p.Estado == EstadoPartida.EnCurso)
                .ToListAsync();
        }
    }
}