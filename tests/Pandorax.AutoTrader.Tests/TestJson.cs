namespace Pandorax.AutoTrader.Tests;

internal static class TestJson
{
    /// <summary>
    /// Lets tests write JSON with single quotes, which is easier to read than escaped double quotes.
    /// </summary>
    public static string Quote(string json) => json.Replace('\'', '"');
}
