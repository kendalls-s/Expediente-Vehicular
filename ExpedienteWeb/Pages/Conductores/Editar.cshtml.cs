using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Conductores;

[Authorize(Policy = Policies.Gestion)]
public class EditarModel : BasePageModel
{
    private readonly ConductoresApiClient _api;
    public EditarModel(ConductoresApiClient api) => _api = api;

    [BindProperty(SupportsGet = true)] public int? Cedula { get; set; }
    [BindProperty] public Conductor Item { get; set; } = new();
    public bool EsNuevo => Cedula is null;

    public async Task<IActionResult> OnGetAsync()
    {
        if (Cedula is not null)
        {
            var c = await _api.Conductores.ObtenerAsync(Cedula.Value);
            if (c is null) return NotFound();
            Item = c;
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        Item.Nombre = Validacion.Limpiar(Item.Nombre, 100);
        Item.Telefono = Validacion.Limpiar(Item.Telefono, 20);
        if (Cedula is not null) Item.Cedula = Cedula.Value;

        if (Item.Cedula <= 0) ModelState.AddModelError("", "La cédula es obligatoria (solo números).");
        if (Item.Nombre.Length == 0) ModelState.AddModelError("", "El nombre es obligatorio.");
        if (!System.Text.RegularExpressions.Regex.IsMatch(Item.Telefono, @"^[0-9+\-\s()]{7,20}$")) ModelState.AddModelError("", "El teléfono no es válido.");
        if (EsNuevo && Item.Cedula > 0 && await _api.Conductores.ObtenerAsync(Item.Cedula) is not null)
            ModelState.AddModelError("", $"Ya existe un conductor con la cédula {Item.Cedula}.");
        if (!ModelState.IsValid) return Page();

        if (EsNuevo) await _api.Conductores.CrearAsync(Item);
        else if (!await _api.Conductores.ActualizarAsync(Item.Cedula, Item)) return NotFound();
        Exito("Conductor guardado.");
        return RedirectToPage("Ficha", new { cedula = Item.Cedula });
    }
}
