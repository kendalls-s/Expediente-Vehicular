using MicroServicioMantenimiento.Services;

namespace MicroServicioMantenimiento;

public static class TokenFilter
{
    // Exige un token válido (Authorization: Bearer ...).
    // La validación no vive aquí: se le pregunta a MicroServicioAuth.
    public static TBuilder RequireToken<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
    {
        return builder.AddEndpointFilter(async (context, next) =>
        {
            var token = ObtenerToken(context.HttpContext);
            if (string.IsNullOrWhiteSpace(token))
                return Results.Unauthorized();

            var auth = context.HttpContext.RequestServices.GetRequiredService<IAuthClient>();
            try
            {
                if (!await auth.ValidarTokenAsync(token))
                    return Results.Unauthorized();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                Console.WriteLine($"No se pudo contactar a MicroServicioAuth: {ex.Message}");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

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
