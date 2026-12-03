using Kirora.Http;

namespace Kirora.Exceptions;

/// <summary>
/// The request failed before a complete response arrived, for example a DNS, TLS or connection failure.
/// A write may still have run on the server; check its outcome before retrying it yourself.
/// </summary>
public class KiroraTransportException : KiroraException
{
    internal KiroraTransportException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>An attempt exceeded <see cref="KiroraOptions.RequestTimeout"/>. Cancelling your own token throws <see cref="OperationCanceledException"/> instead.</summary>
public sealed class KiroraTimeoutException : KiroraTransportException
{
    internal KiroraTimeoutException(Exception innerException) : base("The Kirora request timed out.", innerException) { }
}

/// <summary>The API responded, but the response was too large, malformed or did not match the API contract.</summary>
public sealed class KiroraInvalidResponseException : KiroraException
{
    /// <summary>The status, request ID and rate-limit details of the response. Include the request ID when reporting the problem.</summary>
    public KiroraResponseMetadata Metadata { get; }

    internal KiroraInvalidResponseException(string message, KiroraResponseMetadata metadata, Exception? innerException = null)
        : base(message, innerException) => Metadata = metadata;
}
