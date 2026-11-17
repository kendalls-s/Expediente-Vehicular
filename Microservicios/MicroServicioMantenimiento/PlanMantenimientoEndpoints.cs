using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Services;

namespace MicroServicioMantenimiento;

public static class PlanMantenimientoEndpoints
{
    public static void MapPlanMantenimientoApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/planes").RequireToken();

        group.MapGet("/", async (IPlanMantenimientoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IPlanMantenimientoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (PlanMantenimiento planMantenimiento, IPlanMantenimientoService service) =>
        {
            var id = await service.CreateAsync(planMantenimiento);
            planMantenimiento.Id = id;
            return Results.Created($"/api/planes/{id}", planMantenimiento);
        });

        group.MapPut("/{id:int}", async (int id, PlanMantenimiento planMantenimiento, IPlanMantenimientoService service) =>
        {
            planMantenimiento.Id = id;
            var updated = await service.UpdateAsync(planMantenimiento);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IPlanMantenimientoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
