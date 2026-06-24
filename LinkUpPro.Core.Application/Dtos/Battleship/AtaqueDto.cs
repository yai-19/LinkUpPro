using System;

namespace LinkUpPro.Core.Application.Dtos.Battleship
{
    public class AtaqueDto
    {
        public int Id { get; set; }

        public int PartidaId { get; set; }

        public int NumeroJugadorAtacante { get; set; }

        public int Fila { get; set; }
        public int Columna { get; set; }

        public string Resultado { get; set; } = string.Empty;

        public DateTime FechaHora { get; set; }
    }
}