using System.Globalization;

namespace ExpedienteWeb.Services;

public static class Formato
{
    private static readonly CultureInfo CR = new("es-CR");
    public static string Fecha(DateTime d) => d.ToString("dd/MM/yyyy");
    public static string Moneda(decimal v) => "₡" + v.ToString("N0", CR);
    public static string Numero(decimal v) => v.ToString("N0", CR);
    public static string Mes(DateTime d) => d.ToString("MMM yyyy", CR);

    public static string Estado(string valor)
    {
        var t = System.Text.RegularExpressions.Regex.Replace(valor ?? "", "(?<=[a-z])(?=[A-Z])", " ");
        return t.Length == 0 ? t : char.ToUpper(t[0]) + t[1..].ToLowerInvariant();
    }

    public static string ClaseEstadoVehiculo(string estado) => estado switch
    {
        "Activo" => "sem-ok",
        "EnTaller" => "sem-pronto",
        "FueraDeServicio" => "sem-vencido",
        _ => "sem-info"
    };
}

public static class Semaforo
{
    public static (string Clase, string Texto) De(DateTime vence)
    {
        var dias = (vence.Date - DateTime.Today).Days;
        if (dias < 0) return ("sem-vencido", "Vencido");
        if (dias == 0) return ("sem-pronto", "Vence hoy");
        if (dias <= 30) return ("sem-pronto", $"Vence en {dias} d");
        return ("sem-ok", "Vigente");
    }
}
