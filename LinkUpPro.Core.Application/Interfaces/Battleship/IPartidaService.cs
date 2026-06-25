using System.Collections.Generic;
using System.Threading.Tasks;
using LinkUpPro.Core.Application.Dtos.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface IPartidaService
    {
        Task<PartidaDto?> ObtenerPorIdAsync(int id, string usuarioId);
        Task<List<PartidaDto>> ObtenerActivasPorUsuarioAsync(string usuarioId);
        Task<List<PartidaDto>> ObtenerHistorialPorUsuarioAsync(string usuarioId);
        Task<bool> ExistePartidaActivaEntreUsuariosAsync(string usuario1Id, string usuario2Id);
        Task<PartidaDto> IniciarPartidaAsync(string usuarioId, string amigoId);
        Task RendirseAsync(int partidaId, string usuarioId);
        double DuracionEnHoras(PartidaDto partida);
        Task ValidarYProcesarAbandonoAsync(int partidaId);
    }
}