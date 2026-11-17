using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Services;

namespace MicroServicioMantenimiento;

public static class RepuestoEndpoints
{
    public static void MapRepuestoApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/repuestos").RequireToken();

        group.MapGet("/", async (IRepuestoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IRepuestoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Repuesto repuesto, IRepuestoService service) =>
        {
            var id = await service.CreateAsync(repuesto);
            repuesto.Id = id;
            return Results.Created($"/api/repuestos/{id}", repuesto);
        });

        group.MapPut("/{id:int}", async (int id, Repuesto repuesto, IRepuestoService service) =>
        {
            repuesto.Id = id;
            var updated = await service.UpdateAsync(repuesto);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IRepuestoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
