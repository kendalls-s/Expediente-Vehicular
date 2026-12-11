using System.Diagnostics;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace ExpedienteWeb.Pages;

[Authorize(Policy = Security.Policies.Admin)]
public class DiagnosticoModel : PageModel
{
    public record Resultado(string Nombre, string Url, bool Activo, long Milisegundos);

    private readonly IHttpClientFactory _fabrica;
    private readonly ServiciosOptions _servicios;

    public DiagnosticoModel(IHttpClientFactory fabrica, IOptions<ServiciosOptions> servicios)
    {
        _fabrica = fabrica;
        _servicios = servicios.Value;
    }

    public List<Resultado> Resultados { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken ct)
    {
        var http = _fabrica.CreateClient("diagnostico");

        var tareas = _servicios.Listar().Select(async s =>
        {
            var reloj = Stopwatch.StartNew();
            try
            {
                using var _ = await http.GetAsync(s.Url, ct);
                return new Resultado(s.Nombre, s.Url, true, reloj.ElapsedMilliseconds);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return new Resultado(s.Nombre, s.Url, false, 0);
            }
        });

        Resultados = (await Task.WhenAll(tareas)).ToList();
    }
}
