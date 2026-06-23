using LinkUpPro.Core.Domain.Common.Enums.Battleship;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkUpPro.Core.Domain.Entities.Battleship
{
     public class Ataque
    {
        public int Id { get; set; }

        public int PartidaId { get; set; }
        public Partida Partida { get; set; } = null!;

        public int NumeroJugadorAtacante { get; set; }

        public int Fila { get; set; }
        public int Columna { get; set; }

        public required ResultadoAtaque Resultado { get; set; }

        public DateTime FechaHora { get; set; }
    }
}
