using MicroServicioConductores.Entities;
using MicroServicioConductores.Services;

namespace MicroServicioConductores;

public static class LicenciaEndpoints
{
    public static void MapLicenciaApiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/licencias").RequireToken();

        group.MapGet("/", async (ILicenciaService service) =>
            Results.Ok(await service.GetAllAsync()));

        group.MapGet("/{id}", async (string id, ILicenciaService service) =>
        {
            var item = await service.GetByIdAsync(id);
            return item is not null ? Results.Ok(item) : Results.NotFound();
        });

        group.MapPost("/", async (Licencia licencia, ILicenciaService service) =>
        {
            await service.CreateAsync(licencia);
            return Results.Created($"/api/licencias/{licencia.Id}", licencia);
        });

        group.MapPut("/{id}", async (string id, Licencia licencia, ILicenciaService service) =>
        {
            licencia.Id = id;
            var updated = await service.UpdateAsync(licencia);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id}", async (string id, ILicenciaService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }
}
