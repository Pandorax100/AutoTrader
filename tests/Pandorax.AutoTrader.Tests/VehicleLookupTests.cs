using System.Net;
using Pandorax.AutoTrader.Api.Vehicles;
using Xunit;

namespace Pandorax.AutoTrader.Tests;

public class VehicleLookupTests
{
    [Fact]
    public async Task Returns_the_vehicle_with_its_features_and_mot_tests()
    {
        VehicleListResult lookup = await LookUpAsync(
            "{'results':[{'vehicle':{'registration':'AB12CDE','vin':'TESTVIN0000000001','firstRegistrationDate':'2020-03-01'},"
            + "'features':[{'name':'Heated seats'}],"
            + "'motTests':[{'completedDate':'2026-01-31T10:00:00.000Z','expiryDate':'2027-01-31','testResult':'PASSED'}]}],"
            + "'totalResults':1}");

        Assert.Equal(1, lookup.TotalResults);
        VehicleResult result = Assert.Single(lookup.Results);
        Assert.Equal("AB12CDE", result.Vehicle.Registration);
        Assert.Equal("TESTVIN0000000001", result.Vehicle.Vin);
        Assert.Equal(new DateOnly(2020, 3, 1), result.Vehicle.FirstRegistrationDate);
        Assert.Equal("Heated seats", Assert.Single(result.Features!).Name);
        Assert.Equal(new DateOnly(2027, 1, 31), Assert.Single(result.MotTests!).ExpiryDate);
    }

    [Fact]
    public async Task Returns_every_result()
    {
        VehicleListResult lookup = await LookUpAsync(
            "{'results':[{'vehicle':{'make':'First'}},{'vehicle':{'make':'Second'}}],'totalResults':2}");

        Assert.Equal(2, lookup.TotalResults);
        Assert.Equal(new[] { "First", "Second" }, lookup.Results.Select(x => x.Vehicle.Make));
    }

    [Fact]
    public async Task Returns_an_empty_list_when_no_vehicle_is_found()
    {
        VehicleListResult lookup = await LookUpAsync("{'results':[],'totalResults':0}");

        Assert.Empty(lookup.Results);
        Assert.Equal(0, lookup.TotalResults);
    }

    [Fact]
    public async Task Keeps_root_and_result_warnings_where_they_were_sent()
    {
        VehicleListResult lookup = await LookUpAsync(
            "{'results':[{'vehicle':{},'warnings':[{'type':'WARNING','feature':'vehicle','message':'record'}]}],"
            + "'totalResults':1,'warnings':[{'type':'WARNING','feature':'features','message':'service'}]}");

        Assert.Equal("service", Assert.Single(lookup.Warnings!).Message);
        Assert.Equal("record", Assert.Single(lookup.Results[0].Warnings!).Message);
    }

    [Fact]
    public async Task Allows_null_warnings()
    {
        VehicleListResult lookup = await LookUpAsync(
            "{'results':[{'vehicle':{},'warnings':null}],'totalResults':1,'warnings':null}");

        Assert.Null(lookup.Warnings);
        Assert.Null(Assert.Single(lookup.Results).Warnings);
    }

    [Theory]
    [InlineData("{}", "'results' was missing")]
    [InlineData("{'results':null}", "'results' was missing")]
    [InlineData("{'results':{}}", "'results' was missing")]
    [InlineData("{'vehicle':{},'features':[]}", "'results' was missing")]
    [InlineData("{'results':[{}]}", "no 'vehicle'")]
    [InlineData("{'results':[{'vehicle':null}]}", "no 'vehicle'")]
    [InlineData("{'results':[null]}", "no 'vehicle'")]
    [InlineData("", "wasn't valid JSON")]
    [InlineData("null", "wasn't valid JSON")]
    [InlineData("[]", "wasn't valid JSON")]
    [InlineData("<html>", "wasn't valid JSON")]
    public async Task Throws_when_the_response_cannot_be_read(string body, string expected)
    {
        var exception = await Assert.ThrowsAsync<AutoTraderResponseException>(() => LookUpAsync(body));

        Assert.Contains(expected, exception.Message);
    }

    [Theory]
    [InlineData("{'results':[{'vehicle':{'registration':'AB12CDE','doors':'many'}}]}")]
    [InlineData("{'results':[{'vehicle':{'registration':'AB12CDE'},'motTests':[{'expiryDate':'soon'}]}]}")]
    public async Task Wraps_values_that_cannot_be_read(string body)
    {
        var exception = await Assert.ThrowsAsync<AutoTraderResponseException>(() => LookUpAsync(body));

        Assert.NotNull(exception.InnerException);
        Assert.DoesNotContain("AB12CDE", exception.Message);
    }

    [Fact]
    public async Task Throws_with_the_reasons_when_the_request_is_rejected()
    {
        var exception = await Assert.ThrowsAsync<AutoTraderRequestException>(() => LookUpAsync(
            "{'warnings':[{'type':'ERROR','feature':'registration','message':'registration must be 2 to 7 characters'}],'warning':null}",
            HttpStatusCode.BadRequest));

        Assert.IsAssignableFrom<HttpRequestException>(exception);
        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Equal("AutoTrader returned 400 (BadRequest): registration must be 2 to 7 characters", exception.Message);
        var warning = Assert.Single(exception.Warnings);
        Assert.Equal("ERROR", warning.Type);
        Assert.Equal("registration", warning.Feature);
        Assert.Equal("registration must be 2 to 7 characters", warning.Message);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "{}")]
    [InlineData(HttpStatusCode.InternalServerError, "<html>")]
    [InlineData(HttpStatusCode.InternalServerError, "")]
    [InlineData(HttpStatusCode.InternalServerError, null)]
    [InlineData(HttpStatusCode.BadRequest, "[]")]
    [InlineData(HttpStatusCode.BadRequest, "{'warnings':'x'}")]
    [InlineData(HttpStatusCode.BadRequest, "{'warnings':null}")]
    public async Task Keeps_the_status_when_an_error_has_no_readable_warnings(HttpStatusCode status, string? body)
    {
        var exception = await Assert.ThrowsAsync<AutoTraderRequestException>(() => LookUpAsync(body, status));

        Assert.Equal(status, exception.StatusCode);
        Assert.Empty(exception.Warnings);
        Assert.Equal($"AutoTrader returned {(int)status} ({status}).", exception.Message);
    }

    [Fact]
    public async Task Keeps_the_status_when_an_error_has_an_unknown_encoding()
    {
        var (service, _) = TestService.Create("{}", HttpStatusCode.BadGateway, "text/html; charset=utf8");

        var exception = await Assert.ThrowsAsync<AutoTraderRequestException>(() => service.GetVehicleDataAsync(1, "AB12CDE"));

        Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
        Assert.Empty(exception.Warnings);
    }

    [Fact]
    public async Task Throws_when_a_successful_response_has_an_unknown_encoding()
    {
        var (service, _) = TestService.Create(
            TestJson.Quote("{'results':[]}"),
            contentType: "application/json; charset=utf8");

        var exception = await Assert.ThrowsAsync<AutoTraderResponseException>(() => service.GetVehicleDataAsync(1, "AB12CDE"));

        Assert.NotNull(exception.InnerException);
    }

    private static Task<VehicleListResult> LookUpAsync(string? body, HttpStatusCode status = HttpStatusCode.OK)
    {
        var (service, _) = TestService.Create(body is null ? null : TestJson.Quote(body), status);

        return service.GetVehicleDataAsync(1, "AB12CDE");
    }
}
