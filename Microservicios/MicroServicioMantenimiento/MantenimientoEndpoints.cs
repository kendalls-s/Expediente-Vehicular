using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Services;

namespace MicroServicioMantenimiento;

public static class MantenimientoEndpoints
{
    public static void MapMantenimientoApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/mantenimientos").RequireToken();

        group.MapGet("/", async (IMantenimientoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IMantenimientoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Mantenimiento mantenimiento, IMantenimientoService service) =>
        {
            var id = await service.CreateAsync(mantenimiento);
            mantenimiento.Id = id;
            return Results.Created($"/api/mantenimientos/{id}", mantenimiento);
        });

        group.MapPut("/{id:int}", async (int id, Mantenimiento mantenimiento, IMantenimientoService service) =>
        {
            mantenimiento.Id = id;
            var updated = await service.UpdateAsync(mantenimiento);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IMantenimientoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
