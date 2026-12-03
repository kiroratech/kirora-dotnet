# Contributing

Thanks for helping improve the Kirora .NET SDK.

## Questions and support

For help with your integration, email **support@kirora.io**. Issues are for bugs and
feature requests only.

## Security issues

Don't open a public issue. See [SECURITY.md](SECURITY.md).

## Reporting bugs and requesting features

[Open an issue](https://github.com/kiroratech/kirora-dotnet/issues) with your SDK and .NET
versions, a minimal reproduction, and the request ID from the exception when you have one.
For feature requests, describe the problem you're trying to solve. Remove API keys, tokens and personal data from anything you share.

## Pull requests

Small fixes (bugs, docs, typos) are welcome as pull requests directly. For new features
or changes to the public API, please open an issue first. Kirora's SDKs share the same API
across platforms, so these changes need to be designed together.

Before submitting:

- Add or update tests in `tests/Kirora.Tests`.
- Run the checks below; CI runs the same ones on Linux, macOS and Windows.
- Update the README if you changed public behaviour, and add a line to `CHANGELOG.md`.
- Don't edit `*.g.cs` files or `spec/runtime/` by hand. They're generated from the
  pinned `spec/openapi.json` by the scripts in `tools/`, and CI fails if they're stale.
  Maintainers move the pin when the API changes, so pull requests shouldn't change it.
- If you change the public API on purpose, update
  `tests/Kirora.Tests/Fixtures/public-api-upstream-3e9f5e1b.txt`. If a signature from an
  older baseline changes, record it in `tests/Kirora.Tests/Fixtures/sdk-api-changes.json`.

## Development

You need the .NET 8 SDK (see `global.json`) and Python 3.10 or later for the code generators.

```sh
dotnet restore --locked-mode
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
sh tools/check-generated.sh          # generated code, runtime contract and README snippets
python3 tools/check-public-api.py    # public API baseline
dotnet pack --configuration Release --no-build
python3 tools/validate-package.py    # package contents and metadata
```

Unit tests use fake HTTP handlers and never call the API. The live integration tests are
skipped unless explicitly enabled; see [integration tests](docs/maintainers/INTEGRATION-TESTS.md).

### Repository layout

| Path | Contents |
| --- | --- |
| `src/Kirora` | The library. `Resources/` and `Models/` are generated; `Http/` is the transport. |
| `tests/Kirora.Tests` | Unit and contract tests, with API baselines in `Fixtures/`. |
| `tests/Kirora.IntegrationTests` | Opt-in live tests against a real workspace. |
| `examples/` | Console, ASP.NET Core, worker and Native AOT examples. |
| `spec/` | The pinned OpenAPI document and the compact copy the library embeds. |
| `tools/` | Code generators and release checks; see [tools/README.md](tools/README.md). |
| `docs/` | User guides. Maintainer and historical notes are in `docs/maintainers/` and `docs/history/`. |

### Updating the API spec

Maintainers update `spec/openapi.json` and `spec/source.json` together, then regenerate
everything with `sh tools/check-generated.sh --write`.
