# Troubleshooting

## Creating the client

**`ArgumentException: An API key is required`.** Set `KIRORA_API_KEY` in the environment of the
process that runs your app, or pass the key in `KiroraOptions.ApiKey`. A variable exported in one
terminal isn't visible to an IDE debugger or a service; see
[credentials](GETTING-STARTED.md#credentials-and-environments).

**`BaseAddress must be an HTTPS origin`.** Use the API's origin only, such as
`https://api.kirora.io`, without `/v1` or any other path. Check `KIRORA_BASE_URL` too.

**`OptionsValidationException` when the host starts.** `AddKirora` validates options on startup.
The message names the setting that's wrong; it never includes the key.

## Authentication and permissions

A `KiroraAuthenticationException` (401) means the key is missing, invalid, revoked or expired.

A `KiroraForbiddenException` (403) can mean the key lacks a scope, the key type can't perform the
operation, the plan doesn't include it, or the workspace's state prevents it. Check `Code` and
`Details` rather than assuming the key is wrong. [API coverage](API-COVERAGE.md) lists each
operation's required scope.

A resource in another workspace normally returns `KiroraNotFoundException` (404). For partner
tenants, use `client.ForWorkspace(externalId)`.

## Invalid requests

An `ArgumentException` before any request means the input failed local validation against the API
contract, for example a missing required field or an unknown enum value. The message names the
operation or field.

A `KiroraValidationException` comes from the API. Its `Errors` list the fields at fault.

A batch call can succeed while individual entries fail: check each entry in the result.

## Timeouts, retries and rate limits

A `KiroraTimeoutException` means one attempt exceeded `RequestTimeout`. A write may still have
completed, so check before repeating it with a new idempotency key. Cancelling your own token
throws `OperationCanceledException` instead.

A `KiroraRateLimitException` means retries were exhausted or `Retry-After` was longer than
`MaxRetryDelay`. Its `Metadata.RetryAfter` and `Metadata.RateLimit` say when to try again;
`RateLimit.ResetSeconds` is seconds from now, not a timestamp.

`IDEMPOTENCY_KEY_REUSED` means the key was used with a different body. Don't reuse keys across
different operations. After `IDEMPOTENCY_KEY_OUTCOME_UNKNOWN`, check whether the operation took
effect before sending it again.

## Invalid responses

`KiroraInvalidResponseException` means the response didn't match the contract this SDK version
was built for, or exceeded `MaxResponseBytes`. Update to the latest SDK; if that doesn't help,
[open an issue](https://github.com/kiroratech/kirora-dotnet/issues) with the request ID from
`Metadata.RequestId`, not the response body.

## Building from source

Run commands from the folder that contains `Kirora.sln`. `global.json` selects a .NET 8 SDK
(8.0.404 or a later feature band). Restoring needs access to nuget.org or a mirror.

If CI reports stale generated files, run the generators listed in
[CONTRIBUTING.md](../CONTRIBUTING.md#updating-the-api-spec). Don't edit `*.g.cs` files by hand.
