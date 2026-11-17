using MicroServicioMantenimiento;
using MicroServicioMantenimiento.Repository;
using MicroServicioMantenimiento.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient<IAuthClient, AuthClient>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<TallerRepository>();
builder.Services.AddScoped<ITallerService, TallerService>();
builder.Services.AddScoped<PlanMantenimientoRepository>();
builder.Services.AddScoped<IPlanMantenimientoService, PlanMantenimientoService>();
builder.Services.AddScoped<MantenimientoRepository>();
builder.Services.AddScoped<IMantenimientoService, MantenimientoService>();
builder.Services.AddScoped<RepuestoRepository>();
builder.Services.AddScoped<IRepuestoService, RepuestoService>();
builder.Services.AddScoped<AccidenteRepository>();
builder.Services.AddScoped<IAccidenteService, AccidenteService>();

var app = builder.Build();

app.UseCors();
app.MapMantenimientoEndpoints();

app.Run();
