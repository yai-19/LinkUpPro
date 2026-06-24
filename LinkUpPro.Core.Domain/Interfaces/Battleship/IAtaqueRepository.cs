using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IAtaqueRepository : IGenericRepository<Ataque>
    {
        Task<List<Ataque>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugadorAtacante);
        Task<bool> ExisteAtaqueEnCeldaAsync(int partidaId, int numeroJugadorAtacante, int fila, int columna);
    }
}