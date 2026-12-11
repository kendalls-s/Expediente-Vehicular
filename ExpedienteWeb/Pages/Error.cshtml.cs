using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpedienteWeb.Pages;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Tipo { get; set; }
    [BindProperty(SupportsGet = true)] public int? Codigo { get; set; }

    public string Titulo { get; private set; } = "Algo salió mal";
    public string Mensaje { get; private set; } = "Ocurrió un error inesperado. Intente de nuevo; si continúa, avise al administrador.";
    public string Icono { get; private set; } = "bi-exclamation-triangle";

    public void OnGet()
    {
        if (Tipo == "servicio")
        {
            Titulo = "El servicio no está disponible";
            Mensaje = "No se pudo conectar con el servidor. Intente de nuevo en unos momentos.";
            Icono = "bi-plug";
            return;
        }

        switch (Codigo)
        {
            case 404:
                Titulo = "Página no encontrada";
                Mensaje = "La página que busca no existe o todavía no está disponible.";
                Icono = "bi-search";
                break;
            case 403:
                Titulo = "Sin permiso";
                Mensaje = "Su usuario no tiene permiso para ver esta sección.";
                Icono = "bi-shield-lock";
                break;
        }
    }
}
