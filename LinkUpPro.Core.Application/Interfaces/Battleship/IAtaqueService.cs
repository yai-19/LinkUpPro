using LinkUpPro.Core.Domain.Entities.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface IAtaqueService
    {
        void ValidarCeldaNoAtacada(Partida partida, int numeroJugador, int fila, int columna);

        Ataque RegistrarAtaque(Partida partida, int numeroJugador, int fila, int columna);

        bool TodosLosBarcosHundidos(Partida partida, int numeroJugador);

        bool BarcoHundido(Barco barco);
    }
}