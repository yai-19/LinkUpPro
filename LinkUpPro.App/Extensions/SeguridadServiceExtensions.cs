using LinkUpPro.App.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.App.Extensions
{
    public static class SeguridadServiceExtensions
    {
        public static IServiceCollection AddAuditoriaSeguridadGlobal(this IServiceCollection services)
        {
            services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(options =>
            {
                options.Filters.Add<AuditoriaSeguridadAttribute>();
            });

            return services;
        }
    }
}