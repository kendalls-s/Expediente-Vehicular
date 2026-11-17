using MicroServicioBitacoras;
using MicroServicioBitacoras.Repository;
using MicroServicioBitacoras.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient<IAuthClient, AuthClient>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<BitacoraRepository>();
builder.Services.AddScoped<IBitacoraService, BitacoraService>();

var app = builder.Build();

app.UseCors();
app.MapBitacoraEndpoints();

app.Run();
