using MicroServicioVehiculos.Entities;
using MicroServicioVehiculos.Services;

namespace MicroServicioVehiculos;

public static class TipoVehiculoEndpoints
{
    public static void MapTipoVehiculoApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tipos-vehiculo").RequireToken();

        group.MapGet("/", async (ITipoVehiculoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, ITipoVehiculoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (TipoVehiculo tipoVehiculo, ITipoVehiculoService service) =>
        {
            var id = await service.CreateAsync(tipoVehiculo);
            tipoVehiculo.Id = id;
            return Results.Created($"/api/tipos-vehiculo/{id}", tipoVehiculo);
        });

        group.MapPut("/{id:int}", async (int id, TipoVehiculo tipoVehiculo, ITipoVehiculoService service) =>
        {
            tipoVehiculo.Id = id;
            var updated = await service.UpdateAsync(tipoVehiculo);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, ITipoVehiculoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
