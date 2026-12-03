namespace Kirora;

/// <summary>Configures a <see cref="KiroraClient"/>. The client copies and validates these values when it is created.</summary>
public sealed class KiroraOptions
{
    internal const string ApiKeyEnvironmentVariable = "KIRORA_API_KEY";
    internal const string BaseAddressEnvironmentVariable = "KIRORA_BASE_URL";
    /// <summary>The production API origin, <c>https://api.kirora.io/</c>.</summary>
    public static readonly Uri DefaultBaseAddress = new("https://api.kirora.io/");

    private string? _apiKey;
    private Uri? _baseAddress;

    /// <summary>
    /// Your server API key. When not set, the client reads the <c>KIRORA_API_KEY</c> environment variable;
    /// an empty value is an error. Keep it in configuration or a secret store and never log it.
    /// </summary>
    public string ApiKey
    {
        get => _apiKey ?? string.Empty;
        set => _apiKey = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The API origin, without <c>/v1</c>. Must be HTTPS; loopback HTTP is allowed for local tests.
    /// When not set, the client uses <c>KIRORA_BASE_URL</c> if present, otherwise <see cref="DefaultBaseAddress"/>
    /// (which this property returns until you set it).
    /// </summary>
    public Uri BaseAddress
    {
        get => _baseAddress ?? DefaultBaseAddress;
        set => _baseAddress = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>A partner tenant's external ID, sent as the <c>Kirora-Workspace</c> header. Null uses the key's own workspace.</summary>
    public string? WorkspaceExternalId { get; set; }

    /// <summary>Limits each HTTP attempt, including reading the response body. Defaults to 30 seconds.</summary>
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Retries allowed after the first attempt, from 0 to 10. Defaults to 3; set 0 to disable retries.</summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>The longest wait between attempts. A longer server <c>Retry-After</c> stops retrying. Defaults to 30 seconds.</summary>
    public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>The largest JSON or error response the client buffers, in bytes. Defaults to 4 MiB. Streamed CSV downloads are not limited.</summary>
    public int MaxResponseBytes { get; set; } = 4 * 1024 * 1024;

    internal KiroraOptions Snapshot()
    {
        var apiKey = _apiKey ?? Environment.GetEnvironmentVariable(ApiKeyEnvironmentVariable)?.Trim();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException($"An API key is required: set {nameof(KiroraOptions)}.{nameof(ApiKey)} or the {ApiKeyEnvironmentVariable} environment variable.", nameof(ApiKey));
        if (apiKey.Any(char.IsWhiteSpace) || apiKey.Any(char.IsControl))
            throw new ArgumentException("The API key must not contain whitespace or control characters.", nameof(ApiKey));
        var baseAddress = _baseAddress;
        var baseAddressSource = nameof(BaseAddress);
        if (baseAddress is null && Environment.GetEnvironmentVariable(BaseAddressEnvironmentVariable) is { Length: > 0 } fromEnvironment)
        {
            if (!Uri.TryCreate(fromEnvironment.Trim(), UriKind.Absolute, out baseAddress))
                throw new ArgumentException($"{BaseAddressEnvironmentVariable} must be an absolute HTTPS origin.", nameof(BaseAddress));
            baseAddressSource = BaseAddressEnvironmentVariable;
        }
        baseAddress ??= DefaultBaseAddress;
        if (!baseAddress.IsAbsoluteUri ||
            !(baseAddress.Scheme == Uri.UriSchemeHttps || baseAddress.Scheme == Uri.UriSchemeHttp && baseAddress.IsLoopback) ||
            !string.IsNullOrEmpty(baseAddress.UserInfo) || !string.IsNullOrEmpty(baseAddress.Query) ||
            !string.IsNullOrEmpty(baseAddress.Fragment) || baseAddress.AbsolutePath != "/")
            throw new ArgumentException($"{baseAddressSource} must be an HTTPS origin without a path, query or fragment (do not include /v1). Loopback HTTP is allowed for testing.", nameof(BaseAddress));
        if (WorkspaceExternalId is not null && (WorkspaceExternalId.Length is < 1 or > 128 ||
            WorkspaceExternalId.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '.' and not '_' and not ':' and not '-')))
            throw new ArgumentException("WorkspaceExternalId must be 1–128 characters of letters, digits, '.', '_', ':' or '-'.", nameof(WorkspaceExternalId));
        ValidateTimeout(RequestTimeout, nameof(RequestTimeout));
        ValidateRetries(MaxRetries, nameof(MaxRetries));
        if (MaxRetryDelay < TimeSpan.Zero || MaxRetryDelay.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(MaxRetryDelay), MaxRetryDelay, "MaxRetryDelay must be zero or positive.");
        if (MaxResponseBytes is < 1 or > 64 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(MaxResponseBytes), MaxResponseBytes, "MaxResponseBytes must be between 1 byte and 64 MiB.");
        return new KiroraOptions
        {
            ApiKey = apiKey, BaseAddress = baseAddress, WorkspaceExternalId = WorkspaceExternalId,
            RequestTimeout = RequestTimeout, MaxRetries = MaxRetries,
            MaxRetryDelay = MaxRetryDelay, MaxResponseBytes = MaxResponseBytes
        };
    }

    internal static void ValidateTimeout(TimeSpan value, string name)
    {
        if (value <= TimeSpan.Zero || value.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be positive.");
    }

    internal static void ValidateRetries(int value, string name)
    {
        if (value is < 0 or > 10) throw new ArgumentOutOfRangeException(name, value, $"{name} must be between 0 and 10.");
    }
}
