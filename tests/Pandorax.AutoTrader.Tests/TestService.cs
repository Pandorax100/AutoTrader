using System.Net;
using Pandorax.AutoTrader.Services;

namespace Pandorax.AutoTrader.Tests;

internal static class TestService
{
    public static (AutoTraderService Service, StubHandler Handler) Create(
        string? body,
        HttpStatusCode status = HttpStatusCode.OK)
    {
        var handler = new StubHandler(status, body);
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://autotrader.test") };

        return (new AutoTraderService(client), handler);
    }
}
