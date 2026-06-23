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
            services.Configure<EmailSettings>(config.GetSection("EmailSettings"));
            services.AddScoped<IEmailService, EmailService>();
            //waldin
            services.AddScoped<ISanitizadorInputService, SanitizadorInputService>();
        }
    }
}
