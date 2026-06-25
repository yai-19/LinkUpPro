using System.Collections.Generic;
using System.Threading.Tasks;
using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface IPosicionamientoService
    {
        Task PosicionarBarcoAsync(int partidaId, int barcoId, int filaInicial, int columnaInicial, DireccionBarco direccion, string usuarioId);
        Task<List<BarcoDto>> ObtenerNoPosicionadosAsync(int partidaId, int numeroJugador);
        Task<BarcoDto> ObtenerBarcoPorIdAsync(int barcoId);
    }
}