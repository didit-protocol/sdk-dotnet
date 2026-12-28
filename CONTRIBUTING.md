# Contributing to the Didit .NET SDK

This repository is one of the seven official Didit server SDKs (`sdk-python`, `sdk-node`, `sdk-go`, `sdk-java`, `sdk-php`, `sdk-ruby`, `sdk-dotnet`).
[docs/DESIGN.md](docs/DESIGN.md) is their shared contract and it is binding: when the code and the design disagree, the code is wrong.

See [AGENTS.md](AGENTS.md) for the toolchain, commands and generated-code boundary.

The files in `openapi/`:

| File | Owner |
|---|---|
| `verification.json`, `account.json`, `authentication.json` | Upstream copies from docs.didit.me, updated only by the spec sync. Never edit by hand. The generator reads the first two; `authentication.json` holds the hand-written Authentication module to its contract (`tests/Didit.Tests/Authentication/AuthenticationContractTests.cs`). |
| `webhook-vectors.json` | Upstream copy of the backend's webhook signing vectors. Never edit by hand. |
| `SOURCE.json` | URL, SHA-256 and fetch time of each upstream file, written by the spec sync. |
| `overlay.json` | SDK naming for operations whose upstream definition has no `x-didit-sdk` yet. Edited in this repository. |
| `deprecated-operations.json` | Present only while removed or renamed operations are deprecated; written by the spec sync. |

Commit generated files together with the change that caused them.

## Adding SDK naming for a new operation

Every operation needs SDK naming (DESIGN.md section 4).
When upstream adds an operation without `x-didit-sdk`, `python3 codegen/generate.py` fails and names the operation and its `operationId`.
Add an entry under `"operations"` in `openapi/overlay.json`:

```json
"POST /v3/organization/{organization_id}/application/{application_id}/cases/teams/": {
 "auth": "api_key",
 "method": "create",
 "resource": "cases.teams",
 "scope": "application",
 "server": true
}
```

- Key: `"<METHOD> <path>"` for `verification.json`, `"account <METHOD> <path>"` for `account.json`, with the path exactly as in the spec.
- `resource`: dot path of snake_case resource names; each segment becomes a nested accessor (`client.Cases.Teams`).
- `method`: snake_case method name; `create` becomes `CreateAsync`.
- `auth`: `api_key`, `account_token`, `none`, `device_token` or `public`.
- `server`: `false` for operations that use an end-user or device token; server SDKs do not expose them.
- `scope`: `"application"` exactly when the path starts with `/v3/organization/{organization_id}/application/{application_id}/`; omit it otherwise.

Keep the keys sorted and the file's 1-space indentation.
Follow the naming of neighbouring operations, add the same entry to `overlay.json` in the other six SDK repositories, then regenerate, build and test.
Better still, get `x-didit-sdk` into the upstream OpenAPI document in mintlify-docs: once upstream carries it, the spec sync deletes the overlay entry.

Tests also run on net9.0, net10.0 and (on Windows) net472. Pack either library with `dotnet pack <project> -c Release -o artifacts`.

### Smoke tests

`tests/Didit.SmokeTests` runs against a live sandbox application and is skipped unless `DIDIT_SANDBOX_API_KEY` is set:

```sh
DIDIT_SANDBOX_API_KEY=<sandbox key> dotnet test tests/Didit.SmokeTests/Didit.SmokeTests.csproj -c Release
```

Use a sandbox key only, never a live one, and never commit it.
Smoke tests do not run in default CI and create nothing that costs money beyond sandbox sessions.

## Spec sync

`.github/workflows/spec-sync.yml` runs daily and on demand (DESIGN.md section 3.1).
`codegen/spec_sync.py` downloads the upstream documents; when they changed, the workflow regenerates the SDK, builds it, runs the tests on `net8.0` and opens or updates the pull request `<type>(spec): sync API spec YYYY-MM-DD` on branch `chore/spec-sync`.
The type is `feat(spec)` when a caller can observe the change (a minor release, even when it can break typed code) and `chore(spec)` when only descriptions, examples or other documentation changed (no release on its own); never `!` or a `BREAKING CHANGE:` footer (DESIGN.md sections 3.1 and 13).
Its body opens with "Breaking changes": every change the rules of DESIGN.md section 3.1 count, in parameters, request bodies, every 2xx response and the operations themselves, or "None detected". Then it lists added, removed, moved and changed operations and schemas and the result of each step.
It ends with a `BEGIN_COMMIT_OVERRIDE` block that release-please reads instead of the merge commit: the sync line plus one `api(spec):` line per breaking change, every one of them, which `release-please-config.json` lists under "API changes that can break typed code".
When those lines do not fit the description, it has no block and says so: squash with the message of the sync commit, which holds every line.

- **Breaking-change rules**: `openapi/breaking-vectors.json` holds the shared cases that pin the DESIGN.md 3.1 rules in all seven server SDKs, and `codegen/tests/test_breaking_vectors.py` runs every one through `codegen/spec_sync.py`. sdk-python generates the file and a rule change lands there first; never edit it here. Copy the new version byte for byte, record its commit and SHA-256 in `openapi/SOURCE.json`, and change `codegen/spec_sync.py` until every case passes.
- **`needs-naming` label**: a new operation has no SDK naming. Add the overlay entry (above), regenerate, and push to `chore/spec-sync`. The sync does not overwrite that branch while it has commits from people.
- **Removed operations** are never deleted silently. The spec sync copies them, with the schemas they reference, into `openapi/deprecated-operations.json`; the generator keeps their SDK methods, marked `[Obsolete]`, until the next minor release. Delete the entries in that release.
- **Renamed operations** (upstream `x-didit-sdk` with a new resource or method) keep their old method as an `[Obsolete]` alias of the same endpoint until the next minor release: the spec sync records the old name in `openapi/deprecated-operations.json` (key suffix ` (renamed from <resource>.<method>)`). Delete the entry in that release.
- **Moved endpoints**: when an operation's path changes, give the new path the old naming (upstream or in `overlay.json`). The method keeps its name and calls the new path; a deprecated copy of the old path with the same name is ignored by the generator, and the spec sync reports the pair under "Moved" instead of deprecating it.
- **Authentication**: `openapi/authentication.json` is synced like the others, but the `Didit.Authentication` module stays hand-written (DESIGN.md section 10). When the sync adds, removes or renames one of its server operations, the body says so under "Authentication module" and the contract test fails until the module follows on the sync branch.
- **Merging**: use **Squash and merge** and keep the override block in the description. With a merge commit release-please reads the block once per commit, so every line would appear twice in the release notes.

Preview a sync locally without writing anything with `python3 codegen/spec_sync.py`.

## Commits and releases

- Commit messages and pull request titles follow [Conventional Commits](https://www.conventionalcommits.org/). The type must match the semver impact: `feat` for new public API, `fix` for bug fixes, `perf`, `deps`, `docs`. `!` or a `BREAKING CHANGE:` footer (a major version) is only for a change to the SDK's own design: renaming or removing a method or resource the API still has, client configuration, errors, retries, pagination or webhook verification behaviour, or a dropped runtime version. A change that mirrors the API is a minor version even when it can break typed code (DESIGN.md section 13); the spec sync lists those under "API changes that can break typed code".
- [release-please](https://github.com/googleapis/release-please) keeps a release pull request open on `main`. Merging it updates `CHANGELOG.md`, `.release-please-manifest.json` and the version in `Directory.Build.props`, tags `vX.Y.Z`, creates the GitHub release and starts `.github/workflows/release.yml` for the tag.
- `CHANGELOG.md` is generated from the commits. Never edit it by hand.
- `.github/workflows/release.yml` checks that the tag matches the version, builds, tests, packs, and then (in the `nuget` environment, no required reviewers) pushes `Didit` and `Didit.Extensions.DependencyInjection` (with symbols) to nuget.org through trusted publishing and attaches the packages to the release.
- Merging the release pull request is the release approval (Alex, 2026-10-29); nobody tags or publishes by hand. 1.0.0 was released on 2026-10-29.

## Keeping the seven SDKs in sync

- Any public API change in `service-didit-verification` or `service-didit-auth` must reach the OpenAPI documents in mintlify-docs, and from there every server SDK through the spec sync pull request.
- A change to hand-written core behaviour that DESIGN.md describes (client options, errors, retries, pagination, webhooks, Authentication) is made in all seven SDK repositories, one pull request each, and DESIGN.md is updated in all seven in the same words.
- A capability shipped in one server SDK ships in the other six.

## Pull requests

- Fill in the pull request template, including the parity line.
- Public API changes need tests, README updates and a conventional commit type that matches their semver impact.
- Never commit secrets, API keys or real customer data; fixtures are synthetic. CI scans the full history with gitleaks (`.gitleaks.toml`), which allows only the upstream copies in `openapi/`, the pinned upstream copies in `codegen/tests/fixtures/` and `whsec_test_` webhook secrets: when it flags a fake value, change the value rather than the allowlist.

Report security issues privately as described in [SECURITY.md](SECURITY.md).
