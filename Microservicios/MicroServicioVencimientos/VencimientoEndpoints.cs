using MicroServicioVencimientos.Entities;
using MicroServicioVencimientos.Services;

namespace MicroServicioVencimientos;

public static class VencimientoEndpoints
{
    public static void MapVencimientoApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/vencimientos").RequireToken();

        group.MapGet("/", async (IVencimientoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IVencimientoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Vencimiento vencimiento, IVencimientoService service) =>
        {
            var id = await service.CreateAsync(vencimiento);
            vencimiento.Id = id;
            return Results.Created($"/api/vencimientos/{id}", vencimiento);
        });

        group.MapPut("/{id:int}", async (int id, Vencimiento vencimiento, IVencimientoService service) =>
        {
            vencimiento.Id = id;
            var updated = await service.UpdateAsync(vencimiento);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IVencimientoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
