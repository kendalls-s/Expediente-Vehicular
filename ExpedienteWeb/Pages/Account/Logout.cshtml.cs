using ExpedienteWeb.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpedienteWeb.Pages.Account;

[AllowAnonymous]
// Auth no tiene logout: cerrar sesión es borrar la cookie. Solo por POST con token antifalsificación.
public class LogoutModel : PageModel
{
    private readonly ILogger<LogoutModel> _log;
    public LogoutModel(ILogger<LogoutModel> log) => _log = log;

    public IActionResult OnGet() => RedirectToPage("/Index");

    public async Task<IActionResult> OnPostAsync()
    {
        _log.LogInformation("Sesión cerrada: usuario {Id}", User.FindFirst(ClaimsApp.UsuarioId)?.Value);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Account/Login", new { cerrada = true });
    }
}
