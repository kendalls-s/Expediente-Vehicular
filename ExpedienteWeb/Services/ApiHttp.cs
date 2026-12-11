using System.Net;

namespace ExpedienteWeb.Services;

internal static class ApiHttp
{
    public static async Task<HttpResponseMessage> EnviarAsync(
        HttpClient http, Func<Task<HttpResponseMessage>> llamada, bool permitir404 = false)
    {
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await llamada();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new ServicioNoDisponibleException(http.BaseAddress?.Authority ?? "desconocido", ex);
        }

        if (respuesta.IsSuccessStatusCode)
            return respuesta;

        if (respuesta.StatusCode == HttpStatusCode.NotFound && permitir404)
            return respuesta;

        var detalle = await respuesta.Content.ReadAsStringAsync();
        var estado = respuesta.StatusCode;
        respuesta.Dispose();

        if (estado == HttpStatusCode.Unauthorized)
            throw new NoAutorizadoApiException();
        if (estado == HttpStatusCode.ServiceUnavailable)
            throw new ServicioNoDisponibleException(http.BaseAddress?.Authority ?? "desconocido");

        throw new ApiException(estado, detalle);
    }
}
