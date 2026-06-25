using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IPartidaRepository : IGenericRepository<Partida>
    {
        Task<Partida?> ObtenerPorIdConBarcosYAtaquesAsync(int id);
        Task<List<Partida>> ObtenerActivasPorUsuarioAsync(string usuarioId);
        Task<List<Partida>> ObtenerHistorialPorUsuarioAsync(string usuarioId);
        Task<bool> ExistePartidaActivaEntreUsuariosAsync(string usuario1Id, string usuario2Id);
        Task<List<Partida>> ObtenerEnCursoParaValidarAbandonoAsync();
    }
}