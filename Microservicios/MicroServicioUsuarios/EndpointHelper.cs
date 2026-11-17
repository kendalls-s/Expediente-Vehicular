namespace MicroServicioUsuarios;

public static class EndpointHelper
{
    public static IEndpointRouteBuilder MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapRolApiEndpoints();
        app.MapUsuarioApiEndpoints();
        app.MapCredencialesApiEndpoints();
        return app;
    }
}
