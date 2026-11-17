using MicroServicioVencimientos.Entities;
using MicroServicioVencimientos.Services;

namespace MicroServicioVencimientos;

public static class AlertaEndpoints
{
    public static void MapAlertaApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/alertas").RequireToken();

        group.MapGet("/", async (IAlertaService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id:int}", async (int id, IAlertaService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Alerta alerta, IAlertaService service) =>
        {
            var id = await service.CreateAsync(alerta);
            alerta.Id = id;
            return Results.Created($"/api/alertas/{id}", alerta);
        });

        group.MapPut("/{id:int}", async (int id, Alerta alerta, IAlertaService service) =>
        {
            alerta.Id = id;
            var updated = await service.UpdateAsync(alerta);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id:int}", async (int id, IAlertaService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
