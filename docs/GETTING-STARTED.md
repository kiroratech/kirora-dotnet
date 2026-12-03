# Getting started

The [README](../README.md) covers installation and a first request. This page covers setting
up credentials, building the package from source, and the example projects.

## Credentials and environments

`new KiroraClient()` and `services.AddKirora()` read the API key from `KIRORA_API_KEY`. Set
`KIRORA_BASE_URL` only if Kirora gives you a different API address, for example for a test
environment; the default is `https://api.kirora.io`. Use an HTTPS origin without a path, and
don't append `/v1`.

To set the key without it appearing in your shell history (zsh):

```sh
read -r -s 'KIRORA_API_KEY?Kirora API key: '
printf '\n'
export KIRORA_API_KEY
```

A process started from that terminal, such as `dotnet run`, inherits the variable. An IDE
debugger uses its own launch configuration instead; use user secrets or a local, uncommitted
launch profile there. Don't put the key in command arguments, source files or committed
`launchSettings.json` files, and never disable TLS verification to work around a problem.

In ASP.NET Core and worker apps, prefer configuration; see
[ASP.NET Core and workers](../README.md#aspnet-core-and-workers).

## Local package installation

To try unreleased changes, build the package from this repository:

```sh
dotnet pack src/Kirora/Kirora.csproj --configuration Release
```

Then add the output folder as a package source in your application's `NuGet.Config`, next to
nuget.org:

```xml
<configuration>
  <packageSources>
    <clear />
    <add key="kirora-local" value="/absolute/path/to/kirora-dotnet/src/Kirora/bin/Release" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="kirora-local"><package pattern="Kirora" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
```

Replace the path, then run `dotnet add package Kirora`. If you rebuild the package
without changing its version, clear the cached copy with `dotnet nuget locals all --clear`
before restoring, or NuGet keeps using the old build.

## Examples

| Project | What it shows |
| --- | --- |
| [`examples/Kirora.Examples`](../examples/Kirora.Examples) | The README quickstart (a read-only `GET /v1/me`), plus compile-checked examples for every resource that are never run automatically. |
| [`examples/Kirora.AspNetCore`](../examples/Kirora.AspNetCore) | `AddKirora` and an endpoint that checks the connection. |
| [`examples/Kirora.Worker`](../examples/Kirora.Worker) | A hosted service that injects `KiroraClient` and polls a report. |
| [`examples/Kirora.NativeAotSmoke`](../examples/Kirora.NativeAotSmoke) | An offline Native AOT smoke test with a fake HTTP handler. See [Native AOT](NATIVE-AOT.md). |

Every C# block in the README and these guides is compiled as part of these projects. Examples that create or
send data are for a test workspace: read them before running them with real credentials.
