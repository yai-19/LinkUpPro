using LinkUpPro.Core.Application.Interfaces.Battleship;
using LinkUpPro.Core.Application.Services.Battleship;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace LinkUpPro.Core.Application
{
    public static class ServicesRegistration
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
            #region Services IOC
            services.AddScoped<IPosicionamientoService, PosicionamientoService>();
            services.AddScoped<ITurnoService, TurnoService>();
            services.AddScoped<IAtaqueService, AtaqueService>();
            services.AddScoped<IPartidaService, PartidaService>();
            services.AddScoped<LinkUpPro.Core.Application.Interfaces.ISolicitudAmistadService, LinkUpPro.Core.Application.Services.SolicitudAmistadService>();

            #endregion


            #region AutoMapper
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
            #endregion
        }
    }
}
