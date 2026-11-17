using MicroServicioUsuarios.Entities;
using MicroServicioUsuarios.Services;

namespace MicroServicioUsuarios;

public static class CredencialesEndpoints
{
    // Único endpoint de este microservicio que NO pide token.
    // Lo llama MicroServicioAuth en el login para verificar correo y contraseña.
    public static void MapCredencialesApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/usuarios/verificar", async (Credenciales credenciales, IUsuarioService service) =>
        {
            var usuario = await service.VerificarCredencialesAsync(credenciales.Correo, credenciales.Password);
            return usuario is not null ? Results.Ok(usuario) : Results.Unauthorized();
        });
    }
}
