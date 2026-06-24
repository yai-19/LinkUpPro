using LinkUpPro.Core.Application.Dtos.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface ITableroService
    {
        TableroDto ConstruirTableroPosicionamiento(Partida partida, int numeroJugador);

        TableroDto ConstruirTableroAtaque(Partida partida, int numeroJugador);
    }
}