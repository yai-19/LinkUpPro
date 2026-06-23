namespace LinkUpPro.Core.Domain.Entities.Battleship
{
    public class PosicionBarco
    {
        public int Id { get; set; }

        public int BarcoId { get; set; }
        public Barco Barco { get; set; } = null!;

        public int Fila { get; set; }
        public int Columna { get; set; }

        public bool Impactada { get; set; } = false;
    }
}