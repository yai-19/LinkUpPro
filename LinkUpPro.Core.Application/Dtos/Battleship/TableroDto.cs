using System.Collections.Generic;

namespace LinkUpPro.Core.Application.Dtos.Battleship
{
    public class TableroDto
    {
        public const int Filas = 12;
        public const int Columnas = 12;

        public int PartidaId { get; set; }

        public List<CeldaTableroDto> Celdas { get; set; } = new List<CeldaTableroDto>();

        public string? MensajeEstado { get; set; }

        public bool PermiteInteraccion { get; set; }

    }
}