using Newtonsoft.Json;
using Pandorax.AutoTrader.Api.Notifications;

namespace Pandorax.AutoTrader.Converters;

internal class StockEventSourceConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(StockEventSource) || objectType == typeof(StockEventSource?);
    }

    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        return (string?)reader.Value switch
        {
            null => null,
            "AT_CONNECT" => StockEventSource.AtConnect,
            "PORTAL" => StockEventSource.Portal,
            "FEED" => StockEventSource.Feed,
            "OTHER" => StockEventSource.Other,

            // A new source shouldn't stop the rest of the notification being read.
            _ => StockEventSource.Unknown,
        };
    }

    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        writer.WriteValue(value switch
        {
            null => null,
            StockEventSource.Unknown => "UNKNOWN",
            StockEventSource.AtConnect => "AT_CONNECT",
            StockEventSource.Portal => "PORTAL",
            StockEventSource.Feed => "FEED",
            StockEventSource.Other => "OTHER",
            _ => throw new ArgumentOutOfRangeException(nameof(value), "Cannot marshal type StockEventSource"),
        });
    }
}
