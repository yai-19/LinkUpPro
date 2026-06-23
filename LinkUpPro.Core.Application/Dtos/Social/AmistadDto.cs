using LinkUpPro.Core.Domain.Common.Enums.Social;

namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class AmistadDto
    {
        public int Id { get; set; }
        public EstadoAmistad Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaEliminacion { get; set; }
        public required string UsuarioUnoId { get; set; } 
        public required string UsuarioDosId { get; set; } 
    }
}
