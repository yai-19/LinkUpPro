using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IBarcoRepository : IGenericRepository<Barco>
    {
        Task<List<Barco>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugador);
        Task<List<Barco>> ObtenerNoPosicionadosAsync(int partidaId, int numeroJugador);
    }
}