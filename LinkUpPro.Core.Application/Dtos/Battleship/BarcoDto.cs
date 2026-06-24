namespace LinkUpPro.Core.Application.Dtos.Battleship
{
    public class BarcoDto
    {
        public int Id { get; set; }

        public int PartidaId { get; set; }

        public int NumeroJugador { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public int Tamano { get; set; }

        public bool Posicionado { get; set; }
    }
}