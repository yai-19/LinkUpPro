using System.Collections.Generic;
using System.Threading.Tasks;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IBarcoRepository
    {
        Task<Barco?> ObtenerPorIdAsync(int id);
        Task<List<Barco>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugador);
        Task<List<Barco>> ObtenerNoPosicionadosAsync(int partidaId, int numeroJugador);
        Task ActualizarAsync(Barco barco);
        Task AgregarRangoAsync(IEnumerable<Barco> barcos);
    }
}