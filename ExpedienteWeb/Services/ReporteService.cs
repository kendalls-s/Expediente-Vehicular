using ClosedXML.Excel;
using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ExpedienteWeb.Services;

public record TablaReporte(string Titulo, string Subtitulo, string[] Columnas, List<string[]> Filas);

// Los reportes se arman aquí con datos de los demás servicios. No incluyen datos personales de conductores.
public class ReporteService
{
    public static readonly (string Clave, string Nombre, string Descripcion)[] Tipos =
    {
        ("vehiculos", "Listado de vehículos", "Placa, tipo, estado y lectura de toda la flotilla."),
        ("costos", "Costo por vehículo", "Mantenimientos cerrados y repuestos en el período."),
        ("vencimientos", "Vencimientos", "RTV, marchamo y pólizas vigentes por vehículo."),
        ("alcaldia", "Anexo para la Alcaldía", "Resumen por vehículo: estado, lectura, vencimientos y costo del período."),
    };

    private readonly VehiculosApiClient _veh;
    private readonly MantenimientoApiClient _man;
    private readonly VencimientosApiClient _ven;

    static ReporteService() => QuestPDF.Settings.License = LicenseType.Community;

    public ReporteService(VehiculosApiClient veh, MantenimientoApiClient man, VencimientosApiClient ven)
    { _veh = veh; _man = man; _ven = ven; }

    public async Task<TablaReporte?> ConstruirAsync(string? tipo, DateTime? desde, DateTime? hasta)
    {
        if (Tipos.All(t => t.Clave != tipo)) return null;
        if (desde is not null && hasta is not null && desde > hasta) (desde, hasta) = (hasta, desde);

        var tV = _veh.Vehiculos.ListarAsync();
        var tT = _veh.Tipos.ListarAsync();
        var tM = _man.Mantenimientos.ListarAsync();
        var tR = _man.Repuestos.ListarAsync();
        var tVen = _ven.Vencimientos.ListarAsync();
        var tTv = _ven.Tipos.ListarAsync();
        await Task.WhenAll(tV, tT, tM, tR, tVen, tTv);

        var vehiculos = tV.Result.OrderBy(v => v.Placa).ToList();
        var tiposVeh = tT.Result.ToDictionary(t => t.Id, t => t.Nombre);
        var tiposVen = tTv.Result.OrderBy(t => t.Nombre).ToList();
        var reps = tR.Result.ToLookup(r => r.MantenimientoId);
        var periodo = desde is null && hasta is null ? "Todo el historial"
            : $"Del {(desde is null ? "inicio" : Formato.Fecha(desde.Value))} al {(hasta is null ? "hoy" : Formato.Fecha(hasta.Value))}";
        var hoy = $"Generado el {Formato.Fecha(DateTime.Today)}";

        var cerradas = tM.Result.Where(m => m.EstadoOrden == Catalogos.OrdenCerrada
            && (desde is null || m.Fecha.Date >= desde.Value.Date) && (hasta is null || m.Fecha.Date <= hasta.Value.Date)).ToList();
        var ultimos = tVen.Result.GroupBy(v => (v.VehiculoId, v.TipoVencimientoId))
                                 .ToDictionary(g => g.Key, g => g.OrderByDescending(v => v.FechaVencimiento).First());
        string Tipo(Vehiculo v) => tiposVeh.GetValueOrDefault(v.TipoVehiculoId, "—");

        switch (tipo)
        {
            case "vehiculos":
                return new("Listado de vehículos", hoy,
                    new[] { "Placa", "Tipo", "Marca y modelo", "Año", "Estado", "Lectura" },
                    vehiculos.Select(v => new[] { v.Placa, Tipo(v), $"{v.Marca} {v.Modelo}", v.Anio.ToString(), Formato.Estado(v.EstadoVehiculo), Formato.Numero(v.LecturaActual) }).ToList());

            case "costos":
            {
                var filas = new List<string[]>();
                decimal totO = 0, totR = 0;
                foreach (var v in vehiculos)
                {
                    var ms = cerradas.Where(m => m.VehiculoId == v.Id).ToList();
                    if (ms.Count == 0) continue;
                    var co = ms.Sum(m => m.Costo);
                    var cr = ms.Sum(m => reps[m.Id].Sum(r => r.Costo));
                    totO += co; totR += cr;
                    filas.Add(new[] { v.Placa, Tipo(v), ms.Count.ToString(), Formato.Moneda(co), Formato.Moneda(cr), Formato.Moneda(co + cr) });
                }
                filas.Add(new[] { "TOTAL", "", cerradas.Count.ToString(), Formato.Moneda(totO), Formato.Moneda(totR), Formato.Moneda(totO + totR) });
                return new("Costo por vehículo", periodo, new[] { "Placa", "Tipo", "Órdenes", "Costo órdenes", "Costo repuestos", "Total" }, filas);
            }

            case "vencimientos":
                return new("Vencimientos vigentes por vehículo", hoy,
                    new[] { "Placa", "Tipo de vencimiento", "Emisión", "Vence", "Situación" },
                    ultimos.Values.OrderBy(x => x.FechaVencimiento).Select(x => new[]
                    {
                        vehiculos.FirstOrDefault(v => v.Id == x.VehiculoId)?.Placa ?? "#" + x.VehiculoId,
                        tiposVen.FirstOrDefault(t => t.Id == x.TipoVencimientoId)?.Nombre ?? "—",
                        Formato.Fecha(x.FechaEmision), Formato.Fecha(x.FechaVencimiento), Semaforo.De(x.FechaVencimiento).Texto
                    }).ToList());

            default:
            {
                var columnas = new List<string> { "Placa", "Tipo", "Estado", "Lectura" };
                columnas.AddRange(tiposVen.Select(t => $"{t.Nombre} vence"));
                columnas.Add("Costo del período");
                var filas = vehiculos.Select(v =>
                {
                    var fila = new List<string> { v.Placa, Tipo(v), Formato.Estado(v.EstadoVehiculo), Formato.Numero(v.LecturaActual) };
                    fila.AddRange(tiposVen.Select(t => ultimos.TryGetValue((v.Id, t.Id), out var x) ? Formato.Fecha(x.FechaVencimiento) : "—"));
                    fila.Add(Formato.Moneda(Costos.DeVehiculo(v.Id, cerradas, reps)));
                    return fila.ToArray();
                }).ToList();
                return new("Anexo de flotilla vehicular", $"Municipalidad de Oreamuno · {periodo}", columnas.ToArray(), filas);
            }
        }
    }

    public byte[] Excel(TablaReporte t)
    {
        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Reporte");
        hoja.Cell(1, 1).Value = t.Titulo;
        hoja.Cell(1, 1).Style.Font.Bold = true;
        hoja.Cell(1, 1).Style.Font.FontSize = 14;
        hoja.Cell(2, 1).Value = t.Subtitulo;
        for (var c = 0; c < t.Columnas.Length; c++) hoja.Cell(4, c + 1).Value = Validacion.NeutralizarFormula(t.Columnas[c]);
        var encabezado = hoja.Range(4, 1, 4, t.Columnas.Length);
        encabezado.Style.Font.Bold = true;
        encabezado.Style.Fill.BackgroundColor = XLColor.FromHtml("#E4EFEB");
        for (var r = 0; r < t.Filas.Count; r++)
            for (var c = 0; c < t.Filas[r].Length; c++)
                hoja.Cell(5 + r, c + 1).Value = Validacion.NeutralizarFormula(t.Filas[r][c]);
        hoja.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        libro.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] Pdf(TablaReporte t) =>
        Document.Create(doc => doc.Page(pagina =>
        {
            pagina.Size(PageSizes.A4.Landscape());
            pagina.Margin(28);
            pagina.DefaultTextStyle(x => x.FontSize(9));
            pagina.Header().Column(cab =>
            {
                cab.Item().Text(x => x.Span("Municipalidad de Oreamuno · Expediente de Vehículos").FontSize(9).FontColor(Colors.Grey.Darken1));
                cab.Item().Text(x => x.Span(t.Titulo).Bold().FontSize(16));
                cab.Item().Text(x => x.Span(t.Subtitulo).FontSize(9));
            });
            pagina.Content().PaddingVertical(10).Table(tabla =>
            {
                tabla.ColumnsDefinition(cols => { foreach (var _ in t.Columnas) cols.RelativeColumn(); });
                tabla.Header(h =>
                {
                    foreach (var titulo in t.Columnas)
                        h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text(x => x.Span(titulo).Bold());
                });
                foreach (var fila in t.Filas)
                    foreach (var valor in fila)
                        tabla.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(valor);
            });
            pagina.Footer().AlignCenter().Text(x =>
            {
                x.Span("Página ");
                x.CurrentPageNumber();
                x.Span(" de ");
                x.TotalPages();
            });
        })).GeneratePdf();
}
