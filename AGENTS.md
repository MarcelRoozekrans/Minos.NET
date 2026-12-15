# AGENTS.md: Minos.NET

Minos.NET is an unofficial .NET client for decision models: typed questions (Noul, Choice, Score) in, calibrated
typed answers out. It ships eleven NuGet packages: the provider-neutral core `Minos.NET` (with the `[Questions]`
source generator and the MIN analyzers bundled in), the provider clients `SystemOne`, `OpenAI` and
`Extensions.AI`, the pipeline stages `Caching`, `RateLimiting` and `Recording`, `DependencyInjection`,
`Evaluation`, `Extensions.AI.Decisions` (beta, adapters to the experimental Microsoft.Extensions.AI decision
abstractions), and the `minos` dotnet tool (`Minos.NET.Tool`). It runs under Native AOT.

## Product-line standards

This repository is part of a .NET product line. Read the [product-line standards](https://github.com/MarcelRoozekrans/product-line/blob/main/standards.md) before changing anything: they hold the rules for every product, including how to build (a failing test first, the cause before a fix, build and test output before calling work done) and what may appear in commits, pull requests and issues. Build sessions do not use superpowers. This file adds what is specific to this repository.

## Layout

- `src/Minos.NET.Generator`, `Minos.NET.Analyzers` and `Minos.NET.CodeFixes` are Roslyn components
  (`netstandard2.0`, not packable). Their DLLs are packed into `Minos.NET`'s `analyzers` folder. Tests and
  samples reference them with `OutputItemType="Analyzer"`.
- `src/Minos.NET.Conformance` is not packable.
- `samples/`: `AotSmoke` and `AotSurface` are the Native AOT checks; the others replay checked-in recordings offline.
- `docs/` holds the user docs, built by Docusaurus. `docs/design`, `planning`, `plans` and `superpowers` are
  working notes that `mdsnippets` skips. `tools/release` has the Python release scripts.

## Build and test

Prerequisites: `global.json` is the only pin: SDK 11.0.100 with `rollForward: latestMinor`. Libraries and their
tests target `net10.0;net11.0`, so running tests needs the .NET 10 and the .NET 11 runtimes; CI installs
`10.0.x` and `11.0.x` beside the pinned SDK. Application projects, and the tests of applications, target only
`net11.0` (`MinosAppTargetFramework`): `Docs.Tests`, `Samples.Tests`, `Benchmarks.Tests`, `PackTests` and
`AotSmoke.Tests`. Python 3 runs the scripts; `clang` and `zlib1g-dev` the AOT publish.

Job `build` in `.github/workflows/ci.yml`:

```bash
dotnet restore Minos.NET.slnx
dotnet build Minos.NET.slnx --no-restore -c Release
dotnet test Minos.NET.slnx --no-build -c Release --logger "trx" --collect "XPlat Code Coverage" --settings coverage.runsettings --results-directory ./test-results
python3 -m unittest discover -s datasets/banking77 -p "test_build.py"
dotnet tool restore && dotnet mdsnippets && git diff --exit-code
dotnet pack Minos.NET.slnx --no-build -c Release -o ./nupkg
```

The coverage gate (`ci-baseline/actions/coverage-gate`, 80 percent line coverage on the merged Cobertura reports)
is a CI action; the commands above do not reproduce it. The same job also runs every sample with a recording
offline, as a shell loop over `samples/*/recordings.json` in the workflow, with `OPENROUTER_API_KEY` and
`TYPESAFE_API_KEY` set to empty.

Other CI jobs:

- `aot-smoke`: `dotnet publish samples/Minos.NET.AotSmoke/Minos.NET.AotSmoke.csproj -r linux-x64 -c Release -o ./aot-out`,
  then run `./aot-out/Minos.NET.AotSmoke`. It enforces the allocation budgets of the client's hot paths.
- `aot-surface`: `dotnet publish samples/Minos.NET.AotSurface/Minos.NET.AotSurface.csproj -r linux-x64 -c Release -o ./aot-surface-out`.
  The publish is the check.
- `aot-tool`: `dotnet publish src/Minos.NET.Tool/Minos.NET.Tool.csproj -f net11.0 -r linux-x64 -c Release -o ./aot-tool-out`,
  then `./aot-tool-out/Minos.NET.Tool report` on `docs/reports/local/banking77` and a byte compare with its report. The
  native binary targets `net11.0`; the tool package stays framework-dependent on `net10.0` and `net11.0` (product-line
  ADR-251).
- `pack-validate`: `dotnet pack Minos.NET.slnx -c Release -p:MinosRelease=true -o artifacts/packages -p:MinosPackageBaselines="$PWD/artifacts/package-baselines.props"`, after the baseline lookup, then
  `python3 -m unittest discover -s tools/release -p "test_*.py"` and
  `python3 tools/release/inspect_packages.py artifacts/packages "$PACKAGE_VERSION"`, with `PACKAGE_VERSION` the `"."`
  entry of `.release-please-manifest.json`: `PACKAGE_VERSION=$(jq -r '."."' .release-please-manifest.json)`.
  The inspection also runs the embedded-PDB check with the prefix pinned to `git rev-parse HEAD` of that checkout.
  `tests/Minos.NET.Docs.Tests/WorkflowWiringTests.cs` pins these commands; change them together.
- `release-tracking`, release PRs only: `python3 tools/release/ship_release_tracking.py --check`.
- `benchmarks.yml`, job `smoke`: `dotnet build benchmarks/Minos.NET.Benchmarks -c Release`, then
  `dotnet run --project benchmarks/Minos.NET.Benchmarks -c Release --no-build -- --filter "${FILTER:-*}" --iterationCount 1 --warmupCount 1 --invocationCount 1 --unrollFactor 1`.
  List them with `-- --list flat`. The benchmark project runs on the .NET 10 runtime.
- `benchmarks-compare.yml`, job `smoke`: `pip install -r benchmarks/compare/requirements-test.txt`, then
  `python -m pytest benchmarks/compare/tests` and `benchmarks/compare/run.sh --smoke --machine ci`.
- `live-smoke.yml`, `calibrate.yml` and `local-systemone.yml` call live providers. `Minos.NET.Live.Tests`
  skips its live facts unless `MINOS_LIVE=1` and the provider key are set.

Inner loop, not run by a CI job, one test class:

```bash
dotnet test tests/Minos.NET.Tests -c Release --filter "FullyQualifiedName~DecisionClientRetryTests"
```

## Conventions and gotchas

- The version is not set in a project file. `Directory.Build.props` reads `.release-please-manifest.json`
  and builds `X.Y.Z-local`. Only a release build passes `-p:MinosRelease=true`, and it must reach both the
  build that compiles the DLLs and the pack, or a package ships a release number over `-local` DLLs.
- `TreatWarningsAsErrors` is on, with `RS0016` and `RS0017` always errors. Every library with a
  `PublicAPI.Shipped.txt` also has a `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt`. Put new public API in
  `Unshipped`; do not edit `Shipped`. The analyzers keep `AnalyzerReleases.*.md` the same way. Release PRs
  move the entries with `tools/release/ship_release_tracking.py`.
- Package validation compares each package with its last release on nuget.org (product-line ADR-252). CI looks the
  version up with `tools/release/package_baselines.py`: the highest stable version at or below the packing version,
  which on an ordinary PR is the version in the manifest itself and on a release PR the one before it. The result is
  a props file passed to the pack as `-p:MinosPackageBaselines=<absolute path>`; without the property only the
  compatibility checks run, so local builds and the `build` job do not compare. A package with no stable release is
  skipped and listed. Suppressions live in `CompatibilitySuppressions.<major>.x.xml` beside the csproj, per major of
  the baseline; the default name `CompatibilitySuppressions.xml` fails the pack. A PR that adds or changes one needs a
  breaking title, which the `api-compat-title` workflow checks. To reproduce the CI pack locally, run the lookup as in
  the `Look up the API baselines` step of `ci.yml`.
- An application project clears `TargetFrameworks` and sets `TargetFramework` to
  `$(MinosAppTargetFramework)`; `dotnet publish` refuses `TargetFrameworks`.
- Exception to the repo-wide `net10.0;net11.0` default: `benchmarks/Minos.NET.Benchmarks` and
  `Minos.NET.Benchmarks.Compare` target `net10.0` only, because BenchmarkDotNet 0.15.8 cannot run on
  `net11.0`. Move them to `MinosAppTargetFramework` once a stable release supports it.
- Package versions are central, in `Directory.Packages.props`, and float: Renovate keeps every dependency on its
  latest release. The libraries support the current LTS and the newest STS, `net10.0` and `net11.0`, so a
  dependency must keep a `net10.0` or `netstandard2.0` build; the `net10.0` build in CI catches one that drops it.
  The pack tests compare each nuspec dependency with the central version, not with a fixed number.
- The one pin: the generator and analyzers compile against Roslyn 5.0.0 (the first .NET 10 compiler), so every
  .NET 10 SDK can load them.
- Every C# block in `docs/` is generated from `tests/Minos.NET.Docs.Tests` by `mdsnippets`. Edit the test
  source and rerun `dotnet mdsnippets`; do not edit a block in the Markdown.
- Commit scopes are limited by `.commitlintrc.yml`: `core`, `generator`, `di`, `systemone`, `openai`,
  `ratelimiting`, `caching`, `recording`, `conformance`, `tests`, `benchmarks`, `samples`, `docs`, `ci`, `deps`
  and a few more. A scope such as `evaluation` is not allowed.

<!-- org-core:start sha256=08a88996bc9165f888fc0260607cfd0670cae128c323e16707c6b452ee66222d (generated from docker-nuc scripts/agents-md/org-core-personal.md; do not edit here) -->
## Org rules

These rules hold in every public MarcelRoozekrans repo.

### Commits and releases

- Conventional Commits. release-please reads them on the default branch, and the changelog sections
  in `release-please-config.json` decide which types count. The standard: `feat`, `fix`, `perf`,
  `deps` and `revert` open or update the release PR; `docs`, `test`, `refactor`, `build`, `ci`,
  `chore` and `style` do not, unless the commit is breaking or has a `Release-As:` footer. The
  release happens when that PR merges. A breaking change needs `!` or a `BREAKING CHANGE:` footer.
- A commit body never contains nested parentheses. release-please cannot parse them and silently
  drops the whole commit from the changelog, while the workflow still reports success.
- After merging a commit that should release, check that it appears in the release-please PR.

### Branches and pull requests

- Every change goes through a branch and a pull request. Never push to the default branch directly.
- A PR body says what the diff does, and nothing the diff does not do.
- Fix review findings in the PR under review, including small ones. File an issue only for a finding
  that belongs to other code, needs a design decision, is its own piece of work, or waits on
  something external.

### CI

- The .NET repos call the shared workflows of `MarcelRoozekrans/ci-baseline`, pinned to `@v1`, never
  `@main`.
- Its coverage gate fails the build when line coverage drops below the floor of 80%, and Codecov
  fails a PR that lowers project coverage by more than 1 percentage point. New code comes with
  tests.
- A repo with a lower floor documents the reason and links the issue that raises it.
<!-- org-core:end -->
