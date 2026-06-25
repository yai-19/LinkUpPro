namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class PosicionarBarcoViewModel
    {
        public int PartidaId { get; set; }
        public int BarcoId { get; set; }
        public string TipoBarco { get; set; } = null!;
        public int TamanoBarco { get; set; }
        public TableroViewModel Tablero { get; set; } = null!;
    }
}
