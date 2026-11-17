namespace MicroServicioConductores;

public static class EndpointHelper
{
    public static IEndpointRouteBuilder MapConductorEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapConductorApiEndpoints();
        app.MapLicenciaApiEndpoints();
        return app;
    }
}
