using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pandorax.AutoTrader.Api.Stock.Common;
using Pandorax.AutoTrader.Api.Vehicles;

namespace Pandorax.AutoTrader.Serializer;

/// <summary>
/// Reads vehicle lookup responses, and reports a changed layout as an error instead of an empty result.
/// </summary>
/// <remarks>
/// Exception messages must not include values from the response, because apps may log them.
/// </remarks>
internal static class VehicleResponseReader
{
    private const string ErrorPrefix = "AutoTrader's response couldn't be read: ";

    public static async Task<VehicleListResult> ReadAsync(HttpContent content)
    {
        try
        {
            string json = await content.ReadAsStringAsync();

            CheckLayout(JObject.Parse(json));

            // Deserialize the original text, because the JObject may already have converted its dates.
            return AutoTraderJsonSerializer.Deserialize<VehicleListResult>(json)!;
        }
        catch (Exception exception) when (IsReadError(exception))
        {
            throw new AutoTraderResponseException(
                ErrorPrefix + "it wasn't valid JSON or had an unexpected value.",
                exception);
        }
    }

    /// <summary>
    /// Reads the warnings from an error response, or returns an empty list if there are none that can be read.
    /// </summary>
    public static async Task<IReadOnlyList<AutoTraderWarning>> ReadWarningsAsync(HttpContent content)
    {
        try
        {
            string body = await content.ReadAsStringAsync();

            return JObject.Parse(body)["warnings"] is JArray warnings
                ? warnings.OfType<JObject>().Select(x => x.ToObject<AutoTraderWarning>()!).ToList()
                : Array.Empty<AutoTraderWarning>();
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            return Array.Empty<AutoTraderWarning>();
        }
    }

    private static void CheckLayout(JObject response)
    {
        if (response["results"] is not JArray results)
        {
            throw new AutoTraderResponseException(ErrorPrefix + "'results' was missing or wasn't a list.");
        }

        if (results.Any(x => x is not JObject result || result["vehicle"] is not JObject))
        {
            throw new AutoTraderResponseException(ErrorPrefix + "a result had no 'vehicle'.");
        }
    }

    // HttpContent throws InvalidOperationException if it doesn't recognise the response's encoding.
    // Newtonsoft.Json doesn't wrap exceptions from this package's converters, which throw the last four types.
    private static bool IsReadError(Exception exception)
    {
        return exception is JsonException
            or InvalidOperationException
            or ArgumentException
            or FormatException
            or InvalidCastException
            or OverflowException;
    }
}
