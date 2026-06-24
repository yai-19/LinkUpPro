using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LinkUpPro.Infrastructure.Identity.Contexts;
using LinkUpPro.Infrastructure.Identity.Service;
using LinkUpPro.Core.Application.Interfaces;

namespace LinkUpPro.Infrastructure.Identity
{
    public static class ServiceRegistration
    {
        public static void AddIdentityLayerIocForWebApp(this IServiceCollection services, IConfiguration config)
        {
            #region DbContext
            if (config.GetValue<bool>("UseInMemoryDatabase"))
            {
                services.AddDbContext<IdentityContext>(opt => opt.UseInMemoryDatabase("LinkUpProIdentity"));
            }
            else
            {
                services.AddDbContext<IdentityContext>(opt =>
                    opt.UseSqlServer(config.GetConnectionString("DefaultConnection"),
                    m => m.MigrationsAssembly(typeof(IdentityContext).Assembly.FullName)));
            }
            #endregion

            #region Opciones de Identity (Requisitos del doc funcional)
            services.Configure<IdentityOptions>(opt =>
            {
                // Reglas de contraseña — Doc pág. 93
                opt.Password.RequiredLength = 8;
                opt.Password.RequireDigit = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireNonAlphanumeric = true;

                // Bloqueo temporal — Doc pág. 5: 5 intentos → 15 minutos
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                opt.Lockout.MaxFailedAccessAttempts = 5;
                opt.Lockout.AllowedForNewUsers = true;

                // Email único
                opt.User.RequireUniqueEmail = true;
            });
            #endregion

            #region Identity Core (sin roles — no se requieren en el doc funcional)
            services.AddIdentityCore<AppUser>()
                    .AddSignInManager()
                    .AddEntityFrameworkStores<IdentityContext>()
                    .AddClaimsPrincipalFactory<CustomUserClaimsPrincipalFactory>()
                    .AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider);
            #endregion

            #region Tokens — 1 hora de vigencia
            services.Configure<DataProtectionTokenProviderOptions>(opt =>
            {
                opt.TokenLifespan = TimeSpan.FromHours(1);
            });

            services.Configure<SecurityStampValidatorOptions>(opt =>
            {
                opt.ValidationInterval = TimeSpan.Zero; // Invalida sesiones inmediatamente al cambiar contraseña
            });
            #endregion

            #region Autenticación con Cookies — Doc pág. 7 y 8
            services.AddAuthentication(opt =>
            {
                opt.DefaultScheme = IdentityConstants.ApplicationScheme;
                opt.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
                opt.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
            })
            .AddCookie(IdentityConstants.ApplicationScheme, opt =>
            {
                opt.LoginPath = "/Cuenta/Login";
                opt.AccessDeniedPath = "/Cuenta/AccesoDenegado";

                // Doc pág. 7: 30 min de inactividad sin "Mantener sesión"
                opt.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                opt.SlidingExpiration = true; // Cada acción renueva el tiempo

                // Doc pág. 8: Mensaje al redirigir por inactividad
                opt.Events.OnRedirectToLogin = ctx =>
                {
                    if (ctx.Request.Path.StartsWithSegments("/api"))
                    {
                        ctx.Response.StatusCode = 401;
                    }
                    else
                    {
                        ctx.Response.Redirect(ctx.RedirectUri);
                    }
                    return Task.CompletedTask;
                };
            });
            #endregion

            #region Servicios
            services.AddScoped<ICuentaService, CuentaService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            #endregion
        }
    }
}
