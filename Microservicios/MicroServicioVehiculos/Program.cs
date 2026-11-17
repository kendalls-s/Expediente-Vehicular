using MicroServicioVehiculos;
using MicroServicioVehiculos.Repository;
using MicroServicioVehiculos.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient<IAuthClient, AuthClient>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<TipoVehiculoRepository>();
builder.Services.AddScoped<ITipoVehiculoService, TipoVehiculoService>();
builder.Services.AddScoped<VehiculoRepository>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();

var app = builder.Build();

app.UseCors();
app.MapVehiculoEndpoints();

app.Run();
