using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Components;

public class AlertasCampanaViewComponent : ViewComponent
{
    private readonly AlertasService _alertas;
    public AlertasCampanaViewComponent(AlertasService alertas) => _alertas = alertas;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!Pantallas.Tiene(UserClaimsPrincipal, Pantallas.Vencimientos)) return Content(string.Empty);
        try { return View(await _alertas.NoLeidasAsync()); }
        catch { return View(0); }
    }
}
