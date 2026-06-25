using System.Threading.Tasks;
using LinkUpPro.Core.Application.Dtos.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface ITableroService
    {
        Task<TableroDto> ConstruirTableroPosicionamientoAsync(int partidaId, string usuarioId);
        Task<TableroDto> ConstruirTableroAtaqueAsync(int partidaId, string usuarioId);
    }
}