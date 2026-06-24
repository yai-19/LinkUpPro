using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IPosicionBarcoRepository : IGenericRepository<PosicionBarco>
    {
        Task<List<PosicionBarco>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugador);
    }
}