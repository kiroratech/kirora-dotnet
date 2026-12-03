using Kirora.Http;
using Kirora.Models;
using Kirora.Resources;

namespace Kirora;

/// <summary>
/// The entry point to the Kirora API. Create one client and reuse it; it is safe to use concurrently.
/// </summary>
/// <example>
/// <code>
/// var kirora = new KiroraClient(); // Reads KIRORA_API_KEY.
/// var contact = await kirora.Contacts.IdentifyAsync(new IdentifyContactInput { ExternalId = "user-123" });
/// </code>
/// </example>
public sealed class KiroraClient
{
    // One process-wide connection pool for clients that don't supply an HttpClient. Rotating pooled
    // connections picks up DNS changes; redirects and cookies stay off so credentials never leave the origin.
    private static readonly Lazy<HttpClient> SharedHttpClient = new(() => new HttpClient(CreateHandler())
    {
        Timeout = Timeout.InfiniteTimeSpan
    });

    private readonly HttpClient _httpClient;
    private readonly KiroraOptions _options;
    private readonly KiroraHttpTransport _transport;

    /// <summary>Identify, retrieve, update, merge, export and delete contacts, and manage their devices and preferences.</summary>
    public ContactsResource Contacts { get; }
    /// <summary>Create lists and manage their membership.</summary>
    public ListsResource Lists { get; }
    /// <summary>Track events individually or in batches, and read event history and analytics.</summary>
    public EventsResource Events { get; }
    /// <summary>Send transactional messages individually or in batches, and cancel scheduled ones.</summary>
    public TransactionalResource Transactional { get; }
    /// <summary>Inspect sent messages and export message history.</summary>
    public MessagesResource Messages { get; }

    /// <summary>Operations on assets.</summary>
    public AssetsResource Assets { get; }

    /// <summary>Operations on attributes.</summary>
    public AttributesResource Attributes { get; }

    /// <summary>Operations on campaigns.</summary>
    public CampaignsResource Campaigns { get; }

    /// <summary>Operations on conversion goals.</summary>
    public ConversionGoalsResource ConversionGoals { get; }

    /// <summary>Operations on embed sessions.</summary>
    public EmbedSessionsResource EmbedSessions { get; }

    /// <summary>Operations on forms.</summary>
    public FormsResource Forms { get; }

    /// <summary>Operations on journeys.</summary>
    public JourneysResource Journeys { get; }

    /// <summary>Details of the calling API key and its workspace.</summary>
    public MeResource Me { get; }

    /// <summary>Operations on push projects.</summary>
    public PushProjectsResource PushProjects { get; }

    /// <summary>Operations on reports.</summary>
    public ReportsResource Reports { get; }

    /// <summary>Operations on segments.</summary>
    public SegmentsResource Segments { get; }

    /// <summary>Operations on senders.</summary>
    public SendersResource Senders { get; }

    /// <summary>Operations on sending domains.</summary>
    public SendingDomainsResource SendingDomains { get; }

    /// <summary>Operations on shared blocks.</summary>
    public SharedBlocksResource SharedBlocks { get; }

    /// <summary>Inspect the workspace's SMS provider connections.</summary>
    public SmsConnectionsResource SmsConnections { get; }

    /// <summary>List the SMS senders and sender groups a message can send from.</summary>
    public SmsSendersResource SmsSenders { get; }

    /// <summary>Operations on suppressions.</summary>
    public SuppressionsResource Suppressions { get; }

    /// <summary>Operations on tags.</summary>
    public TagsResource Tags { get; }

    /// <summary>Operations on templates.</summary>
    public TemplatesResource Templates { get; }

    /// <summary>Operations on topics.</summary>
    public TopicsResource Topics { get; }

    /// <summary>Operations on webhooks.</summary>
    public WebhooksResource Webhooks { get; }

    /// <summary>Operations on workspaces.</summary>
    public WorkspacesResource Workspaces { get; }

    /// <summary>Creates a client that reads its API key from the <c>KIRORA_API_KEY</c> environment variable.</summary>
    /// <exception cref="ArgumentException">No API key is configured, or an environment value is invalid.</exception>
    public KiroraClient() : this(new KiroraOptions()) { }

    /// <summary>Creates a client with the given API key.</summary>
    /// <param name="apiKey">Your server API key. Never put it in source code or logs.</param>
    public KiroraClient(string apiKey) : this(new KiroraOptions { ApiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey)) }) { }

    /// <summary>Creates a client with the given options, using a shared connection pool.</summary>
    public KiroraClient(KiroraOptions options) : this(SharedHttpClient.Value, options) { }

    /// <summary>Creates a client that sends requests through your own <see cref="HttpClient"/>, for example in tests.</summary>
    /// <remarks>
    /// You keep ownership of <paramref name="httpClient"/>: reuse it and dispose it yourself. Disable automatic redirects on its
    /// handler so credentials are never forwarded to another origin. Its <see cref="HttpClient.Timeout"/> can shorten
    /// <see cref="KiroraOptions.RequestTimeout"/>. In ASP.NET Core, use <c>services.AddKirora()</c> instead.
    /// </remarks>
    public KiroraClient(HttpClient httpClient, KiroraOptions options)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);
        _httpClient = httpClient;
        _options = options.Snapshot();
        _transport = new KiroraHttpTransport(httpClient, _options);
        Workspaces = new WorkspacesResource(_transport);
        Webhooks = new WebhooksResource(_transport);
        Topics = new TopicsResource(_transport);
        Templates = new TemplatesResource(_transport);
        Tags = new TagsResource(_transport);
        Suppressions = new SuppressionsResource(_transport);
        SmsConnections = new SmsConnectionsResource(_transport);
        SmsSenders = new SmsSendersResource(_transport);
        SharedBlocks = new SharedBlocksResource(_transport);
        SendingDomains = new SendingDomainsResource(_transport);
        Senders = new SendersResource(_transport);
        Segments = new SegmentsResource(_transport);
        Reports = new ReportsResource(_transport);
        PushProjects = new PushProjectsResource(_transport);
        Me = new MeResource(_transport);
        Journeys = new JourneysResource(_transport);
        Forms = new FormsResource(_transport);
        EmbedSessions = new EmbedSessionsResource(_transport);
        ConversionGoals = new ConversionGoalsResource(_transport);
        Campaigns = new CampaignsResource(_transport);
        Attributes = new AttributesResource(_transport);
        Assets = new AssetsResource(_transport);
        Contacts = new ContactsResource(_transport);
        Lists = new ListsResource(_transport);
        Events = new EventsResource(_transport);
        Transactional = new TransactionalResource(_transport);
        Messages = new MessagesResource(_transport);
    }

    /// <summary>Checks the calling key and returns its workspace and permissions, using GET /v1/me.</summary>
    public Task<ApiCaller> GetMeAsync(CancellationToken cancellationToken = default) =>
        _transport.GetDataAsync("/v1/me", KiroraJsonContext.Default.ApiCaller, cancellationToken);

    /// <summary>Returns a client that acts on a partner tenant's workspace, sharing this client's connections.</summary>
    /// <param name="externalId">The tenant workspace's external ID, sent as the <c>Kirora-Workspace</c> header.</param>
    public KiroraClient ForWorkspace(string externalId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(externalId);
        var options = _options.Snapshot();
        options.WorkspaceExternalId = externalId;
        return new KiroraClient(_httpClient, options);
    }

    internal static SocketsHttpHandler CreateHandler() => new()
    {
        AllowAutoRedirect = false,
        UseCookies = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    };
}
