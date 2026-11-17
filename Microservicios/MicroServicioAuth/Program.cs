using MicroServicioAuth;
using MicroServicioAuth.Repository;
using MicroServicioAuth.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
              .AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddHttpClient<IUsuariosClient, UsuariosClient>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<SesionRepository>();
builder.Services.AddScoped<ISesionService, SesionService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

app.UseCors();
app.MapAuthEndpoints();

app.Run();
