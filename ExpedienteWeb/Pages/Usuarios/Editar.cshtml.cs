using System.Net.Mail;
using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Usuarios;

[Authorize(Policy = Policies.Admin)]
public class EditarModel : BasePageModel
{
    private readonly UsuariosApiClient _api;
    private readonly ILogger<EditarModel> _log;
    public EditarModel(UsuariosApiClient api, ILogger<EditarModel> log) { _api = api; _log = log; }

    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public Usuario Item { get; set; } = new() { Activo = true };
    [BindProperty] public string? Clave { get; set; }
    public bool EsNuevo => Id is null;
    public SelectList RolesLista { get; private set; } = new(Array.Empty<Rol>());

    private async Task CargarRolesAsync() =>
        RolesLista = new SelectList(await _api.Roles.ListarAsync(), "Id", "Nombre", Item.RolId);

    public async Task<IActionResult> OnGetAsync()
    {
        if (Id is not null)
        {
            var u = await _api.Usuarios.ObtenerAsync(Id.Value);
            if (u is null) return NotFound();
            Item = u;
        }
        await CargarRolesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        Usuario? original = Id is null ? null : await _api.Usuarios.ObtenerAsync(Id.Value);
        if (Id is not null && original is null) return NotFound();

        Item.Nombre = Validacion.Limpiar(Item.Nombre, 100);
        // El PUT de la API identifica al usuario por su correo: no se puede cambiar al editar.
        Item.Correo = original?.Correo ?? Validacion.Limpiar(Item.Correo, 254).ToLowerInvariant();

        if (Item.Nombre.Length == 0) ModelState.AddModelError("", "El nombre es obligatorio.");
        if (!MailAddress.TryCreate(Item.Correo, out _)) ModelState.AddModelError("", "El correo no es válido.");
        if ((await _api.Roles.ListarAsync()).All(r => r.Id != Item.RolId)) ModelState.AddModelError("", "Seleccione el rol.");
        if (original is null)
        {
            if (Validacion.ErrorContrasena(Clave) is { } errorClave) ModelState.AddModelError("", errorClave);
            var todos = await _api.Usuarios.ListarAsync();
            if (todos.Any(u => u.Correo.Equals(Item.Correo, StringComparison.OrdinalIgnoreCase))) ModelState.AddModelError("", "Ya existe un usuario con ese correo.");
        }
        else if (original.Id == UsuarioId && (!Item.Activo || Item.RolId != original.RolId))
            ModelState.AddModelError("", "No puede desactivarse ni cambiar su propio rol.");

        if (!ModelState.IsValid) { await CargarRolesAsync(); return Page(); }

        if (original is null)
        {
            Item.Id = 0;
            // Texto plano: el servicio lo cifra con BCrypt.
            Item.PasswordHash = Clave!;
            await _api.Usuarios.CrearAsync(Item);
            _log.LogInformation("Usuario {Correo} creado por el usuario {Admin}", Item.Correo, UsuarioId);
        }
        else
        {
            Item.Id = original.Id;
            Item.PasswordHash = string.Empty;
            await _api.Usuarios.ActualizarAsync(original.Id, Item);
            _log.LogInformation("Usuario {Id} modificado por el usuario {Admin} (rol {Rol}, activo {Activo})", original.Id, UsuarioId, Item.RolId, Item.Activo);
        }
        Exito("Usuario guardado.");
        return RedirectToPage("Index");
    }
}
