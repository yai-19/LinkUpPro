namespace LinkUpPro.Core.Application.ViewModels.Social
{
    public class FeedFiltroViewModel
    {
        public string? TextoBusqueda { get; set; }
        public int? TipoContenidoFiltro { get; set; } 
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; } 
        public int? EstadoEdicionFiltro { get; set; }
        public string? TextoBusquedaAmigo { get; set; }
        public int? PublicacionIdFiltro { get; set; }
    }
}
