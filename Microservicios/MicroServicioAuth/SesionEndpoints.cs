using MicroServicioAuth.Entities;
using MicroServicioAuth.Services;

namespace MicroServicioAuth;

public static class SesionEndpoints
{
    public static void MapSesionApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/sesiones").RequireToken();

        group.MapGet("/", async (ISesionService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, ISesionService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Sesion sesion, ISesionService service) =>
        {
            var id = await service.CreateAsync(sesion);
            sesion.Id = id;
            return Results.Created($"/api/sesiones/{id}", sesion);
        });

        group.MapPut("/{id:int}", async (int id, Sesion sesion, ISesionService service) =>
        {
            sesion.Id = id;
            var updated = await service.UpdateAsync(sesion);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, ISesionService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
