using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Settings;
using LinkUpPro.Infrastructure.Shared.Services;

namespace LinkUpPro.Infrastructure.Shared
{
    public static class ServicesRegistration
    {
        public static void AddSharedInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<EmailSettings>(config.GetSection("EmailSettings"));
            services.AddScoped<IEmailService, EmailService>();
        }
    }
}
