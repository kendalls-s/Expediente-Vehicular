using System.Net.Http.Headers;
using ExpedienteWeb.Security;

namespace ExpedienteWeb.Services;

public class BearerTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _contexto;

    public BearerTokenHandler(IHttpContextAccessor contexto) => _contexto = contexto;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _contexto.HttpContext?.User.FindFirst(ClaimsApp.Jwt)?.Value;
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return base.SendAsync(request, cancellationToken);
    }
}
