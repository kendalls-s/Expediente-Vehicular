namespace MicroServicioBitacoras;

public static class EndpointHelper
{
    public static IEndpointRouteBuilder MapBitacoraEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapBitacoraApiEndpoints();
        return app;
    }
}
