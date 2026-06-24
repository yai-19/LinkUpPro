using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;

namespace LinkUpPro.App.Filters
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class AuditoriaSeguridadAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var metodoHttp = context.HttpContext.Request.Method;
            var esModificacion = metodoHttp == "POST" || metodoHttp == "PUT" || metodoHttp == "DELETE";

            if (esModificacion)
            {
                var tieneAntiForgery = context.ActionDescriptor.EndpointMetadata
                    .Any(m => m.GetType().Name == "ValidateAntiForgeryTokenAttribute");

                var tieneAuthorize = context.ActionDescriptor.EndpointMetadata
                    .Any(m => m.GetType().Name == "AuthorizeAttribute");

                var tieneAllowAnonymous = context.ActionDescriptor.EndpointMetadata
                    .Any(m => m.GetType().Name == "AllowAnonymousAttribute");

                if (!tieneAntiForgery)
                {
                    LogAdvertencia(context, "Acción de modificación sin [ValidateAntiForgeryToken].");
                }

                if (!tieneAuthorize && !tieneAllowAnonymous)
                {
                    LogAdvertencia(context, "Acción de modificación sin [Authorize] ni [AllowAnonymous] explícito.");
                }
            }

            base.OnActionExecuting(context);
        }

        private void LogAdvertencia(ActionExecutingContext context, string mensaje)
        {
            var logger = context.HttpContext.RequestServices
                .GetService(typeof(Microsoft.Extensions.Logging.ILogger<AuditoriaSeguridadAttribute>))
                as Microsoft.Extensions.Logging.ILogger;

            var accion = context.ActionDescriptor.DisplayName;
            logger?.LogWarning("[AuditoriaSeguridad] {Mensaje} Acción: {Accion}", mensaje, accion);
        }
    }
}