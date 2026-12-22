using Newtonsoft.Json;
using Pandorax.AutoTrader.Converters;

namespace Pandorax.AutoTrader.Api.Notifications;
[JsonConverter(typeof(StockEventSourceConverter))]
public enum StockEventSource
{
    /// <summary>
    /// AutoTrader doesn't know the source, or sent one that this package doesn't recognise.
    /// </summary>
    Unknown,
    AtConnect,
    Portal,
    Feed,
    Other,
}
