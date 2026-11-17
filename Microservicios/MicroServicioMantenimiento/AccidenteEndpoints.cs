using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Services;

namespace MicroServicioMantenimiento;

public static class AccidenteEndpoints
{
    public static void MapAccidenteApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/accidentes").RequireToken();

        group.MapGet("/", async (IAccidenteService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IAccidenteService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Accidente accidente, IAccidenteService service) =>
        {
            var id = await service.CreateAsync(accidente);
            accidente.Id = id;
            return Results.Created($"/api/accidentes/{id}", accidente);
        });

        group.MapPut("/{id:int}", async (int id, Accidente accidente, IAccidenteService service) =>
        {
            accidente.Id = id;
            var updated = await service.UpdateAsync(accidente);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IAccidenteService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
