namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class AtaqueViewModel
    {
        public int PartidaId { get; set; }
        public TableroViewModel TableroAtaque { get; set; } = null!;
        public string NombreUsuarioOponente { get; set; } = string.Empty;
    }
}
