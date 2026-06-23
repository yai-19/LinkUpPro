using System.Collections.Generic;
using System.Linq;
using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Domain.Entities.Battleship;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using LinkUpPro.Core.Domain.Exceptions.Battleship;

namespace LinkUpPro.Core.Application.Services.Battleship
{
    public class PosicionamientoService : IPosicionamientoService
    {
        public const int TableroFilas = 12;
        public const int TableroColumnas = 12;

        public List<(int Fila, int Columna)> CalcularCeldas(Barco barco, int filaInicial, int columnaInicial, DireccionBarco direccion)
        {
            var celdas = new List<(int Fila, int Columna)>();

            for (int i = 0; i < barco.Tamano; i++)
            {
                int fila = filaInicial;
                int columna = columnaInicial;

                switch (direccion)
                {
                    case DireccionBarco.Arriba:
                        fila -= i;
                        break;
                    case DireccionBarco.Abajo:
                        fila += i;
                        break;
                    case DireccionBarco.Izquierda:
                        columna -= i;
                        break;
                    case DireccionBarco.Derecha:
                        columna += i;
                        break;
                }

                celdas.Add((fila, columna));
            }

            return celdas;
        }

        public void ValidarLimitesTablero(List<(int Fila, int Columna)> celdas)
        {
            foreach (var (fila, columna) in celdas)
            {
                if (fila < 0 || fila >= TableroFilas || columna < 0 || columna >= TableroColumnas)
                {
                    throw new PosicionInvalidaException();
                }
            }
        }

        public void ValidarSuperposicion(List<(int Fila, int Columna)> celdas, IEnumerable<PosicionBarco> posicionesExistentes)
        {
            var ocupadas = posicionesExistentes.Select(p => (p.Fila, p.Columna)).ToHashSet();

            foreach (var celda in celdas)
            {
                if (ocupadas.Contains(celda))
                {
                    throw new BarcoSuperpuestoException();
                }
            }
        }

        public void PosicionarBarco(Barco barco, int filaInicial, int columnaInicial, DireccionBarco direccion, IEnumerable<PosicionBarco> posicionesExistentes)
        {
            var celdas = CalcularCeldas(barco, filaInicial, columnaInicial, direccion);

            ValidarLimitesTablero(celdas);
            ValidarSuperposicion(celdas, posicionesExistentes);

            barco.Posiciones = celdas
                .Select(c => new PosicionBarco { Fila = c.Fila, Columna = c.Columna, BarcoId = barco.Id })
                .ToList();

            barco.Posicionado = true;
        }

        public bool JugadorTerminoPosicionamiento(IEnumerable<Barco> barcosDelJugador)
        {
            var lista = barcosDelJugador.ToList();
            return lista.Count == 5 && lista.All(b => b.Posicionado);
        }
    }
}