using ExpedienteWeb.Models;

namespace ExpedienteWeb.Services;

public static class FlujoMantenimiento
{
    public static bool Permite(string de, string a) => (de, a) switch
    {
        (Catalogos.OrdenSolicitada, Catalogos.OrdenAutorizada) => true,
        (Catalogos.OrdenSolicitada, Catalogos.OrdenRechazada) => true,
        (Catalogos.OrdenAutorizada, Catalogos.OrdenEnTaller) => true,
        (Catalogos.OrdenEnTaller, Catalogos.OrdenCerrada) => true,
        _ => false
    };

    public static string ClaseBadge(string estado) => estado switch
    {
        Catalogos.OrdenCerrada => "sem-ok",
        Catalogos.OrdenRechazada => "sem-vencido",
        Catalogos.OrdenSolicitada => "sem-pronto",
        _ => "sem-info"
    };
}

// Costo = órdenes cerradas + repuestos. No hay endpoint de costos.
public static class Costos
{
    public static decimal DeMantenimiento(Mantenimiento m, ILookup<int, Repuesto> repuestosPorMant) =>
        m.Costo + repuestosPorMant[m.Id].Sum(r => r.Costo);

    public static decimal DeVehiculo(int vehiculoId, IEnumerable<Mantenimiento> mants, ILookup<int, Repuesto> reps) =>
        mants.Where(m => m.VehiculoId == vehiculoId && m.EstadoOrden == Catalogos.OrdenCerrada)
             .Sum(m => DeMantenimiento(m, reps));
}

public record Sugerencia(string Sistema, string Descripcion, string Motivo, bool Vencido);

public static class PlanesPreventivos
{
    public static List<Sugerencia> Calcular(Vehiculo v, TipoVehiculo? tipo, IEnumerable<PlanMantenimiento> planes, IEnumerable<Mantenimiento> mants)
    {
        var horas = tipo?.UnidadMedida == "horas";
        var lista = new List<Sugerencia>();
        foreach (var p in planes.Where(p => p.TipoVehiculoId == v.TipoVehiculoId))
        {
            var ultimo = mants.Where(m => m.VehiculoId == v.Id && m.SistemaId == p.SistemaId && m.EstadoOrden == Catalogos.OrdenCerrada)
                              .OrderByDescending(m => m.Fecha).FirstOrDefault();
            var sistema = Catalogos.Sistemas.GetValueOrDefault(p.SistemaId, $"Sistema {p.SistemaId}");

            var intervalo = horas ? p.IntervaloHoras : p.IntervaloKm;
            if (intervalo is > 0)
            {
                var recorrido = v.LecturaActual - (ultimo?.Lectura ?? 0);
                var unidad = horas ? "h" : "km";
                if (recorrido >= intervalo)
                    lista.Add(new(sistema, p.Descripcion, $"Pasó el intervalo: {Formato.Numero(recorrido)} {unidad} desde el último (cada {Formato.Numero(intervalo.Value)})", true));
                else if (recorrido >= intervalo * 0.9m)
                    lista.Add(new(sistema, p.Descripcion, $"Próximo: {Formato.Numero(recorrido)} de {Formato.Numero(intervalo.Value)} {unidad}", false));
            }
            if (p.IntervaloMeses is > 0 && ultimo is not null)
            {
                var meses = ((DateTime.Today.Year - ultimo.Fecha.Year) * 12) + DateTime.Today.Month - ultimo.Fecha.Month;
                if (meses >= p.IntervaloMeses)
                    lista.Add(new(sistema, p.Descripcion, $"Hace {meses} meses del último (cada {p.IntervaloMeses})", true));
                else if (meses >= p.IntervaloMeses * 0.9)
                    lista.Add(new(sistema, p.Descripcion, $"Próximo: {meses} de {p.IntervaloMeses} meses", false));
            }
        }
        return lista;
    }
}

public class Paginado<T>
{
    public const int Tamano = 15;
    public List<T> Items { get; }
    public int Pagina { get; }
    public int TotalPaginas { get; }
    public int Total { get; }

    public Paginado(IEnumerable<T> origen, int pagina)
    {
        var todos = origen.ToList();
        Total = todos.Count;
        TotalPaginas = Math.Max(1, (int)Math.Ceiling(Total / (double)Tamano));
        Pagina = Math.Clamp(pagina, 1, TotalPaginas);
        Items = todos.Skip((Pagina - 1) * Tamano).Take(Tamano).ToList();
    }
}
