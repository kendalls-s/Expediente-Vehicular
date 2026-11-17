using MicroServicioBitacoras.Entities;
using MicroServicioBitacoras.Services;

namespace MicroServicioBitacoras;

public static class BitacoraEndpoints
{
    public static void MapBitacoraApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/bitacoras").RequireToken();

        group.MapGet("/", async (IBitacoraService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IBitacoraService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Bitacora bitacora, IBitacoraService service) =>
        {
            var id = await service.CreateAsync(bitacora);
            bitacora.Id = id;
            return Results.Created($"/api/bitacoras/{id}", bitacora);
        });

        group.MapPut("/{id:int}", async (int id, Bitacora bitacora, IBitacoraService service) =>
        {
            bitacora.Id = id;
            var updated = await service.UpdateAsync(bitacora);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IBitacoraService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
