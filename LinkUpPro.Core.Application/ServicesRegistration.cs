using LinkUpPro.Core.Application.Interfaces.Social;
using LinkUpPro.Core.Application.Services.Social;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace LinkUpPro.Core.Application
{
    public static class ServicesRegistration
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
            #region Services IOC
            services.AddScoped<IAmistadService, AmistadService>();
            services.AddScoped<INotificacionService, NotificacionService>();
            services.AddScoped<IPublicacionService, PublicacionService>();
            #endregion


            #region AutoMapper
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
            #endregion
        }
    }
}
