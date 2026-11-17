namespace MicroServicioMantenimiento;

public static class EndpointHelper
{
    public static IEndpointRouteBuilder MapMantenimientoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapTallerApiEndpoints();
        app.MapPlanMantenimientoApiEndpoints();
        app.MapMantenimientoApiEndpoints();
        app.MapRepuestoApiEndpoints();
        app.MapAccidenteApiEndpoints();
        return app;
    }
}
