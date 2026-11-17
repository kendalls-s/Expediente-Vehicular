namespace MicroServicioVencimientos;

public static class EndpointHelper
{
    public static IEndpointRouteBuilder MapVencimientoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapTipoVencimientoApiEndpoints();
        app.MapVencimientoApiEndpoints();
        app.MapAlertaApiEndpoints();
        return app;
    }
}
