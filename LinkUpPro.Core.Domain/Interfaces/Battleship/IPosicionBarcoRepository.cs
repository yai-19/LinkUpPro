using System.Collections.Generic;
using System.Threading.Tasks;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IPosicionBarcoRepository
    {
        Task<List<PosicionBarco>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugador);
        Task AgregarRangoAsync(IEnumerable<PosicionBarco> posiciones);
        Task ActualizarAsync(PosicionBarco posicion);
    }
}