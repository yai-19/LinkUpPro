using LinkUpPro.Application.Interfaces;
using LinkUpPro.Core.Application.Dtos.Social;

namespace LinkUpPro.Core.Application.Interfaces.Social
{
    public interface IAmistadService : IGenericService<AmistadDto>
    {
        Task<List<string>> ObtenerIdsAmigosActivosAsync(string usuarioId);
        Task<List<string>> CalcularAmigosEnComunAsync(string usuarioId1, string usuarioId2);
        Task<bool> ExisteAmistadActivaAsync(string usuarioId1, string usuarioId2);
        Task<AmistadDto?> ObtenerAmistadAsync(string usuarioId1, string usuarioId2);
        Task<List<AmigoResumenDto>> ObtenerAmigosConDatosAsync(string usuarioId, string? busqueda = null);
    }
}