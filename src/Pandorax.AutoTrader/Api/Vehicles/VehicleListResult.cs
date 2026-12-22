using Newtonsoft.Json;
using Pandorax.AutoTrader.Api.Stock.Common;

namespace Pandorax.AutoTrader.Api.Vehicles;

public class VehicleListResult
{
    /// <summary>
    /// Gets or sets the vehicles found. This is empty if AutoTrader has no matching vehicle.
    /// </summary>
    [JsonProperty("results")]
    public List<VehicleResult> Results { get; set; } = new();

    [JsonProperty("totalResults")]
    public long TotalResults { get; set; }

    /// <summary>
    /// Gets or sets warnings about the whole request. Warnings about one vehicle are on its result.
    /// </summary>
    [JsonProperty("warnings")]
    public List<AutoTraderWarning>? Warnings { get; set; }
}
