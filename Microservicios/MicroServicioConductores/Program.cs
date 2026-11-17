using MicroServicioConductores;
using MicroServicioConductores.Repository;
using MicroServicioConductores.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient<IAuthClient, AuthClient>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<ConductorRepository>();
builder.Services.AddScoped<IConductorService, ConductorService>();
builder.Services.AddScoped<LicenciaRepository>();
builder.Services.AddScoped<ILicenciaService, LicenciaService>();

var app = builder.Build();

app.UseCors();
app.MapConductorEndpoints();

app.Run();
