using System.ComponentModel.DataAnnotations;
using LinkUpPro.Core.Domain.Common.Enums;

namespace LinkUpPro.Core.Application.ViewModels.Social
{
    public class ReaccionViewModel
    {
        [Required]
        public int PublicacionId { get; set; }

        [Required]
        public TipoReaccion TipoReaccion { get; set; }
    }
}
