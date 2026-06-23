using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Application.Dtos.Social
{
    public class ReaccionDto
    {
        public int Id { get; set; }
        public TipoReaccion TipoReaccion { get; set; }
        public int PublicacionId { get; set; }
        public required string UsuarioId { get; set; } 
    }
}
