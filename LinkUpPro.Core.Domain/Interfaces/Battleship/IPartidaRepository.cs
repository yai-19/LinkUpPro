using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IPartidaRepository : IGenericRepository<Partida>
    {
        Task<Partida?> ObtenerPorIdConBarcosYAtaquesAsync(int id);
        Task<List<Partida>> ObtenerActivasPorUsuarioAsync(int usuarioId);
        Task<List<Partida>> ObtenerHistorialPorUsuarioAsync(int usuarioId);
        Task<bool> ExistePartidaActivaEntreUsuariosAsync(int usuario1Id, int usuario2Id);
        Task<List<Partida>> ObtenerEnCursoParaValidarAbandonoAsync();
    }
}