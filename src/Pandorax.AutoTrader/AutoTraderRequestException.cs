using System.Net;
using Pandorax.AutoTrader.Api.Stock.Common;

namespace Pandorax.AutoTrader;

/// <summary>
/// Thrown when AutoTrader rejects a request or fails to handle it.
/// </summary>
public class AutoTraderRequestException : HttpRequestException
{
    public AutoTraderRequestException(HttpStatusCode statusCode, IReadOnlyList<AutoTraderWarning> warnings)
        : base(CreateMessage(statusCode, warnings), null, statusCode)
    {
        Warnings = warnings;
    }

    /// <summary>
    /// Gets the reasons AutoTrader gave. This is empty if the response had none that could be read.
    /// </summary>
    public IReadOnlyList<AutoTraderWarning> Warnings { get; }

    private static string CreateMessage(HttpStatusCode statusCode, IReadOnlyList<AutoTraderWarning> warnings)
    {
        ArgumentNullException.ThrowIfNull(warnings);

        string summary = $"AutoTrader returned {(int)statusCode} ({statusCode})";
        string reasons = string.Join("; ", warnings.Select(x => x.Message).Where(x => !string.IsNullOrWhiteSpace(x)));

        return reasons.Length == 0 ? $"{summary}." : $"{summary}: {reasons}";
    }
}
