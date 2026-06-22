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
            //services.Configure<MailSettings>(config.GetSection("MailSettings"));
            #endregion

            #region Services IOC
            //services.AddScoped<IEmailService, EmailService>();
            #endregion

        }
    }
}
