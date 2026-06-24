namespace LinkUpPro.Core.Application.Dtos.Battleship
{
    public class CeldaTableroDto
    {
        public int Fila { get; set; }
        public int Columna { get; set; }

        public bool TieneBarco { get; set; }
        public bool FueAtacada { get; set; }
        public bool AtaqueAcertado { get; set; }
    }
}