using MicroServicioVencimientos.Entities;
using MicroServicioVencimientos.Services;

namespace MicroServicioVencimientos;

public static class TipoVencimientoEndpoints
{
    public static void MapTipoVencimientoApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tipos-vencimiento").RequireToken();

        group.MapGet("/", async (ITipoVencimientoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, ITipoVencimientoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (TipoVencimiento tipoVencimiento, ITipoVencimientoService service) =>
        {
            var id = await service.CreateAsync(tipoVencimiento);
            tipoVencimiento.Id = id;
            return Results.Created($"/api/tipos-vencimiento/{id}", tipoVencimiento);
        });

        group.MapPut("/{id:int}", async (int id, TipoVencimiento tipoVencimiento, ITipoVencimientoService service) =>
        {
            tipoVencimiento.Id = id;
            var updated = await service.UpdateAsync(tipoVencimiento);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, ITipoVencimientoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
