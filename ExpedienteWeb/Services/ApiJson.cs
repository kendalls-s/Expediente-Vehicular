using System.Text.Json;

namespace ExpedienteWeb.Services;

public static class ApiJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
