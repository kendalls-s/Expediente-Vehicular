using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Mantenimientos;

[Authorize(Policy = Policies.Gestion)]
public class TalleresModel : BasePageModel
{
    private readonly MantenimientoApiClient _api;
    public TalleresModel(MantenimientoApiClient api) => _api = api;

    public List<Taller> Lista { get; private set; } = new();
    [BindProperty] public Taller Item { get; set; } = new();

    public async Task OnGetAsync(int? id)
    {
        Lista = await _api.Talleres.ListarAsync();
        if (id is not null) Item = Lista.FirstOrDefault(t => t.Id == id) ?? new();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        Item.Nombre = Validacion.Limpiar(Item.Nombre, 100);
        Item.Telefono = Validacion.Limpiar(Item.Telefono, 20);
        if (Item.Telefono.Length == 0) Item.Telefono = null;
        Lista = await _api.Talleres.ListarAsync();
        if (Item.Nombre.Length == 0) ModelState.AddModelError("", "El nombre es obligatorio.");
        if (Item.Telefono is not null && !System.Text.RegularExpressions.Regex.IsMatch(Item.Telefono, @"^[0-9+\-\s()]{7,20}$")) ModelState.AddModelError("", "El teléfono no es válido.");
        if (!ModelState.IsValid) return Page();

        if (Item.Id == 0) await _api.Talleres.CrearAsync(Item);
        else await _api.Talleres.ActualizarAsync(Item.Id, Item);
        Exito("Taller guardado.");
        return RedirectToPage();
    }
}
