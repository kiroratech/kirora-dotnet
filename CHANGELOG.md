# Changelog

## 0.1.0

First release of the Kirora .NET SDK, for .NET 8 and later.

- Typed clients for all 194 operations in the Kirora API, generated from
  [kiroratech/openapi@3e9f5e1b](https://github.com/kiroratech/openapi/tree/3e9f5e1b16cf7af02ee8fa573b14503b13395dfa),
  including email and SMS sending, contacts, segments, campaigns, journeys, events and reports.
- `new KiroraClient()` reads `KIRORA_API_KEY` (and `KIRORA_BASE_URL`, if set) and uses a shared,
  correctly configured connection pool. Pass an API key or `KiroraOptions` to configure it in code.
- `services.AddKirora()` registers a singleton `KiroraClient` for ASP.NET Core and worker apps,
  validated when the host starts.
- `ListAllAsync` pages through results with `IAsyncEnumerable`.
- Automatic retries with backoff, `Retry-After` support and idempotency keys, only where
  repeating a call is safe. `KiroraRequestOptions` overrides the timeout, retries and
  idempotency key for a single call.
- Every failure throws a `KiroraException`: `KiroraApiException` (with `Code`, `StatusCode` and
  `RequestId`), `KiroraTransportException` or `KiroraInvalidResponseException`.
- Requests and responses are checked against the API contract, and Native AOT and trimming are
  supported through source-generated serialization.
