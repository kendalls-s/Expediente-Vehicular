using ExpedienteWeb.Navegacion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpedienteWeb.Security;

public class PantallaFilter : IAsyncPageFilter
{
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context) => Task.CompletedTask;

    public Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var usuario = context.HttpContext.User;
        var clave = Pantallas.DePagina((context.ActionDescriptor as PageActionDescriptor)?.ViewEnginePath);

        if (usuario.Identity?.IsAuthenticated == true && clave is not null && !Pantallas.Tiene(usuario, clave))
        {
            var destino = clave == Pantallas.Tablero ? MenuApp.PrimeraDisponible(usuario) : null;
            context.Result = new RedirectToPageResult(destino ?? "/Account/AccesoDenegado");
            return Task.CompletedTask;
        }

        return next();
    }
}
