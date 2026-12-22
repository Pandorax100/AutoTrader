using Newtonsoft.Json;
using Pandorax.AutoTrader.Api.Stock.Common;

namespace Pandorax.AutoTrader.Api.Stock.Read;

public class StockListResult
{
    [JsonProperty("results")]
    public List<AutoTraderVehicleData> Results { get; set; } = new();

    [JsonProperty("totalResults")]
    public long TotalResults { get; set; }

    /// <summary>
    /// Gets or sets warnings about the whole request. Warnings about one vehicle are on its result.
    /// </summary>
    [JsonProperty("warnings")]
    public List<AutoTraderWarning>? Warnings { get; set; }
}
