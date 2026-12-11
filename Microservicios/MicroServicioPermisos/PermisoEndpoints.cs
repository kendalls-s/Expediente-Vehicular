using MicroServicioPermisos.Services;

namespace MicroServicioPermisos;

public static class PermisoEndpoints
{
    public static void MapPermisoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/permisos").RequireToken();

        // Pantallas asignadas a un usuario. Lista vacía = sin personalizar (aplican los permisos de su rol).
        group.MapGet("/{usuarioId:int}", async (int usuarioId, IPermisoService service) =>
            Results.Ok(await service.GetByUsuarioAsync(usuarioId)));

        // Reemplaza las pantallas del usuario. Una lista vacía restablece los permisos por rol.
        group.MapPut("/{usuarioId:int}", async (int usuarioId, List<string>? pantallas, IPermisoService service) =>
            await service.ReplaceAsync(usuarioId, pantallas)
                ? Results.NoContent()
                : Results.BadRequest("Nombre de pantalla no válido."));
    }
}
