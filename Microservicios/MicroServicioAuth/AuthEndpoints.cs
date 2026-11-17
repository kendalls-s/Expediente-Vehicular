using MicroServicioAuth.Entities;
using MicroServicioAuth.Services;

namespace MicroServicioAuth;

public static class AuthEndpoints
{
    public static void MapAuthApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        // Sin token: aquí es donde se obtiene.
        // Auth le pregunta a MicroServicioUsuarios si el correo y la contraseña son correctos.
        group.MapPost("/login", async (LoginRequest request, IAuthService service) =>
        {
            try
            {
                var response = await service.LoginAsync(request);
                return response is not null ? Results.Ok(response) : Results.Unauthorized();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                Console.WriteLine($"No se pudo contactar a MicroServicioUsuarios: {ex.Message}");
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        });

        // Lo llaman los demás microservicios para validar el token (Authorization: Bearer ...)
        group.MapGet("/validar", async (HttpContext context, IAuthService service) =>
        {
            var usuario = await service.ValidarTokenAsync(TokenFilter.ObtenerToken(context));
            return usuario is not null ? Results.Ok(usuario) : Results.Unauthorized();
        });
    }
}
