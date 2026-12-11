using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpedienteWeb.Pages.Vencimientos;

public class AlertasModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("Index", new { tab = "alertas" });
}
