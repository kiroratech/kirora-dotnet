using Kirora.Http;

namespace Kirora;

/// <summary>Per-call settings that override the client's <see cref="KiroraOptions"/> for one operation.</summary>
public sealed class KiroraRequestOptions
{
    /// <summary>
    /// The <c>Idempotency-Key</c> for operations that support one (8–255 characters). The SDK generates a key when this is null.
    /// Reuse a key only to retry the same operation with the same body.
    /// </summary>
    public string? IdempotencyKey { get; init; }

    /// <summary>Overrides <see cref="KiroraOptions.RequestTimeout"/> for each attempt of this call.</summary>
    public TimeSpan? RequestTimeout { get; init; }

    /// <summary>Overrides <see cref="KiroraOptions.MaxRetries"/> for this call, from 0 to 10.</summary>
    public int? MaxRetries { get; init; }

    /// <summary>Receives the status, request ID and rate-limit details of every HTTP attempt, including refused ones.</summary>
    public Action<KiroraResponseMetadata>? ResponseReceived { get; init; }

    internal void Validate()
    {
        if (RequestTimeout is { } timeout) KiroraOptions.ValidateTimeout(timeout, nameof(RequestTimeout));
        if (MaxRetries is { } retries) KiroraOptions.ValidateRetries(retries, nameof(MaxRetries));
    }
}
