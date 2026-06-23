using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface IPartidaService
    {
        void Rendirse(Partida partida, int numeroJugador);

        double DuracionEnHoras(Partida partida);

        int IdDelOtroJugador(Partida partida, int numeroJugador);
    }
}