# Didit .NET SDK

Use .NET SDK 10 and Python 3.10+. The library targets net8.0 and netstandard2.0.
The binding [shared design](docs/DESIGN.md) defines parity across server SDKs.
[Contributing](CONTRIBUTING.md) covers naming, spec sync, smoke tests and releases.

```sh
python3 codegen/generate.py
python3 codegen/generate.py --check
python3 -m unittest discover -s codegen/tests
dotnet build Didit.sln -c Release
dotnet test tests/Didit.Tests/Didit.Tests.csproj -c Release -f net8.0
dotnet format Didit.sln --verify-no-changes --exclude src/Didit/Generated tests/Didit.Tests/Generated
```

Change generated models, resources and operation tests through `codegen/` or
`openapi/overlay.json`, then regenerate both `Generated/` trees. Spec sync owns
upstream documents and webhook vectors. Breaking vectors come from sdk-python.
The rest of `src/Didit/` and the dependency injection library are hand-written.

Keep all seven server SDKs and `docs/DESIGN.md` in sync (HARD RULE): core
behaviour changes land in all seven repos. Use synthetic fixtures and mock HTTP.
Release-please owns the changelog; merging its PR approves publication. Never
tag, publish by hand, or store a registry token where trusted publishing works.
