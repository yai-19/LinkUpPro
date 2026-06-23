using System.Collections.Generic;
using System.Threading.Tasks;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IPartidaRepository
    {
        Task<Partida?> ObtenerPorIdAsync(int id);
        Task<Partida?> ObtenerPorIdConBarcosYAtaquesAsync(int id);
        Task<List<Partida>> ObtenerActivasPorUsuarioAsync(int usuarioId);
        Task<List<Partida>> ObtenerHistorialPorUsuarioAsync(int usuarioId);
        Task<bool> ExistePartidaActivaEntreUsuariosAsync(int usuario1Id, int usuario2Id);
        Task AgregarAsync(Partida partida);
        Task ActualizarAsync(Partida partida);
        Task<List<Partida>> ObtenerEnCursoParaValidarAbandonoAsync();
    }
}