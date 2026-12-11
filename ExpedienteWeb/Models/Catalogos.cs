namespace ExpedienteWeb.Models;

public static class Catalogos
{
    public const string EstadoVehiculoActivo = "Activo";
    public static readonly string[] EstadosVehiculo = { "Activo", "EnTaller", "FueraDeServicio", "DadoDeBaja" };

    public const string OrdenSolicitada = "Solicitada";
    public const string OrdenAutorizada = "Autorizada";
    public const string OrdenEnTaller = "EnTaller";
    public const string OrdenCerrada = "Cerrada";
    public const string OrdenRechazada = "Rechazada";
    public static readonly string[] EstadosOrden = { OrdenSolicitada, OrdenAutorizada, OrdenEnTaller, OrdenCerrada, OrdenRechazada };

    public static readonly string[] TiposMantenimiento = { "Preventivo", "Correctivo", "Predictivo" };
    public static readonly string[] UnidadesMedida = { "km", "horas" };

    // PROVISIONAL: no existe GET /api/sistemas. Se asumen los ids 1 a 8; verificar contra la tabla real.
    public static readonly IReadOnlyDictionary<int, string> Sistemas = new Dictionary<int, string>
    {
        [1] = "Motor", [2] = "Transmisión", [3] = "Tren motriz", [4] = "Frenos",
        [5] = "Eje y diferencial", [6] = "Sistema eléctrico", [7] = "Combustible", [8] = "Llantas y suspensión"
    };
}
