using System.Net.Http.Json;
using System.Text.Json;

namespace WebApplication1.Tests;

// Doet in de tests hetzelfde als client.js in React:
// vóór elke schrijfactie eerst GET /api/security/csrf en het token als header meesturen.
public class CsrfHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        bool isSchrijfactie = request.Method != HttpMethod.Get && request.Method != HttpMethod.Head;

        if (isSchrijfactie && !request.Headers.Contains("X-CSRF-TOKEN"))
        {
            Uri csrfUrl = new Uri(request.RequestUri!, "/api/security/csrf");
            using HttpRequestMessage csrfRequest = new HttpRequestMessage(HttpMethod.Get, csrfUrl);
            using HttpResponseMessage csrfResponse = await base.SendAsync(csrfRequest, cancellationToken);
            csrfResponse.EnsureSuccessStatusCode();

            JsonElement body = await csrfResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
            request.Headers.Add("X-CSRF-TOKEN", body.GetProperty("token").GetString());
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
