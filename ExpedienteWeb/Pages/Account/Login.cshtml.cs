using System.Security.Claims;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace ExpedienteWeb.Pages.Account;

[AllowAnonymous]
[EnableRateLimiting("login")]
public class LoginModel : PageModel
{
    private readonly AuthApiClient _auth;
    private readonly UsuariosApiClient _usuarios;
    private readonly PermisosApiClient _permisos;
    private readonly IntentosLogin _intentos;
    private readonly ILogger<LoginModel> _log;

    public LoginModel(AuthApiClient auth, UsuariosApiClient usuarios, PermisosApiClient permisos, IntentosLogin intentos, ILogger<LoginModel> log)
    { _auth = auth; _usuarios = usuarios; _permisos = permisos; _intentos = intentos; _log = log; }

    [BindProperty] public string Correo { get; set; } = string.Empty;
    [BindProperty] public string Password { get; set; } = string.Empty;
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
    [BindProperty(SupportsGet = true)] public bool Vencida { get; set; }
    [BindProperty(SupportsGet = true)] public bool Cerrada { get; set; }

    public IActionResult OnGet() =>
        User.Identity?.IsAuthenticated == true ? LocalRedirect("/") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        Correo = Validacion.Limpiar(Correo, 254);
        Password ??= string.Empty;

        if (Correo.Length == 0 || Password.Length == 0 || Password.Length > 128)
        {
            ModelState.AddModelError(string.Empty, "Ingrese su correo y su contraseña.");
            return Page();
        }

        if (_intentos.Bloqueado(Correo))
        {
            _log.LogWarning("Login bloqueado por intentos fallidos: {Correo}", Correo);
            ModelState.AddModelError(string.Empty, "Demasiados intentos fallidos. Espere 15 minutos e intente de nuevo.");
            return Page();
        }

        try
        {
            var resp = await _auth.LoginAsync(Correo, Password);
            if (resp is null)
            {
                _intentos.RegistrarFallo(Correo);
                _log.LogWarning("Login fallido: {Correo}", Correo);
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
                return Page();
            }

            var roles = await _usuarios.ListarRolesConTokenAsync(resp.Token);
            var rol = roles.FirstOrDefault(r => r.Id == resp.Usuario.RolId)?.Nombre;
            if (rol is null || !Roles.Todos.Contains(rol))
            {
                _log.LogWarning("Login sin rol válido: usuario {Id}", resp.Usuario.Id);
                ModelState.AddModelError(string.Empty, "Su usuario no tiene un rol válido. Consulte al administrador.");
                return Page();
            }

            var propias = new List<string>();
            // Si Permisos no responde, la cuenta entra con las pantallas de su rol.
            try { propias = await _permisos.ObtenerConTokenAsync(resp.Usuario.Id, resp.Token); }
            catch (Exception ex) { _log.LogWarning(ex, "No se pudieron leer las pantallas de la cuenta {Id}", resp.Usuario.Id); }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, resp.Usuario.Id.ToString()),
                new(ClaimsApp.UsuarioId, resp.Usuario.Id.ToString()),
                new(ClaimTypes.Name, resp.Usuario.Nombre),
                new(ClaimTypes.Email, resp.Usuario.Correo),
                new(ClaimTypes.Role, rol),
                new(ClaimsApp.RolId, resp.Usuario.RolId.ToString()),
                new(ClaimsApp.Jwt, resp.Token),
                new(ClaimsApp.Expira, resp.FechaExpiracion.ToString("O")),
            };
            claims.AddRange(Pantallas.Efectivas(rol, propias).Select(p => new Claim(ClaimsApp.Pantalla, p)));

            // Auth calcula la expiración con su hora local: si el valor luce raro se usan 15 minutos.
            var restante = resp.FechaExpiracion - DateTime.Now;
            if (restante <= TimeSpan.Zero || restante > TimeSpan.FromHours(1)) restante = TimeSpan.FromMinutes(15);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
                new AuthenticationProperties { IsPersistent = false, AllowRefresh = false, ExpiresUtc = DateTimeOffset.UtcNow.Add(restante) });

            _intentos.Limpiar(Correo);
            _log.LogInformation("Login correcto: usuario {Id} ({Rol})", resp.Usuario.Id, rol);

            return Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl!) : LocalRedirect("/");
        }
        catch (ServicioNoDisponibleException)
        {
            ModelState.AddModelError(string.Empty, "El servicio de acceso no está disponible. Intente de nuevo en unos momentos.");
            return Page();
        }
    }
}
