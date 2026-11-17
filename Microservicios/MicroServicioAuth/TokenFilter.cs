using MicroServicioAuth.Services;

namespace MicroServicioAuth;

public static class TokenFilter
{
    // Auth no se llama a sí mismo por HTTP: valida el token directamente con su propio servicio.
    public static TBuilder RequireToken<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
    {
        return builder.AddEndpointFilter(async (context, next) =>
        {
            var token = ObtenerToken(context.HttpContext);
            var auth = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
            if (await auth.ValidarTokenAsync(token) is null)
                return Results.Unauthorized();

            return await next(context);
        });
    }

    public static string ObtenerToken(HttpContext context)
    {
        var header = context.Request.Headers.Authorization.ToString();
        const string prefijo = "Bearer ";
        return header.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase)
            ? header[prefijo.Length..].Trim()
            : string.Empty;
    }
}
