using System.Collections.Generic;
using System.Threading.Tasks;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Domain.Interfaces.Battleship
{
    public interface IAtaqueRepository
    {
        Task<List<Ataque>> ObtenerPorPartidaYJugadorAsync(int partidaId, int numeroJugadorAtacante);
        Task AgregarAsync(Ataque ataque);
        Task<bool> ExisteAtaqueEnCeldaAsync(int partidaId, int numeroJugadorAtacante, int fila, int columna);
    }
}