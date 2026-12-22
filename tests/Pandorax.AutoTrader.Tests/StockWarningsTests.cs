using System.Net;
using Pandorax.AutoTrader.Api.Stock;
using Pandorax.AutoTrader.Api.Stock.Update;
using Pandorax.AutoTrader.Services;
using Xunit;

namespace Pandorax.AutoTrader.Tests;

public class StockWarningsTests
{
    [Fact]
    public async Task Stock_search_keeps_root_and_result_warnings_where_they_were_sent()
    {
        var (service, _) = TestService.Create(TestJson.Quote(
            "{'results':[{'warnings':[{'type':'WARNING','feature':'vehicle','message':'record'}]}],"
            + "'totalResults':1,'warnings':[{'type':'WARNING','feature':'stock','message':'service'}]}"));

        var result = await service.GetStockAsync(new StockSearchParameters());

        Assert.Equal("service", Assert.Single(result.Warnings!).Message);
        Assert.Equal("record", Assert.Single(result.Results[0].Warnings!).Message);
    }

    [Theory]
    [InlineData(true, HttpStatusCode.OK, true)]
    [InlineData(true, HttpStatusCode.BadRequest, false)]
    [InlineData(false, HttpStatusCode.OK, true)]
    [InlineData(false, HttpStatusCode.BadRequest, false)]
    public async Task Stock_changes_return_warnings(bool create, HttpStatusCode status, bool success)
    {
        var (service, _) = TestService.Create(
            TestJson.Quote("{'warnings':[{'type':'ERROR','feature':'vehicle','message':'not allowed'}],'warning':null}"),
            status);

        UpdateStockResponse response = await ChangeStockAsync(service, create);

        Assert.Equal(success, response.Success);
        var warning = Assert.Single(response.Warnings);
        Assert.Equal("ERROR", warning.Type);
        Assert.Equal("vehicle", warning.Feature);
        Assert.Equal("not allowed", warning.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Stock_changes_without_warnings_return_an_empty_list(bool create)
    {
        var (service, _) = TestService.Create("{}");

        UpdateStockResponse response = await ChangeStockAsync(service, create);

        Assert.Empty(response.Warnings);
    }

    private static Task<UpdateStockResponse> ChangeStockAsync(AutoTraderService service, bool create)
    {
        var request = new AutoTraderVehicleUpdateRequest();

        return create
            ? service.CreateStockAsync(1, request)
            : service.UpdateStockAsync(1, "stock-1", request);
    }
}
