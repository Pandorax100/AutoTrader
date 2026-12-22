using Newtonsoft.Json;
using Pandorax.AutoTrader.Api.MotTests;
using Pandorax.AutoTrader.Api.Stock.Common;
using Pandorax.AutoTrader.Api.VehicleCheck;

namespace Pandorax.AutoTrader.Api.Vehicles;

public class VehicleResult
{
    [JsonProperty("vehicle")]
    public Vehicle Vehicle { get; set; } = null!;

    [JsonProperty("check")]
    public BasicVehicleCheck? Check { get; set; }

    [JsonProperty("warnings")]
    public List<AutoTraderWarning>? Warnings { get; set; }

    [JsonProperty("features")]
    public List<Feature>? Features { get; set; }

    [JsonProperty("motTests")]
    public List<MotTest>? MotTests { get; set; }
}
