using System.Text.RegularExpressions;
using ExpedienteWeb.Security;
using Microsoft.AspNetCore.StaticFiles;

namespace ExpedienteWeb.Services;

public class ArchivoInvalidoException : Exception
{
    public ArchivoInvalidoException(string mensaje) : base(mensaje) { }
}

// Archivos fuera de wwwroot: solo se entregan con sesión y con la pantalla de su carpeta.
public partial class ArchivoService
{
    public static readonly IReadOnlyDictionary<string, string> Carpetas = new Dictionary<string, string>
    {
        ["vehiculos"] = Pantallas.Vehiculos,
        ["licencias"] = Pantallas.Conductores,
        ["bitacoras"] = Pantallas.Bitacoras,
        ["mantenimientos"] = Pantallas.Mantenimientos,
        ["accidentes"] = Pantallas.Mantenimientos,
        ["vencimientos"] = Pantallas.Vencimientos,
    };

    private const long MaxBytes = 10 * 1024 * 1024;
    private static readonly string[] Extensiones = { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };

    [GeneratedRegex(@"^[a-f0-9]{32}\.(jpg|jpeg|png|webp|pdf)$")]
    private static partial Regex NombreValido();

    private readonly string _raiz;
    public ArchivoService(IWebHostEnvironment env) => _raiz = Path.Combine(env.ContentRootPath, "App_Data", "uploads");

    public async Task<string?> GuardarAsync(IFormFile? archivo, string carpeta)
    {
        if (archivo is null || archivo.Length == 0) return null;
        if (!Carpetas.ContainsKey(carpeta)) throw new ArgumentException("Carpeta no permitida.", nameof(carpeta));
        var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!Extensiones.Contains(ext)) throw new ArchivoInvalidoException("Solo se permiten imágenes (JPG, PNG, WEBP) o PDF.");
        if (archivo.Length > MaxBytes) throw new ArchivoInvalidoException("El archivo supera los 10 MB.");

        await using (var lectura = archivo.OpenReadStream())
        {
            // Se valida la firma del archivo, no solo la extensión.
            var cabecera = new byte[12];
            var leidos = await lectura.ReadAsync(cabecera);
            if (!FirmaCoincide(ext, cabecera.AsSpan(0, leidos)))
                throw new ArchivoInvalidoException("El contenido del archivo no corresponde a una imagen o PDF válido.");
        }

        var dir = Path.Combine(_raiz, carpeta);
        Directory.CreateDirectory(dir);
        var nombre = $"{Guid.NewGuid():N}{ext}";
        await using var fs = File.Create(Path.Combine(dir, nombre));
        await archivo.CopyToAsync(fs);
        return $"/archivos/{carpeta}/{nombre}";
    }

    private static bool FirmaCoincide(string ext, ReadOnlySpan<byte> b) => ext switch
    {
        ".jpg" or ".jpeg" => b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF,
        ".png" => b.Length >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47 && b[4] == 0x0D && b[5] == 0x0A && b[6] == 0x1A && b[7] == 0x0A,
        ".webp" => b.Length >= 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P',
        ".pdf" => b.Length >= 5 && b[0] == '%' && b[1] == 'P' && b[2] == 'D' && b[3] == 'F' && b[4] == '-',
        _ => false
    };

    public string? Abrir(string carpeta, string nombre)
    {
        if (!Carpetas.ContainsKey(carpeta) || !NombreValido().IsMatch(nombre)) return null;
        var ruta = Path.Combine(_raiz, carpeta, nombre);
        return File.Exists(ruta) ? ruta : null;
    }

    public bool Existe(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("/archivos/", StringComparison.Ordinal)) return false;
        var partes = url["/archivos/".Length..].Split('/');
        return partes.Length == 2 && Abrir(partes[0], partes[1]) is not null;
    }

    public static string TipoContenido(string nombre) =>
        new FileExtensionContentTypeProvider().TryGetContentType(nombre, out var t) ? t : "application/octet-stream";
}
