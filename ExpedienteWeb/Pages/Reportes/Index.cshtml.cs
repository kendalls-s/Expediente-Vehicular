using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Reportes;

public class IndexModel : BasePageModel
{
    private readonly ReporteService _reportes;
    public IndexModel(ReporteService reportes) => _reportes = reportes;

    [BindProperty(SupportsGet = true)] public string? Tipo { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? Desde { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? Hasta { get; set; }
    public TablaReporte? Tabla { get; private set; }

    public async Task OnGetAsync() => Tabla = await _reportes.ConstruirAsync(Tipo, Desde, Hasta);

    private static string Archivo(string? tipo, string extension) => $"{tipo}_{DateTime.Today:yyyyMMdd}.{extension}";

    public async Task<IActionResult> OnGetExcelAsync()
    {
        var t = await _reportes.ConstruirAsync(Tipo, Desde, Hasta);
        return t is null ? NotFound() : File(_reportes.Excel(t), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", Archivo(Tipo, "xlsx"));
    }

    public async Task<IActionResult> OnGetPdfAsync()
    {
        var t = await _reportes.ConstruirAsync(Tipo, Desde, Hasta);
        return t is null ? NotFound() : File(_reportes.Pdf(t), "application/pdf", Archivo(Tipo, "pdf"));
    }
}
