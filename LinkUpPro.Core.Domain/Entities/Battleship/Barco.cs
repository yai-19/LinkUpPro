using System.Collections.Generic;
using LinkUpPro.Core.Domain.Common.Enums.Battleship;

namespace LinkUpPro.Core.Domain.Entities.Battleship
{
    public class Barco
    {
        public int Id { get; set; }

        public int PartidaId { get; set; }
        public Partida Partida { get; set; } = null!;

        public int NumeroJugador { get; set; }

        public TipoBarco Tipo { get; set; }

        public int Tamano => (int)Tipo;

        public bool Posicionado { get; set; } = false;

        public ICollection<PosicionBarco> Posiciones { get; set; } = new List<PosicionBarco>();
    }
}