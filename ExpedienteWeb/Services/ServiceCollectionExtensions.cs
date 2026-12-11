namespace ExpedienteWeb.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiClients(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        var urls = config.GetSection("Services").Get<ServiciosOptions>()
            ?? throw new InvalidOperationException("Falta la sección \"Services\" en appsettings.json.");
        var timeout = TimeSpan.FromSeconds(config.GetValue("Api:TimeoutSegundos", 15));

        services.AddTransient<BearerTokenHandler>();

        Registrar<AuthApiClient>(services, urls.Auth, "Auth", timeout, env);
        Registrar<UsuariosApiClient>(services, urls.Usuarios, "Usuarios", timeout, env);
        Registrar<VehiculosApiClient>(services, urls.Vehiculos, "Vehiculos", timeout, env);
        Registrar<ConductoresApiClient>(services, urls.Conductores, "Conductores", timeout, env);
        Registrar<BitacorasApiClient>(services, urls.Bitacoras, "Bitacoras", timeout, env);
        Registrar<MantenimientoApiClient>(services, urls.Mantenimiento, "Mantenimiento", timeout, env);
        Registrar<VencimientosApiClient>(services, urls.Vencimientos, "Vencimientos", timeout, env);
        Registrar<PermisosApiClient>(services, urls.Permisos, "Permisos", timeout, env);

        services.AddHttpClient("diagnostico", c => c.Timeout = TimeSpan.FromSeconds(4))
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });
        return services;
    }

    private static void Registrar<T>(IServiceCollection services, string url, string nombre, TimeSpan timeout, IHostEnvironment env) where T : class
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new InvalidOperationException($"Falta la dirección de \"{nombre}\" en appsettings.json (Services:{nombre}).");

        if (!env.IsDevelopment() && !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"La dirección de \"{nombre}\" debe usar HTTPS en producción.");

        services.AddHttpClient<T>(c =>
        {
            c.BaseAddress = new Uri(url.TrimEnd('/') + "/");
            c.Timeout = timeout;
        })
        .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false })
        .AddHttpMessageHandler<BearerTokenHandler>();
    }
}
