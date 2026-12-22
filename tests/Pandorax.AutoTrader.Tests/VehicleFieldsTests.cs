using Pandorax.AutoTrader.Api.Vehicles;
using Xunit;

namespace Pandorax.AutoTrader.Tests;

public class VehicleFieldsTests
{
    [Fact]
    public async Task Reads_the_added_vehicle_fields()
    {
        VehicleResult result = await ReadResultAsync(
            "{'vehicle':{'badgeEngineSizeCC':124.5,'chargePortLocation':'Rear - Right','mvrisCode':'TEST1',"
            + "'vehicleExciseDutyWithoutSupplementGBP':180,"
            + "'manufacturerWarrantyCorrosionDurationYears':12,"
            + "'manufacturerWarrantyPaintworkDurationYears':3,"
            + "'manufacturerWarrantyStandardDurationYears':5,"
            + "'manufacturerWarrantyStandardDistanceMiles':60000,"
            + "'manufacturerWarrantyBatteryDurationYears':8,"
            + "'manufacturerWarrantyBatteryDistanceMiles':100000}}");

        Vehicle vehicle = result.Vehicle;
        Assert.Equal(124.5, vehicle.BadgeEngineSizeCC);
        Assert.Equal("Rear - Right", vehicle.ChargePortLocation);
        Assert.Equal("TEST1", vehicle.MvrisCode);
        Assert.Equal(180, vehicle.VehicleExciseDutyWithoutSupplementGbp);
        Assert.Equal(12, vehicle.ManufacturerWarrantyCorrosionDurationYears);
        Assert.Equal(3, vehicle.ManufacturerWarrantyPaintworkDurationYears);
        Assert.Equal(5, vehicle.ManufacturerWarrantyStandardDurationYears);
        Assert.Equal(60000, vehicle.ManufacturerWarrantyStandardDistanceMiles);
        Assert.Equal(8, vehicle.ManufacturerWarrantyBatteryDurationYears);
        Assert.Equal(100000, vehicle.ManufacturerWarrantyBatteryDistanceMiles);
    }

    [Theory]
    [InlineData("{'vehicle':{'firstRegistrationDate':null}}")]
    [InlineData("{'vehicle':{}}")]
    public async Task Leaves_an_unknown_registration_date_empty(string json)
    {
        VehicleResult result = await ReadResultAsync(json);

        // Boxed so this compares with null whether or not the property is nullable.
        Assert.Null((object?)result.Vehicle.FirstRegistrationDate);
    }

    [Fact]
    public async Task Reads_the_added_feature_fields()
    {
        VehicleResult result = await ReadResultAsync(
            "{'vehicle':{},'features':[{'name':'Paint','factoryCodes':['AB123','CD456'],'rarityRating':'Rare',"
            + "'valueRating':'High Value','finish':'Bi-Tone','genericFinish':'Metallic'}]}");

        Feature feature = Assert.Single(result.Features!);
        Assert.Equal(new[] { "AB123", "CD456" }, feature.FactoryCodes);
        Assert.Equal("Rare", feature.RarityRating);
        Assert.Equal("High Value", feature.ValueRating);
        Assert.Equal("Bi-Tone", feature.Finish);
        Assert.Equal("Metallic", feature.GenericFinish);
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("null", null)]
    public async Task Reads_whether_an_mot_comment_is_dangerous(string json, bool? expected)
    {
        VehicleResult result = await ReadResultAsync(
            "{'vehicle':{},'motTests':[{'rfrAndComments':[{'type':'FAIL','text':'Worn tyre','dangerous':" + json + "}]}]}");

        Assert.Equal(expected, Assert.Single(Assert.Single(result.MotTests!).Comments).Dangerous);
    }

    [Fact]
    public async Task Allows_nulls_in_a_vehicle_check()
    {
        VehicleResult result = await ReadResultAsync(
            "{'vehicle':{},'check':{'scrapped':null,'stolen':null,'imported':null,'exported':null}}");

        Assert.Null(result.Check!.Scrapped);
        Assert.Null(result.Check.Stolen);
        Assert.Null(result.Check.Imported);
        Assert.Null(result.Check.Exported);
    }

    [Fact]
    public async Task Requests_only_the_chosen_options()
    {
        var (service, handler) = TestService.Create(TestJson.Quote("{'results':[]}"));

        await service.GetVehicleDataAsync(1, "AB12 CDE", includeFeatures: true);

        Assert.Equal(
            "/vehicles?advertiserId=1&registration=AB12CDE&features=true",
            handler.LastRequest!.RequestUri!.PathAndQuery);
    }

    [Fact]
    public async Task Requests_the_full_check_only_when_asked()
    {
        var (service, handler) = TestService.Create(TestJson.Quote("{'results':[]}"));

        await service.GetVehicleDataAsync(1, "AB12CDE", includeFullVehicleCheck: true);

        Assert.Equal(
            "/vehicles?advertiserId=1&registration=AB12CDE&fullVehicleCheck=true",
            handler.LastRequest!.RequestUri!.PathAndQuery);
    }

    private static async Task<VehicleResult> ReadResultAsync(string result)
    {
        var (service, _) = TestService.Create(TestJson.Quote("{'results':[" + result + "],'totalResults':1}"));

        return Assert.Single((await service.GetVehicleDataAsync(1, "AB12CDE")).Results);
    }
}
