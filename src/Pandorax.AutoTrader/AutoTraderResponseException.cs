namespace Pandorax.AutoTrader;

/// <summary>
/// Thrown when AutoTrader accepts a request, but its response isn't in a format this package can read.
/// </summary>
public class AutoTraderResponseException : Exception
{
    public AutoTraderResponseException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
