using MicroServicioConductores.Entities;
using MicroServicioConductores.Services;

namespace MicroServicioConductores;

public static class ConductorEndpoints
{
    public static void MapConductorApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/conductores").RequireToken();

        group.MapGet("/", async (IConductorService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IConductorService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Conductor conductor, IConductorService service) =>
        {
            await service.CreateAsync(conductor);
            return Results.Created($"/api/conductores/{conductor.Cedula}", conductor);
        });

        group.MapPut("/{id:int}", async (int id, Conductor conductor, IConductorService service) =>
        {
            conductor.Cedula = id;
            var updated = await service.UpdateAsync(conductor);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IConductorService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
