using MicroServicioUsuarios.Entities;
using MicroServicioUsuarios.Services;

namespace MicroServicioUsuarios;

public static class RolEndpoints
{
    public static void MapRolApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/roles").RequireToken();

        group.MapGet("/", async (IRolService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IRolService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Rol rol, IRolService service) =>
        {
            var id = await service.CreateAsync(rol);
            rol.Id = id;
            return Results.Created($"/api/roles/{id}", rol);
        });

        group.MapPut("/{id:int}", async (int id, Rol rol, IRolService service) =>
        {
            rol.Id = id;
            var updated = await service.UpdateAsync(rol);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IRolService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
