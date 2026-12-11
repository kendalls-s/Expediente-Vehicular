using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Vehiculos;

[Authorize(Policy = Policies.Admin)]
public class TiposModel : BasePageModel
{
    private readonly VehiculosApiClient _api;
    public TiposModel(VehiculosApiClient api) => _api = api;

    public List<TipoVehiculo> Lista { get; private set; } = new();
    [BindProperty] public TipoVehiculo Item { get; set; } = new();

    public async Task OnGetAsync(int? id)
    {
        Lista = await _api.Tipos.ListarAsync();
        if (id is not null) Item = Lista.FirstOrDefault(t => t.Id == id) ?? new();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        Item.Nombre = Validacion.Limpiar(Item.Nombre, 50);
        Lista = await _api.Tipos.ListarAsync();
        if (Item.Nombre.Length == 0) ModelState.AddModelError("", "El nombre es obligatorio.");
        if (!Catalogos.UnidadesMedida.Contains(Item.UnidadMedida)) ModelState.AddModelError("", "Elija km u horas.");
        if (Lista.Any(t => t.Id != Item.Id && t.Nombre.Equals(Item.Nombre, StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError("", "Ya existe un tipo con ese nombre.");
        if (!ModelState.IsValid) return Page();

        if (Item.Id == 0) await _api.Tipos.CrearAsync(Item);
        else await _api.Tipos.ActualizarAsync(Item.Id, Item);
        Exito("Tipo de vehículo guardado.");
        return RedirectToPage();
    }
}
