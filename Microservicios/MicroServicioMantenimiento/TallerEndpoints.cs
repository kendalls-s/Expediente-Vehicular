using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Services;

namespace MicroServicioMantenimiento;

public static class TallerEndpoints
{
    public static void MapTallerApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/talleres").RequireToken();

        group.MapGet("/", async (ITallerService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, ITallerService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Taller taller, ITallerService service) =>
        {
            var id = await service.CreateAsync(taller);
            taller.Id = id;
            return Results.Created($"/api/talleres/{id}", taller);
        });

        group.MapPut("/{id:int}", async (int id, Taller taller, ITallerService service) =>
        {
            taller.Id = id;
            var updated = await service.UpdateAsync(taller);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, ITallerService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
