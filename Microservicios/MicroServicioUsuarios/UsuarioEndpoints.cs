using MicroServicioUsuarios.Entities;
using MicroServicioUsuarios.Services;

namespace MicroServicioUsuarios;

public static class UsuarioEndpoints
{
    public static void MapUsuarioApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/usuarios").RequireToken();

        group.MapGet("/", async (IUsuarioService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IUsuarioService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Usuario usuario, IUsuarioService service) =>
        {
            var id = await service.CreateAsync(usuario);
            usuario.Id = id;
            usuario.PasswordHash = string.Empty; // no se devuelve el hash
            return Results.Created($"/api/usuarios/{id}", usuario);
        });

        group.MapPut("/{id:int}", async (int id, Usuario usuario, IUsuarioService service) =>
        {
            usuario.Id = id;
            var updated = await service.UpdateAsync(usuario);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IUsuarioService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
