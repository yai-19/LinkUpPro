using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using LinkUpPro.Infrastructure.Persistence.Repositories;
using LinkUpPro.Infrastructure.Persistence.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Infrastructure.Persistence
{
    public static class ServicesRegistration
    {
        public static void AddPersistenceLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            #region contexts
            if (config.GetValue<bool>("UseInMemoryDatabase"))
            {
                services.AddDbContext<LinkUpProDbContext>(opt =>
                                              opt.UseInMemoryDatabase("LinkUpProDb"));
            }
            else
            {
                var connectionString = config.GetConnectionString("DefaultConnection");
                services.AddDbContext<LinkUpProDbContext>(
                  (serviceProvider, opt) =>
                  {
                      opt.EnableSensitiveDataLogging();
                      opt.UseSqlServer(connectionString,
                      m => m.MigrationsAssembly(typeof(LinkUpProDbContext).Assembly.FullName));
                  },
                    contextLifetime: ServiceLifetime.Scoped,
                    optionsLifetime: ServiceLifetime.Scoped
                 );
            #endregion

                #region Repositories IOC
                services.AddScoped<ISolicitudAmistadService, SolicitudAmistadService>();
               
                services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
                services.AddScoped<IPublicacionRepository, PublicacionRepository>();
                services.AddScoped<IComentarioRepository, ComentarioRepository>();
                services.AddScoped<IRespuestaRepository, RespuestaRepository>();
                services.AddScoped<IReaccionRepository, ReaccionRepository>();
                services.AddScoped<IAmistadRepository, AmistadRepository>();
                services.AddScoped<INotificacionRepository, NotificacionRepository>();
                #endregion
            }
        }
    }
}
