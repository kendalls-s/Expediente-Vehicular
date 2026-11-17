using MicroServicioVehiculos.Entities;
using MicroServicioVehiculos.Services;

namespace MicroServicioVehiculos;

public static class VehiculoEndpoints
{
    public static void MapVehiculoApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/vehiculos").RequireToken();

        group.MapGet("/", async (IVehiculoService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IVehiculoService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Vehiculo vehiculo, IVehiculoService service) =>
        {
            var id = await service.CreateAsync(vehiculo);
            vehiculo.Id = id;
            return Results.Created($"/api/vehiculos/{id}", vehiculo);
        });

        group.MapPut("/{id:int}", async (int id, Vehiculo vehiculo, IVehiculoService service) =>
        {
            vehiculo.Id = id;
            var updated = await service.UpdateAsync(vehiculo);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IVehiculoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
