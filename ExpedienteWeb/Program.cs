using System.Threading.RateLimiting;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.MaxRequestBodySize = 12 * 1024 * 1024;
});
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 12 * 1024 * 1024);

builder.Services.AddRazorPages()
    .AddMvcOptions(options =>
    {
        options.Filters.Add<ApiExceptionFilter>();
        options.Filters.Add<PantallaFilter>();
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        options.MaxModelBindingCollectionSize = 100;
    });

builder.Services.Configure<ServiciosOptions>(builder.Configuration.GetSection("Services"));
builder.Services.AddHttpContextAccessor();
builder.Services.AddApiClients(builder.Configuration, builder.Environment);

// Las llaves que cifran la cookie (y el JWT dentro de ella) viven fuera de wwwroot y deben respaldarse.
builder.Services.AddDataProtection()
    .SetApplicationName("ExpedienteWeb")
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys")));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccesoDenegado";
        options.Cookie.Name = "__Host-Expediente.Sesion";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        // Lax para poder abrir una ficha desde su QR.
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Path = "/";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
        options.SlidingExpiration = false;
    });
builder.Services.AddAuthorization(Policies.Registrar);

builder.Services.AddAntiforgery(o =>
{
    o.Cookie.Name = "__Host-Expediente.Antiforgery";
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.Path = "/";
});

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ArchivoService>();
builder.Services.AddSingleton<IntentosLogin>();
builder.Services.AddScoped<AlertasService>();
builder.Services.AddScoped<ReporteService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    // Sin scripts ni estilos en línea: todo el JS y CSS son archivos propios.
    h["Content-Security-Policy"] =
        "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; font-src 'self'; " +
        "connect-src 'self'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "DENY";
    h["Referrer-Policy"] = "no-referrer";
    h["Permissions-Policy"] = "camera=(self), microphone=(), geolocation=(), payment=()";
    h["Cross-Origin-Opener-Policy"] = "same-origin";
    h["Cross-Origin-Resource-Policy"] = "same-origin";

    if (!ctx.Request.Path.StartsWithSegments("/lib") && !ctx.Request.Path.StartsWithSegments("/css")
        && !ctx.Request.Path.StartsWithSegments("/js") && !ctx.Request.Path.StartsWithSegments("/img"))
    {
        // Nada con datos de la sesión queda en la caché del navegador.
        h["Cache-Control"] = "no-store";
        h["Pragma"] = "no-cache";
    }
    await next();
});

app.UseStatusCodePagesWithReExecute("/Error", "?codigo={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

// Fotos y documentos: sesión y pantalla de la carpeta (las licencias son datos personales).
app.MapGet("/archivos/{carpeta}/{nombre}", (string carpeta, string nombre, HttpContext ctx, ArchivoService archivos) =>
{
    if (!ArchivoService.Carpetas.TryGetValue(carpeta, out var pantalla) || !Pantallas.Tiene(ctx.User, pantalla))
        return Results.NotFound();
    if (archivos.Abrir(carpeta, nombre) is not { } ruta)
        return Results.NotFound();

    ctx.Response.Headers["Content-Security-Policy"] = "default-src 'none'; sandbox";
    ctx.Response.Headers["Cache-Control"] = "private, no-store";
    return Results.File(ruta, ArchivoService.TipoContenido(nombre));
});

// El host está restringido por AllowedHosts (appsettings.json).
app.MapGet("/qr/{id:int}", (int id, HttpContext ctx) =>
    Results.File(QrService.Png($"{ctx.Request.Scheme}://{ctx.Request.Host}/Vehiculos/Ficha/{id}"), "image/png"));

app.Run();
