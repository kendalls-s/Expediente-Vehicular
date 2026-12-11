using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Conductores;

[Authorize(Policy = Policies.Gestion)]
public class LicenciaModel : BasePageModel
{
    private readonly ConductoresApiClient _api;
    private readonly ArchivoService _archivos;
    public LicenciaModel(ConductoresApiClient api, ArchivoService archivos) { _api = api; _archivos = archivos; }

    [BindProperty(SupportsGet = true)] public int Cedula { get; set; }
    [BindProperty(SupportsGet = true)] public string? Id { get; set; }
    [BindProperty] public Licencia Item { get; set; } = new();
    [BindProperty] public IFormFile? Foto { get; set; }
    public bool EsNueva => string.IsNullOrEmpty(Id);

    private static readonly System.Text.RegularExpressions.Regex FormatoNumero = new("^[A-Za-z0-9-]{1,30}$");

    public async Task<IActionResult> OnGetAsync()
    {
        if (!EsNueva && !FormatoNumero.IsMatch(Id!)) return NotFound();
        if (await _api.Conductores.ObtenerAsync(Cedula) is null) return NotFound();
        if (EsNueva) Item = new Licencia { Cedula = Cedula, FechaVencimiento = DateTime.Today.AddYears(1) };
        else
        {
            var l = await _api.Licencias.ObtenerAsync(Id!);
            if (l is null || l.Cedula != Cedula) return NotFound();
            Item = l;
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        if (!EsNueva && !FormatoNumero.IsMatch(Id!)) return NotFound();
        if (await _api.Conductores.ObtenerAsync(Cedula) is null) return NotFound();
        Item.Cedula = Cedula;
        Item.Id = EsNueva ? Validacion.Limpiar(Item.Id, 30) : Id!;
        Item.Tipo = Validacion.Limpiar(Item.Tipo, 3).ToUpperInvariant();

        var numeroValido = FormatoNumero.IsMatch(Item.Id);
        var existente = numeroValido ? await _api.Licencias.ObtenerAsync(Item.Id) : null;
        if (!numeroValido) ModelState.AddModelError("", "El número de licencia solo puede tener letras, números y guion.");
        if (!EsNueva && existente is not null && existente.Cedula != Cedula) return NotFound();
        if (EsNueva && existente is not null) ModelState.AddModelError("", "Ya existe una licencia con ese número.");
        if (!System.Text.RegularExpressions.Regex.IsMatch(Item.Tipo, "^[A-Z][0-9]$")) ModelState.AddModelError("", "El tipo de licencia no es válido (por ejemplo B1).");
        if (Item.FechaVencimiento.Year < 2000 || Item.FechaVencimiento.Year > 2100) ModelState.AddModelError("", "La fecha de vencimiento no es válida.");

        try { Item.FotoLicencia = await _archivos.GuardarAsync(Foto, "licencias") ?? existente?.FotoLicencia ?? ""; }
        catch (ArchivoInvalidoException ex) { ModelState.AddModelError("", ex.Message); }
        if (EsNueva && string.IsNullOrEmpty(Item.FotoLicencia)) ModelState.AddModelError("", "Suba la foto de la licencia.");
        if (!ModelState.IsValid) return Page();

        if (EsNueva) await _api.Licencias.CrearAsync(Item);
        else await _api.Licencias.ActualizarAsync(Id!, Item);
        Exito("Licencia guardada.");
        return RedirectToPage("Ficha", new { cedula = Cedula });
    }
}
