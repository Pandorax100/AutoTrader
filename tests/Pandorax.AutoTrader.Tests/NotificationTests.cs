using Pandorax.AutoTrader.Api.Notifications;
using Xunit;

namespace Pandorax.AutoTrader.Tests;

public class NotificationTests
{
    [Theory]
    [InlineData("'UNKNOWN'", StockEventSource.Unknown)]
    [InlineData("'AT_CONNECT'", StockEventSource.AtConnect)]
    [InlineData("'PORTAL'", StockEventSource.Portal)]
    [InlineData("'FEED'", StockEventSource.Feed)]
    [InlineData("'OTHER'", StockEventSource.Other)]
    [InlineData("'SOMETHING_NEW'", StockEventSource.Unknown)]
    [InlineData("null", null)]
    public void Reads_the_event_source(string json, StockEventSource? expected)
    {
        var (service, _) = TestService.Create(null);

        AutoTraderNotification? notification = service.ParseNotificationJson(TestJson.Quote(
            "{'id':'n1','time':'2026-12-01T10:00:00Z','type':'STOCK_UPDATE',"
            + "'data':{'vehicle':{'registration':'AB12CDE'}},'stockEventSource':" + json + "}"));

        Assert.Equal(expected, notification!.StockEventSource);
        Assert.Equal("AB12CDE", notification.Data.Vehicle!.Registration);
    }
}
