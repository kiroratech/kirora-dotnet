namespace Kirora.Exceptions;

/// <summary>
/// The base type of every exception the SDK throws for a failed call: API refusals, network failures,
/// timeouts and invalid responses. Argument validation still throws <see cref="ArgumentException"/>.
/// </summary>
public abstract class KiroraException : Exception
{
    private protected KiroraException(string message, Exception? innerException = null) : base(message, innerException) { }
}
