using System.Net;
using System.Text;

namespace Pandorax.AutoTrader.Tests;

/// <summary>
/// Returns a fixed response and records the request, so tests never call AutoTrader.
/// </summary>
internal sealed class StubHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _status;
    private readonly string? _body;

    public StubHandler(HttpStatusCode status, string? body)
    {
        _status = status;
        _body = body;
    }

    public HttpRequestMessage? LastRequest { get; private set; }

    public string? LastRequestBody { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;

        // The service disposes the request, so its body has to be read here.
        LastRequestBody = request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken);

        var response = new HttpResponseMessage(_status);

        if (_body is not null)
        {
            response.Content = new StringContent(_body, Encoding.UTF8, "application/json");
        }

        return response;
    }
}
