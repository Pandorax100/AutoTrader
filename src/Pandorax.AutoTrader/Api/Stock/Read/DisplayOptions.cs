using Newtonsoft.Json;

namespace Pandorax.AutoTrader.Api.Stock.Read;

public class DisplayOptions
{
    [JsonProperty("excludeBodyCondition")]
    public bool ExcludeBodyCondition { get; set; }

    [JsonProperty("excludeInteriorDetails")]
    public bool ExcludeInteriorDetails { get; set; }

    [JsonProperty("excludeMot")]
    public bool ExcludeMot { get; set; }

    [JsonProperty("excludeOwners")]
    public bool? ExcludeOwners { get; set; }

    [JsonProperty("excludeStrapline")]
    public bool ExcludeStrapline { get; set; }

    [JsonProperty("excludeTyreCondition")]
    public bool ExcludeTyreCondition { get; set; }

    [JsonProperty("excludeWarranty")]
    public bool ExcludeWarranty { get; set; }
}
