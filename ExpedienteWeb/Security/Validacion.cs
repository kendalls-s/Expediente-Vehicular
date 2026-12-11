using System.Text;

namespace ExpedienteWeb.Security;

public static class Validacion
{
    public static string Limpiar(string? texto, int max)
    {
        if (string.IsNullOrEmpty(texto)) return string.Empty;
        var sb = new StringBuilder(texto.Length);
        foreach (var c in texto.Trim())
            if (!char.IsControl(c) || c is '\n' or '\r' or '\t') sb.Append(c);
        var limpio = sb.ToString().Trim();
        return limpio.Length > max ? limpio[..max] : limpio;
    }

    public static bool EsUrlWeb(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttps || u.Scheme == Uri.UriSchemeHttp);

    public static string? UrlWebOCero(string? url) => EsUrlWeb(url) ? url : null;

    public static string? ErrorContrasena(string? clave)
    {
        if (string.IsNullOrEmpty(clave) || clave.Length < 8) return "La contraseña debe tener al menos 8 caracteres.";
        if (Encoding.UTF8.GetByteCount(clave) > 72) return "La contraseña es demasiado larga (máximo 72 bytes).";
        if (!clave.Any(char.IsUpper) || !clave.Any(char.IsLower) || !clave.Any(char.IsDigit))
            return "La contraseña debe combinar mayúsculas, minúsculas y números.";
        return null;
    }

    public static string NeutralizarFormula(string valor) =>
        valor.Length > 0 && valor[0] is '=' or '+' or '-' or '@' or '\t' or '\r' ? "'" + valor : valor;

    public static bool EnRango(decimal valor, decimal min, decimal max) => valor >= min && valor <= max;
}
