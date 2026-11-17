using MicroServicioVencimientos;
using MicroServicioVencimientos.Repository;
using MicroServicioVencimientos.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient<IAuthClient, AuthClient>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<TipoVencimientoRepository>();
builder.Services.AddScoped<ITipoVencimientoService, TipoVencimientoService>();
builder.Services.AddScoped<VencimientoRepository>();
builder.Services.AddScoped<IVencimientoService, VencimientoService>();
builder.Services.AddScoped<AlertaRepository>();
builder.Services.AddScoped<IAlertaService, AlertaService>();

var app = builder.Build();

app.UseCors();
app.MapVencimientoEndpoints();

app.Run();
