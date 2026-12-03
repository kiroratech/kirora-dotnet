# Kirora .NET SDK

Use the Kirora API from .NET to manage contacts and lists, track events, and send campaigns
and transactional messages by email, push and SMS.

[API reference](https://kirora.io/docs/api/reference) ·
[Usage guide](docs/SDK-USAGE.md) · [Examples](examples) · [Changelog](CHANGELOG.md)

- Typed models and methods for every operation in Kirora's OpenAPI specification.
- Automatic pagination and retries, with idempotency keys for supported operations.
- ASP.NET Core and worker integration through `IHttpClientFactory`.
- Async throughout, with `CancellationToken` support, nullable annotations and trimming-friendly serialization.

## Contents

- [Installation](#installation)
- [Quickstart](#quickstart)
- [Usage](#usage)
- [Pagination](#pagination)
- [Errors](#errors)
- [Configuration](#configuration)
- [ASP.NET Core and workers](#aspnet-core-and-workers)
- [Retries and idempotency](#retries-and-idempotency)
- [Testing your code](#testing-your-code)
- [Compatibility](#compatibility) and [help](#help-and-contributing)

## Installation

Requires **.NET 8 or later**.

```sh
dotnet add package Kirora
```

Create an API key in the Kirora dashboard and set it in your server's environment:

```sh
export KIRORA_API_KEY="your_api_key"
```

Keep the key on your server, in configuration or a secret store. Never put it in source code,
client apps or logs.

## Quickstart

This console app checks your key and prints the workspace it belongs to. It reads
`KIRORA_API_KEY`, and doesn't change any data.

<!-- example: console -->
```csharp
using Kirora;

var kirora = new KiroraClient(); // Reads KIRORA_API_KEY.

var caller = await kirora.GetMeAsync();
Console.WriteLine($"Connected to workspace {caller.Workspace.Name}.");
```

Run it with `dotnet run`. Create one `KiroraClient` and reuse it: it's safe to use
concurrently and shares a connection pool.

## Usage

The snippets below assume a `kirora` client and a `CancellationToken token`. Methods return
the response directly and throw on failure; see [errors](#errors).

### Contacts, events and transactional messages

`IdentifyAsync` creates or updates a contact, matching by external ID, then email, then phone.
Track events against the same external ID, and send a transactional email using a template
from your workspace. Replace `order-receipt` with your template's alias or ID.

<!-- example: resources -->
```csharp
using System.Text.Json;
using Kirora;
using Kirora.Models;

var contact = await kirora.Contacts.IdentifyAsync(new IdentifyContactInput
{
    ExternalId = "user-123",
    Email = "alex@example.com",
}, cancellationToken: token);
Console.WriteLine($"Contact ID: {contact.Data.Id}");

await kirora.Events.TrackAsync(new TrackEventInputByExternalId
{
    ExternalId = "user-123",
    Name = "Order Completed",
    Properties = new Dictionary<string, JsonElement>
    {
        ["orderId"] = JsonSerializer.SerializeToElement("order-123"),
        ["total"] = JsonSerializer.SerializeToElement(49.99m),
    },
}, new KiroraRequestOptions { IdempotencyKey = "order-123-completed" }, token);

SendTransactionalInputEmail email = new SendTransactionalInputEmailStoredTemplate { Template = "order-receipt" };
var sent = await kirora.Transactional.SendAsync(new SendTransactionalInput
{
    To = new TransactionalRecipientInputByEmail { Email = "alex@example.com" },
    Data = new Dictionary<string, JsonElement> { ["orderId"] = JsonSerializer.SerializeToElement("order-123") },
    Email = email,
}, new KiroraRequestOptions { IdempotencyKey = "receipt-order-123" }, token);
```

Request types with several shapes, such as `TrackEventInput` and `TransactionalRecipientInput`,
have one class per variant (`...ByExternalId`, `...ByEmail`, `...ByContactId`). Pass the variant
you need. When assigning a variant to an optional property, such as `Email` above, declare it as
the union type first. Optional properties distinguish "not set" from `null`; see
[optional values and unions](docs/SDK-USAGE.md#optional-values-and-unions).

### Resources

Every resource is a property of `KiroraClient`. The main ones are:

| Resource | Use it to |
| --- | --- |
| `Contacts` | Identify, update, merge, export and delete contacts; manage devices, topics and consent. |
| `Events` | Track events individually or in batches, and read event history and analytics. |
| `Transactional` | Send messages individually or in batches; cancel scheduled messages. |
| `Campaigns`, `Journeys` | Create, schedule and send campaigns; manage automated journeys. |
| `Lists`, `Segments` | Manage list membership and dynamic segments. |
| `Templates`, `SharedBlocks`, `Assets` | Manage email templates, reusable blocks and images. |
| `Messages`, `Reports` | Inspect sent messages, export message history and read analytics. |
| `SmsConnections`, `SmsSenders` | Inspect SMS providers and the senders a message can send from. |
| `Suppressions`, `Topics` | Manage suppressed addresses and subscription topics. |
| `Workspaces`, `EmbedSessions` | Manage tenant workspaces with a partner key, and embedded builders. |

[API coverage](docs/API-COVERAGE.md) maps every API operation to its C# method, required
scope and retry policy.

## Pagination

`ListAllAsync` returns an `IAsyncEnumerable` that fetches pages as you iterate:

<!-- example: pagination -->
```csharp
using Kirora;
using Kirora.Models;

await foreach (var contact in kirora.Contacts.ListAllAsync(new ListContactsQuery { Query = "alex" }, cancellationToken: token))
{
    Console.WriteLine(contact.Id);
}

// Or fetch one page and its cursor yourself.
var page = await kirora.Contacts.ListAsync(new ListContactsQuery { Limit = 50 }, cancellationToken: token);
Console.WriteLine(page.Meta.Pagination.NextCursor);
```

Stop iterating to stop fetching. Lists that the API doesn't paginate return their items directly.

## Errors

Every failed call throws a `KiroraException`. API refusals throw `KiroraApiException`, with
subclasses for common statuses. Branch on `Code`, and include `RequestId` when reporting a failure:

<!-- example: errors -->
```csharp
using Kirora;
using Kirora.Exceptions;
using Kirora.Models;

try
{
    var contact = await kirora.Contacts.GetAsync("user-123", new GetContactQuery { IdType = "externalId" }, cancellationToken: token);
    Console.WriteLine(contact.Data.Id);
}
catch (KiroraNotFoundException)
{
    Console.WriteLine("No contact with that external ID.");
}
catch (KiroraApiException error)
{
    Console.Error.WriteLine($"Kirora refused the request: {error.Code} (HTTP {(int)error.StatusCode}, request {error.RequestId}).");
    throw;
}
```

| Exception | Thrown when |
| --- | --- |
| `KiroraApiException` | The API returned an error. Subclasses: `KiroraAuthenticationException` (401), `KiroraForbiddenException` (403), `KiroraNotFoundException` (404), `KiroraConflictException` (409), `KiroraRateLimitException` (429) and `KiroraValidationException`. `Errors` holds field-level validation errors. |
| `KiroraTransportException` | The request failed before a complete response arrived, including a connection dropped while reading it. `KiroraTimeoutException` means an attempt exceeded `RequestTimeout`. |
| `KiroraInvalidResponseException` | The response was too large or didn't match the API contract. |

Invalid arguments, such as a missing required field, throw `ArgumentException` before any
request is sent. Cancelling your own token throws `OperationCanceledException`. Log `Code`,
`StatusCode` and `RequestId` rather than messages and details, which can contain personal data
(see [logging and privacy](docs/SDK-USAGE.md#logging-and-privacy)). See the
[API error codes](https://kirora.io/docs/api/reference/errors).

## Configuration

`new KiroraClient()` reads `KIRORA_API_KEY`. Pass `KiroraOptions` to change other settings; the
API key still comes from `KIRORA_API_KEY` unless you set `ApiKey`:

<!-- example: configuration -->
```csharp
using Kirora;

var client = new KiroraClient(new KiroraOptions
{
    RequestTimeout = TimeSpan.FromSeconds(10),
    MaxRetries = 2,
});

// Override settings for one call.
var lists = await client.Lists.ListAsync(options: new KiroraRequestOptions { MaxRetries = 0, RequestTimeout = TimeSpan.FromSeconds(5) }, cancellationToken: token);
```

| Option | Default | Purpose |
| --- | --- | --- |
| `ApiKey` | `KIRORA_API_KEY` | Authenticate requests. Creating a client throws if no key is available. |
| `BaseAddress` | `KIRORA_BASE_URL` or `https://api.kirora.io` | The API's address, without `/v1`. Must be HTTPS. |
| `RequestTimeout` | 30 seconds | Limit each attempt, including reading the response. |
| `MaxRetries` | `3` | Allow 0–10 retries after the first attempt. |
| `MaxRetryDelay` | 30 seconds | Limit the wait between attempts; a longer `Retry-After` stops retrying. |
| `MaxResponseBytes` | 4 MiB | Limit buffered JSON responses. |
| `WorkspaceExternalId` | None | Act on a partner tenant's workspace. `client.ForWorkspace(id)` does the same per call site. |

Use your `CancellationToken` to limit the **total** time of a call, including retries;
`RequestTimeout` limits each attempt. `KiroraRequestOptions.ResponseReceived` reports the
request ID and rate-limit headers of every attempt.

## ASP.NET Core and workers

`AddKirora` registers `KiroraClient` as a singleton and validates its configuration when the
host starts. Inject it into endpoints, controllers and hosted services:

<!-- example: aspnet -->
```csharp
using Kirora;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddKirora(options =>
{
    // Without Kirora:ApiKey, the SDK reads the KIRORA_API_KEY environment variable.
    if (builder.Configuration["Kirora:ApiKey"] is { } apiKey) options.ApiKey = apiKey;
});

var app = builder.Build();
app.MapGet("/kirora/check", async (KiroraClient kirora, CancellationToken token) =>
{
    var caller = await kirora.GetMeAsync(token);
    return Results.Ok(new { workspace = caller.Workspace.Name });
});
app.Run();
```

`Kirora:ApiKey` can come from `appsettings.json`, user secrets or the `Kirora__ApiKey`
environment variable. Call `services.AddKirora()` without arguments to read `KIRORA_API_KEY`
instead. `AddKirora` returns an `IHttpClientBuilder` for adding your own message handlers. See the
[worker example](examples/Kirora.Worker/Program.cs).

## Retries and idempotency

The SDK retries up to **3 times** by default, with exponential backoff and jitter. It retries
rate limits (429) and, when repeating the operation is safe, network failures and 5xx responses.
Redirects aren't followed, so credentials never leave the API's origin.

For operations that support it, the SDK generates an `Idempotency-Key` and reuses it for its own
retries. Pass a stable `IdempotencyKey`, as in the [usage](#usage) example, to deduplicate retries
from your application, and reuse it only for the same operation and body. See
[retry details](docs/SDK-USAGE.md#retries-and-idempotency) and the
[API idempotency rules](https://kirora.io/docs/api/reference/idempotency).

## Testing your code

Pass an `HttpClient` with your own handler to test code that uses the SDK without calling
the API:

<!-- example: testing -->
```csharp
using System.Net;
using System.Text;
using Kirora;

public sealed class FakeKiroraHandler(string json, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
    }

    public KiroraClient CreateClient() =>
        new(new HttpClient(this), new KiroraOptions { ApiKey = "test-key", MaxRetries = 0 });
}
```

Responses are validated against the API contract, so use realistic JSON, such as the examples
in the [API reference](https://kirora.io/docs/api/reference). Error responses (for example
`{"error":{"code":"NOT_FOUND","message":"..."}}` with status 404) throw the same exceptions as
the real API.

## Compatibility

- **Runtime:** .NET 8 or later. The package targets `net8.0` and works on .NET 9 and 10.
  CI tests Linux, macOS and Windows.
- **Native AOT and trimming:** serialization uses source-generated metadata, and a Native AOT
  smoke test passes on macOS. Other platforms aren't verified yet; see [Native AOT](docs/NATIVE-AOT.md).
- **API and releases:** targets `/v1`. Unknown error codes pass through as strings. Before 1.0,
  minor releases may include breaking changes; review the [changelog](CHANGELOG.md) when upgrading.

## Help and contributing

See [troubleshooting](docs/TROUBLESHOOTING.md) for common problems. For integration help, email
**support@kirora.io**. To report a bug or contribute, see [contributing](CONTRIBUTING.md); to
report a vulnerability, see [security](SECURITY.md).

## License

[MIT](LICENSE)
