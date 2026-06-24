using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.Interfaces.Security;
using LinkUpPro.Core.Domain.Settings;
using LinkUpPro.Infrastructure.Shared.Security;
using LinkUpPro.Infrastructure.Shared.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Infrastructure.Shared
{
    public static class ServicesRegistration
    {
        public static void AddSharedLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            #region Configurations
            services.Configure<EmailSettings>(config.GetSection("EmailSettings"));
            #endregion

            #region Services IOC
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            #endregion
            //waldin
            services.AddScoped<ISanitizadorInputService, SanitizadorInputService>();
        }
    }
}
