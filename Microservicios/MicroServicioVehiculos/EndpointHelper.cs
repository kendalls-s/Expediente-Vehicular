namespace MicroServicioVehiculos;

public static class EndpointHelper
{
    public static IEndpointRouteBuilder MapVehiculoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapTipoVehiculoApiEndpoints();
        app.MapVehiculoApiEndpoints();
        return app;
    }
}
