using MicroServicioPermisos;
using MicroServicioPermisos.Repository;
using MicroServicioPermisos.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient<IAuthClient, AuthClient>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<PermisoRepository>();
builder.Services.AddScoped<IPermisoService, PermisoService>();

var app = builder.Build();

app.UseCors();
app.MapPermisoEndpoints();

app.Run();
