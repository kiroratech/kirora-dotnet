using System.Net;
using System.Text.Json;
using Kirora.Http;
using Kirora.Models;

namespace Kirora.Exceptions;

/// <summary>
/// The API refused the request with an error response. Subclasses identify common statuses;
/// branch on <see cref="Code"/> for specific errors. Unknown future codes are preserved.
/// </summary>
public class KiroraApiException : KiroraException
{
    /// <summary>The API error code, such as <c>NOT_FOUND</c> or <c>VALIDATION_ERROR</c>.</summary>
    public string Code { get; }
    /// <summary>The HTTP status code of the response.</summary>
    public HttpStatusCode StatusCode => Metadata.StatusCode;
    /// <summary>The request ID. Include it when contacting Kirora support.</summary>
    public string? RequestId => Metadata.RequestId;
    /// <summary>The status, request ID, retry and rate-limit details of the response.</summary>
    public KiroraResponseMetadata Metadata { get; }
    /// <summary>Field-level validation errors, or an empty list.</summary>
    public IReadOnlyList<FieldError> Errors { get; }
    /// <summary>Structured details for the error code, when the API supplies them.</summary>
    public JsonElement? Details { get; }

    internal KiroraApiException(string code, string message, KiroraResponseMetadata metadata,
        IReadOnlyList<FieldError> errors, JsonElement? details) : base(message)
    {
        Code = code; Metadata = metadata; Errors = errors; Details = details;
    }

    internal static KiroraApiException Create(string code, string message, KiroraResponseMetadata metadata,
        IReadOnlyList<FieldError> errors, JsonElement? details) => code is "VALIDATION_ERROR" or "DRAFT_INCOMPLETE"
        ? new KiroraValidationException(code, message, metadata, errors, details)
        : metadata.StatusCode switch
        {
            HttpStatusCode.Unauthorized => new KiroraAuthenticationException(code, message, metadata, errors, details),
            HttpStatusCode.Forbidden => new KiroraForbiddenException(code, message, metadata, errors, details),
            HttpStatusCode.NotFound => new KiroraNotFoundException(code, message, metadata, errors, details),
            HttpStatusCode.Conflict => new KiroraConflictException(code, message, metadata, errors, details),
            HttpStatusCode.TooManyRequests => new KiroraRateLimitException(code, message, metadata, errors, details),
            _ => new KiroraApiException(code, message, metadata, errors, details)
        };
}

/// <summary>The API key is missing, invalid, revoked or expired (HTTP 401).</summary>
public sealed class KiroraAuthenticationException : KiroraApiException
{
    internal KiroraAuthenticationException(string c, string m, KiroraResponseMetadata r, IReadOnlyList<FieldError> e, JsonElement? d) : base(c, m, r, e, d) { }
}

/// <summary>The key may not perform this operation (HTTP 403), for example because of a missing scope, plan limit or workspace state.</summary>
public sealed class KiroraForbiddenException : KiroraApiException
{
    internal KiroraForbiddenException(string c, string m, KiroraResponseMetadata r, IReadOnlyList<FieldError> e, JsonElement? d) : base(c, m, r, e, d) { }
}

/// <summary>The resource does not exist in this workspace (HTTP 404).</summary>
public sealed class KiroraNotFoundException : KiroraApiException
{
    internal KiroraNotFoundException(string c, string m, KiroraResponseMetadata r, IReadOnlyList<FieldError> e, JsonElement? d) : base(c, m, r, e, d) { }
}

/// <summary>The request conflicts with the resource's current state, or an idempotency key is in use (HTTP 409).</summary>
public sealed class KiroraConflictException : KiroraApiException
{
    internal KiroraConflictException(string c, string m, KiroraResponseMetadata r, IReadOnlyList<FieldError> e, JsonElement? d) : base(c, m, r, e, d) { }
}

/// <summary>The rate limit was exceeded (HTTP 429). <see cref="KiroraResponseMetadata.RetryAfter"/> says when to try again.</summary>
public sealed class KiroraRateLimitException : KiroraApiException
{
    internal KiroraRateLimitException(string c, string m, KiroraResponseMetadata r, IReadOnlyList<FieldError> e, JsonElement? d) : base(c, m, r, e, d) { }
}

/// <summary>The request failed validation (<c>VALIDATION_ERROR</c> or <c>DRAFT_INCOMPLETE</c>). See <see cref="KiroraApiException.Errors"/>.</summary>
public sealed class KiroraValidationException : KiroraApiException
{
    internal KiroraValidationException(string c, string m, KiroraResponseMetadata r, IReadOnlyList<FieldError> e, JsonElement? d) : base(c, m, r, e, d) { }
}
