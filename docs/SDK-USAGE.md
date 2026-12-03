# Usage guide

Details that go beyond the [README](../README.md).

## Clients and connections

Create one `KiroraClient` and reuse it. Clients created without an `HttpClient` share one
process-wide connection pool, which recycles connections every five minutes so DNS changes are
picked up. `AddKirora` registers a singleton client backed by `IHttpClientFactory`.

If you pass your own `HttpClient`, you keep ownership of it: reuse it, dispose it yourself, and
disable automatic redirects on its handler so your API key is never forwarded to another
origin. Its `Timeout` can shorten `RequestTimeout`; set it to `Timeout.InfiniteTimeSpan` to let
the SDK's settings apply.

The client copies its options when it's created, so changing a `KiroraOptions` object
afterwards has no effect. `ForWorkspace(externalId)` returns a client for a partner tenant's
workspace that shares the same connections.

## Optional values and unions

Request and response properties that the API may omit are `Optional<T>`. A default `Optional<T>`
means "not set" and is left out of the request; assigning a value, including `null` where the
API allows it, sends it. Use this to clear a field:

<!-- example: optional-values -->
```csharp
using Kirora.Models;
using Kirora.Serialization;

await kirora.Contacts.UpdateAsync("user-123", new UpdateContactInput { LastName = new Optional<string?>(null) },
    new UpdateContactQuery { IdType = "externalId" }, cancellationToken: token);
```

Check `IsSet` before reading `Value` on a response property.

Properties and parameters that accept several shapes are unions. Each variant is its own class,
for example `TrackEventInputByExternalId` and `TrackEventInputByEmail` for `TrackEventInput`,
and converts implicitly to the union. C# doesn't chain two implicit conversions, so to assign a
variant to an `Optional<Union>` property, declare it as the union type first:

<!-- example: unions -->
```csharp
using Kirora.Models;

SendTransactionalInputEmail email = new SendTransactionalInputEmailStoredTemplate { Template = "welcome" };
await kirora.Transactional.SendAsync(new SendTransactionalInput
{
    To = new TransactionalRecipientInputByEmail { Email = "alex@example.com" },
    Email = email,
}, cancellationToken: token);
```

Read a response union with pattern matching on `Value`, or `As<T>()`. Free-form values, such as
event properties and template data, are `JsonElement`s; create them with
`JsonSerializer.SerializeToElement(value)`.

## Validation

Requests are checked against the API contract before they're sent, so a missing required field
or an out-of-range value throws `ArgumentException` without a network call. Responses are checked
too: a response that's missing a required field or has an unknown shape throws
`KiroraInvalidResponseException`, with the request ID in its `Metadata`. Business rules, such as a
sender that isn't verified, are still enforced by the API and throw `KiroraApiException`.

## Retries and idempotency

Each operation has a retry policy from the API contract; being a `GET` or a `POST` alone doesn't
decide it. The SDK retries:

- `429` responses, waiting for `Retry-After` when it's within `MaxRetryDelay`.
- Network failures, `5xx` responses and `IDEMPOTENCY_KEY_IN_USE`, only when the operation is safe
  to repeat: reads, operations that converge on the same result, and writes sent with an
  idempotency key.

The SDK never retries `IDEMPOTENCY_KEY_OUTCOME_UNKNOWN` with a new key, or a partially written CSV
download. A contact update that changes the identifier it was looked up by is retried only after a
`429`, which means the API didn't run it. If a `DELETE` is retried after a network error or `5xx`
and the retry returns `404`, the SDK treats the delete as done.

Writes that support idempotency get a generated key, reused for the SDK's own retries. Pass
`KiroraRequestOptions.IdempotencyKey` (8–255 characters) to deduplicate retries across your own
calls, and reuse it only for the same operation and body within 24 hours. Batch entries without
a key get one. Set `MaxRetries = 0` to turn retries off, and avoid stacking another retry policy
(such as Polly) on top of the SDK's for writes.

## Pagination

`ListAsync` returns one page with its `Meta.Pagination.NextCursor`; pass the cursor back in the
query to get the next page. `ListAllAsync` does that for you, keeping your filters, request
options and cancellation token, and stops if the API repeats a cursor. Analytics series and
lists the API doesn't paginate have no `ListAllAsync`.

## Response details

Set `KiroraRequestOptions.ResponseReceived` to receive a `KiroraResponseMetadata` for every
attempt, including refused ones: the status, `RequestId`, `RateLimit` (limit, remaining and
seconds until reset), `RetryAfter`, and whether the response was an idempotent replay. Exceptions
expose the same data through `Metadata`.

## Files

`Messages.DownloadExportToAsync` streams a CSV export into a `Stream` you own and leaves it open.
If the download fails part way through, discard the output and start again with a new stream.
`Assets.UploadAsync` accepts PNG, JPEG and GIF images up to 2 MB.

## Logging and privacy

The SDK doesn't log. `AddKirora` removes `IHttpClientFactory`'s default request logging, because
URLs can contain email addresses and other identifiers. If you add logging, redact URLs and
headers, and don't log API keys, request bodies or raw error messages and details, which can
contain personal data. Log `Code`, `StatusCode` and `RequestId` instead.
