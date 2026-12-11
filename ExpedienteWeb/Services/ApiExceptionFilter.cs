using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ExpedienteWeb.Services;

public class ApiExceptionFilter : IAsyncExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _log;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> log) => _log = log;

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        switch (context.Exception)
        {
            // Token vencido: se cierra la sesión y se vuelve al login.
            case NoAutorizadoApiException:
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                context.Result = new RedirectToPageResult("/Account/Login", new { vencida = true });
                break;

            case ServicioNoDisponibleException ex:
                _log.LogWarning(ex, "Servicio no disponible: {Servicio}", ex.Servicio);
                context.Result = new RedirectToPageResult("/Error", new { tipo = "servicio" });
                break;

            case ApiException ex:
                _log.LogError(ex, "Error de API ({Estado})", ex.Estado);
                context.Result = new RedirectToPageResult("/Error", new { tipo = "api", codigo = (int)ex.Estado });
                break;

            default:
                return;
        }

        context.ExceptionHandled = true;
    }
}
