using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;

namespace LinkUpPro.Core.Application.Interfaces.Battleship
{
    public interface IPosicionamientoService
    {
        List<(int Fila, int Columna)> CalcularCeldas(Barco barco, int filaInicial, int columnaInicial, DireccionBarco direccion);

        void ValidarLimitesTablero(List<(int Fila, int Columna)> celdas);

        void ValidarSuperposicion(List<(int Fila, int Columna)> celdas, IEnumerable<PosicionBarco> posicionesExistentes);

        void PosicionarBarco(Barco barco, int filaInicial, int columnaInicial, DireccionBarco direccion, IEnumerable<PosicionBarco> posicionesExistentes);

        bool JugadorTerminoPosicionamiento(IEnumerable<Barco> barcosDelJugador);
    }
}