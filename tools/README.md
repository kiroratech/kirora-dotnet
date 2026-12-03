# Build and release tools

Normal builds never download or rewrite the pinned OpenAPI specification. `sh tools/check-generated.sh` runs the offline model, metadata, fixture, invocation, coverage, runtime-contract and README checks; `--write` regenerates the same files.

`python tools/generate-runtime-spec.py` writes `spec/runtime/`, the compact copy of the pinned contract that the library embeds for request and response validation. It drops only documentation keywords (descriptions, examples, tags), never schema structure. `--check` fails if it is stale. When an operation has no official response example, `generate-core-fixtures.py` builds a minimal schema-valid response so every operation is still wire-tested. Checksum/version mismatches fail explicitly, including when Python optimization is enabled.

`python tools/check-public-api.py` compiles the signature inspection tool and enforces the migrated baseline and the exact documented deltas from preserved Phase 2/3 type/member baselines. This protects availability/signatures, not every semantic detail or nullable attribute. The unit suite also checks both baselines. Do not regenerate a baseline merely to make a breaking change pass review.

`python tools/check-dependencies.py` queries NuGet vulnerability data and fails on findings or an incomplete audit. It writes artifacts/dependency-audit.json. Lock files pin dependency resolution. Runtime-specific AOT restore locks go under obj to avoid replacing the portable, checked-in solution restore graph.

`python tools/validate-package.py` checks the local nupkg and snupkg. `--release` also requires approved license/repository/commit metadata and SourceLink mappings. Missing approval is an intentional blocker, not a validation check to bypass.

`python tools/check-reproducible.py` builds the library twice from separate temporary paths and compares DLL/PDB hashes. It checks one build environment; cross-SDK/OS byte identity is not promised.

`python tools/release-properties.py` fails unless eng/release.json contains maintainer-approved decisions and the SDK has its own Git root and matching remote. It never initializes Git or adopts an ancestor repository. It writes an early-imported MSBuild properties file under artifacts. SourceLink is provided by the .NET 8 SDK's built-in GitHub provider; normal dedicated checkouts now enable it for the confirmed official repository. Copies without their own .git disable it; release jobs still validate all approved metadata.

`tools/check-publication-gate.py` checks that the nuget GitHub environment requires a reviewer (self-approval is allowed) before any publication secret is available. It has not been run against or configured in a GitHub repository during this task.

`python tools/check-package-consumer.py` installs the newly packed SDK in an independent net8.0 app with a fresh package cache, no project references, and fake HTTP only. `python tools/audit-repository.py` scans every reachable Git blob with redacted heuristic rules and audits current/historical artifact paths; it does not rewrite history or prove absence of secrets.
