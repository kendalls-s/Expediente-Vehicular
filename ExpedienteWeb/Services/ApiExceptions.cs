using System.Net;

namespace ExpedienteWeb.Services;

public class ApiException : Exception
{
    public HttpStatusCode Estado { get; }
    public ApiException(HttpStatusCode estado, string detalle)
        : base($"El servicio respondió {(int)estado}: {detalle}") => Estado = estado;
}

public class NoAutorizadoApiException : Exception
{
    public NoAutorizadoApiException() : base("La sesión venció o el token no es válido.") { }
}

public class ServicioNoDisponibleException : Exception
{
    public string Servicio { get; }
    public ServicioNoDisponibleException(string servicio, Exception? inner = null)
        : base($"No se pudo contactar al servicio {servicio}.", inner) => Servicio = servicio;
}
