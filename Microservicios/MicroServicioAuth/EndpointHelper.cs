namespace MicroServicioAuth;

public static class EndpointHelper
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapSesionApiEndpoints();
        app.MapAuthApiEndpoints();
        return app;
    }
}
