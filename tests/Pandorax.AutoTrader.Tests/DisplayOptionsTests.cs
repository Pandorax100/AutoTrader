using Newtonsoft.Json.Linq;
using Pandorax.AutoTrader.Api.Stock;
using Pandorax.AutoTrader.Api.Stock.Update;
using Xunit;

namespace Pandorax.AutoTrader.Tests;

public class DisplayOptionsTests
{
    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("null", null)]
    public async Task Reads_exclude_owners(string json, bool? expected)
    {
        var (service, _) = TestService.Create(
            TestJson.Quote("{'results':[{'adverts':{'retailAdverts':{'displayOptions':{'excludeOwners':" + json + "}}}}],'totalResults':1}"));

        var result = await service.GetStockAsync(new StockSearchParameters());

        var displayOptions = Assert.Single(result.Results).Adverts!.RetailAdverts!.DisplayOptions;
        Assert.Equal(expected, displayOptions.ExcludeOwners);
    }

    [Fact]
    public async Task Sends_exclude_owners_when_set()
    {
        JToken sentOptions = await SendAsync(new DisplayOptions { ExcludeOwners = true });

        Assert.True((bool)sentOptions["excludeOwners"]!);
        Assert.Null(sentOptions["excludePreviousOwners"]);
    }

    [Fact]
    public async Task Leaves_exclude_owners_out_when_not_set()
    {
        JToken sentOptions = await SendAsync(new DisplayOptions { ExcludeMot = true });

        Assert.True((bool)sentOptions["excludeMot"]!);
        Assert.Null(sentOptions["excludeOwners"]);
    }

    private static async Task<JToken> SendAsync(DisplayOptions options)
    {
        var (service, handler) = TestService.Create("{}");

        await service.UpdateStockAsync(1, "stock-1", new AutoTraderVehicleUpdateRequest
        {
            Adverts = new Adverts
            {
                RetailAdverts = new RetailAdverts { DisplayOptions = options },
            },
        });

        return JObject.Parse(handler.LastRequestBody!).SelectToken("adverts.retailAdverts.displayOptions")!;
    }
}
