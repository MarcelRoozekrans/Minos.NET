# Session State — 2026-12-13 (package validation against the last release; Microsoft v11 dependencies before Dec 15)

**Date:** 2026-12-13

## Resume here (2026-12-13)
- **Merge rule from the maintainer:** merge a PR once CI is green and CodeRabbit approves its head; release PRs need the maintainer's yes. Run one test project at a time; the test-guard hook decides, and a `pgrep -f "dotnet test"` also matches other Claude sessions' command lines. CodeRabbit's free OSS allowance runs out after about one review an hour on this repository, and auto incremental reviews are off, so every push needs an `@coderabbitai review` once the limit has passed.
- **#447 merged** as `ec2c016`; #348 is closed.
- **#322 closed as not reproducible.** The pooled keep-alive hypothesis is refuted: in 800 runs of the test's sequence, 600 of them in 6 concurrent loops, Kestrel had closed the client connection before `StopAsync` returned, the pool never reused it, and nothing failed. The evidence is on the issue; reopen it if the test fails again with a stack trace.
- **#390, open as #448,** `build/validation-baseline-390`. CI looks up each package's last release on nuget.org with `tools/release/package_baselines.py`: the highest stable version at or below the packing version, which is the manifest version on an ordinary PR and the one before it on a release PR. The pack gets the result as `MinosPackageBaselines`. Suppressions are per baseline major, the default `CompatibilitySuppressions.xml` is refused wherever package validation runs, `ApiCompatEnableRuleCannotChangeParameterName` is on, and the `api-compat-title` workflow requires a breaking PR title for a suppression change. The fixed 1.0.1 baseline and the per-csproj baselines are gone. Merge it under the rule above; it closes #390.
- **Waits for Tuesday 2026-12-15:** the beta label on Extensions.AI.Decisions, if Microsoft drops `MEAI001`. #389 needs the maintainer's decision on the `cancelled` tag first; it is written up on the issue.

## Resume here (2026-12-12, afternoon)
- **2.1.3 released.** Release PR #440 merged as `a0c7113` with the maintainer's yes; v2.1.3 is tagged, and the dispatched CI run 48979871780 passed, with publish-nuget pushing all eleven packages. nuget.org lists 2.1.3 for all eleven packages.
- **#382 fixed:** #439 merged as `7ddeba2`. `ShadowRunner.EvaluateAsync` records any exception as `Timeout` once the shadow's own timeout fired and the recorder is not stopping. `CandidateFaultingOnTheTimeoutBeforeTheWait_IsRecordedAsTimeout` pins it.
- **ZeroAlloc.Telemetry 2.0.1:** #441 merged as `110008e`; #434 and #370 are closed as replaced. Since 1.12.7 a caller's cancellation leaves the span `Unset` with `cancelled = true`, and neither the span nor the duration metric carries `error.type`. The maintainer adopted it on 2026-12-12 as a `deps:` change, not breaking. Any other exception is still `Error` with `error.type`; a timeout is a failed result of kind `Timeout`, not an exception. `docs/observability.md` says so. #389, the product-line telemetry conventions, stays open as separate work; the un-namespaced `cancelled` tag is recorded there as a decision to make. #363 is closed as obsolete.

## Resume here (2026-12-12)
- **Deadline:** a release that includes the Microsoft v11 dependencies must be on NuGet before Tuesday 2026-12-15. Microsoft's .NET Blog post that day lists Minos as the community implementation for SystemOne-type models.
- **Merged 2026-12-12:** #395 ZeroAlloc shipped dependencies to their majors, #428, #429 Decisions validation baseline 2.1.0, #431 dropped the dead `Microsoft.AspNetCore.WebUtilities` pin, #432 dependencies float: Renovate's exact-version floor rules are gone, and only the Roslyn 5.0.0 pin stays. Shipped Microsoft packages and ZeroAlloc.Telemetry now reach the changelog as `deps`. The pack tests compare nuspec versions with `Directory.Packages.props`. The libraries keep `net10.0;net11.0`, so every dependency must keep a `net10.0` build.
- **2.1.1 released:** #430 merged 2026-12-12 08:26; v2.1.1 tagged; the dispatched CI run 48952253820 passed, publish-nuget included, and pushed all eleven packages at 08:34.
- **Microsoft v11 merged:** #436 squash-merged as `0ec4efa` on 2026-12-12; #433, #435 and #358 are closed as replaced. Every Microsoft package is on 11.0.1, the testing packages on 11.1.0, System.CommandLine on 3.0.1. DI 11 detects a keyed factory cycle itself and names only the service type, so `KeyedClientResolver` records the client being built and its target, each paired with its provider by reference, in one set shared by escalation and fallback. System.Threading.RateLimiting 11 reports the time left in a fixed window as the retry-after. **2.1.2 released:** the maintainer approved; #437 merged as `c07c0be`, v2.1.2 is tagged, CI run 48966531048 passed with publish-nuget, and nuget.org listed 2.1.2 for all eleven packages at 11:24 UTC, ahead of the Tuesday 2026-12-15 deadline.
- **Per-TFM split (#444, 2026-12-12):** the owner's library policy: runtime-train packages are pinned once per target framework, 10.0.16 for `net10.0` and 11.0.1 for `net11.0`, so a .NET 10 consumer stays on the 10.x Microsoft.Extensions and System packages. The line above about 11.0.1 everywhere describes 2.1.2; from #444 on it holds for `net11.0` only. The shared Renovate preset keeps the 10.x entries below 11. `Microsoft.Extensions.AI*` 11.1.0 and System.CommandLine are not runtime-train packages and stay as they are.
- **Beta label on Extensions.AI.Decisions:** kept while `Microsoft.Extensions.AI.Abstractions` marks the decision types `MEAI001`, as 11.1.0 still does. Drop it once a release removes the marker; Microsoft may ship one with the Dec 15 announcement.
- **Local gotcha:** this checkout's remote is lowercase `minos.net`, so the five `ShipsEachDll_WithAnEmbeddedPdbAndASourceLinkMap` pack tests fail locally on SourceLink URL casing. CI is unaffected.

## Resume here (2026-12-11)
- **Phase 11.3 is released.** #426 merged as `7446289`; release PR #427 merged as `deb635c`; v2.1.0 is tagged, and publish-nuget pushed all eleven packages at 2.1.0, `Minos.NET.Extensions.AI.Decisions` among them. #352 and #415 are closed; the reporter was thanked on #415.
  - **Check first:** that nuget.org lists 2.1.0 for all eleven packages; the search index lagged right after the push.
  - **What shipped:** 11.1.0 was built from dotnet/extensions `ec513f28`, which changes no Abstractions source after the old pin `8cd9df35`. The adapters reference the package; the Decisions configuration, `tools/upstream` and `upstream-decisions.yml` are gone. The package is a beta by text, not by version suffix, and sets `MinosNoValidationBaseline`: replace it with `PackageValidationBaselineVersion` 2.1.0 in its csproj. The AOT smoke covers every entry point and the surface app roots it.
  - **CS0419 decision, by the maintainer:** two packages, the clash documented. Six type names are shared with Microsoft.Extensions.AI since 11.1.0; the crefs name `Minos.IDecisionClient`, and `docs/chat-clients.md` shows the alias for a file that imports both namespaces. `Minos.NET.Extensions.AI` depends on Abstractions 11.1.0 and OpenAI 2.15.0. Released as a minor version.
  - **Next:** set the package's validation baseline to 2.1.0, close or rebase Renovate #358, which #387 and #426 may have superseded, then the Milestone 11 audit. Phase 11.3's ROADMAP and MILESTONE entries still say `pending` with an `Unblocked:` line: mark the phase complete there.
- **Also open:** Renovate #370 fails with NU1605 because ZeroAlloc.Resilience 3.6.0 needs a newer `Microsoft.Extensions.DependencyInjection` than the deliberate 10.0.0 floor; read the floor comment in `Directory.Packages.props` before changing it. The same advisory GHSA-jhxf-6qff-p2jg also lists the .NET runtime packs 10.0.0 to 10.0.15 and 11.0.0, `System.Text.Json` and `System.Formats.Cbor`: check that CI and the AOT publish run on a patched runtime.
- **Done 2026-12-11:** #424 merged as `13df2276`. GHSA-jhxf-6qff-p2jg made restore fail with NU1903 on `Microsoft.Bcl.Cryptography` 10.0.2, which WireMock.Net 2.36.0 reaches through IdentityModel 8.23.0, so `build` was red on `main` and every PR. Both WireMock test projects now reference 10.0.16 directly.
- **Since 2026-11-07, not otherwise recorded here:** libraries and their tests target `net10.0;net11.0` and applications target `net11.0` (see AGENTS.md); SDK 11.0.100 is pinned.

## Current Position
- **Roadmap:** re-planned on 2026-10-09 (`docs/superpowers/specs/2026-10-09-roadmap-design.md`).
  - The library becomes a provider-neutral decision client before 1.0.
  - **Milestone 5 (1.0 hardening):** complete on 2026-10-09. The audit passed, with one warning: no pre-push-review reports (`docs/plans/2026-10-09-milestone-5-audit.md`). There is no tag; release-please owns releases.
  - **New milestones:**
    - 6, Provider-neutral core: the name, neutral model, `IDecisionClient`, both adapters, conformance and docs;
    - 7, 1.0 release;
    - 8, Choosing a provider and a threshold;
    - 9, Hosted to local;
    - 10, Escalation.
  - Issues #120 (the name, blocking) and #115–#119 track the work.
- **Milestone 6, Phase 6.1 (rename to Minos):** complete on 2026-10-10.
  - **Merged:** #127, the rename, in the 0.6.0 release PR #128 as a breaking change. Pre-push review PASS: `docs/plans/2026-10-09-phase-6.1-pre-push-review.md`.
  - **The repository is `MarcelRoozekrans/Minos.NET`**, transferred on 2026-10-09; GitHub redirects the old URLs.
  - **After the move:**
    - #131: release-please runs on the built-in token, with no `RELEASE_PLEASE_TOKEN`. Its `check-release-pr` job dispatches `ci.yml` and the benchmark smoke run on the release branch, so the five required checks report on the release PR without a stored credential. GitHub also creates the PR's own runs for a bot-opened PR but holds them as "action_required"; they can be ignored or approved.
    - #134: a dispatched `docs.yml` run on `main` now deploys. The site is live at https://marcelroozekrans.github.io/Minos.NET/.
    - The `Main` ruleset requires `build`, `aot-smoke`, `aot-surface`, `smoke / benchmarks` and `release-tracking`, with a pull-request bypass for the admin role, as in Thalos.NET.
    - The `live-api` environment came along with both keys; Live smoke on `main` passed 13/13 (run 37988954091).
    - `tools/rename/` is deleted.
  - **Done after the move:** ZeroAlloc-Net/.website#87 merged and the `za-docs-jev` worker retired, on 2026-10-10. #128 merged: v0.6.0 is a GitHub release, and nothing was published to NuGet. Renovate runs on Minos.NET.
  - **Still open, maintainer:** remove the `sonarqubecloud` app from the repository if SonarCloud is not used on the personal account.
- **Milestone 6, Phase 6.2 (neutral question model and adapter boundary):** complete on 2026-10-10.
  - **Merged:** #139, in the 0.7.0 release PR #141 as a breaking change. Pre-push review PASS: `docs/plans/2026-10-10-phase-6.2-pre-push-review.md`. Live smoke on `main` passed 13/13 (run 38043667198).
  - **What shipped:**
    - the public `QuestionSetDefinition`, `QuestionDefinition`, `OptionDefinition` and `QuestionKind`, exposed by generated and built sets, plus the read-only `Criterion` getters;
    - generated `Create(AnswerSlots)` in place of the JSON parser;
    - the internal `IDecisionProtocol` with `SystemOneProtocol`, which writes the questions JSON once per set and caches it, writes the request envelope, and reads answers into stack-allocated slots.
  - **Removed:** `QuestionsUtf8`, `Parse`, `AnswerReader` and `IndexOfKey`. MIN102 reserves `Definition` and `Create`; an empty `Key` is MIN106.
  - **Deferred to Phase 6.3**, in its ROADMAP goal: the endpoint path, the response envelope and telemetry reading, `DecisionErrorMapper`, and the default `IDecisionClient` typed path.
  - #140 fixed the benchmark requirements: pydantic_core moves with pydantic, and pydantic updates wait for dashboard approval.
  - #141 (0.7.0) merged: v0.7.0 is a GitHub release.
- **Milestone 6, Phase 6.3 (IDecisionClient abstraction and pipeline):** complete on 2026-10-11.
  - **Merged:** #146, in the 0.8.0 release PR #148 as a breaking change. Pre-push review PASS: `docs/plans/2026-10-10-phase-6.3-pre-push-review.md`. Live smoke on `main` passed 13/13 (run 38113477733).
  - **What shipped:**
    - `IDecisionClient` is one neutral `EvaluateAsync(DecisionRequest)` returning `Result<DecisionResponse, DecisionError>`, plus `GetService` and `IDisposable`. The typed and built-set calls are `DecisionClientExtensions`.
    - The pipeline: `DelegatingDecisionClient`, `DecisionClientBuilder` with `AsBuilder`, and the retry, logging and OpenTelemetry stages. `DecisionClient` runs them in that order over an internal one-attempt `DecisionTransport`; `UseStandardPipeline = false` leaves the bare transport, and then the raw calls do not retry either.
    - The protocol owns the endpoint path, the response envelope and the error body. `AddDecisionClient` returns `DecisionClientServiceBuilder`, with `.HttpClient` and `.Name`.
    - Six new AOT allocation gates; the typed call measures 3248 B. The UTF-8 and typed-state overloads send exactly the bytes main sent; the UTF-8 state is copied and the `JsonElement` state is cloned, so a caller may reuse or dispose either as soon as the call returns.
    - Observability: neutral calls report `evaluate-set`, event 1001 logs the provider's metadata name, and typed spans gain `gen_ai.response.id` and `minos.usage.cost`.
  - **Upstream:** ZeroAlloc.Rest#422 added the `{**path}` route token (3.3.0) and #425 made it cost 0 B (3.3.1). Minos uses Rest 3.3.1 and Results 1.4.0.
  - **Filed:** #145, the PackTests hang under MSBuild node reuse; set `MSBUILDDISABLENODEREUSE=1` until it is fixed.
  - **Release-please:** a multi-commit override needs every commit after the first in `BEGIN_NESTED_COMMIT` … `END_NESTED_COMMIT`, or the breaking-change notes are mis-assigned. #146's body was fixed that way and #148 is correct.
  - #148 (0.8.0) merged: v0.8.0 is a GitHub release. #119 stays open: its escalation, fallback chain and sample are Milestone 10.
- **Milestone 6, Phase 6.4 (/v1/systemone adapter):** complete on 2026-10-11.
  - **Merged:** #152, in the 0.9.0 release PR #153 with four breaking changes. Pre-push review PASS: `docs/plans/2026-10-11-phase-6.4-pre-push-review.md`. Live smoke on `main` passed 13/13 (run 38135005980).
  - **What shipped:**
    - the new package `Minos.NET.SystemOne`, namespace `Minos.SystemOne`, with `SystemOneClient`, `SystemOneClientOptions`, `SystemOneProvider` and `SystemOneDefaults`. The core `Minos.NET` no longer depends on ZeroAlloc.Rest.
    - presets `TypeSafe`, `OpenRouter`, `VllmSemanticRouter` and `Custom`, with a nullable `Model` that defaults per preset and an optional key: only TypeSafe and OpenRouter read a key from the environment.
    - `SystemOneCapabilities`, checked before sending: MIN201 to MIN203 return `Unsupported` and are never retried. A Choice with more than 255 options is now refused on TypeSafe and OpenRouter.
    - provider-neutral DI: `AddDecisionClient` takes a factory; `AddSystemOneClient` returns `SystemOneClientServiceBuilder`, which carries `HttpClient`.
    - the `local-systemone` CI job, not required, runs ollajev 0.4.0 with `Mapika/decider-2b-GGUF:Q4_K_M` on push to `main` (`docs/plans/2026-10-11-phase-6.4-local-server-spike.md`).
  - **Filed:** #151, Cloudflare Workers AI's Clef preset, taken out because there is no Cloudflare account to record against.
  - #153 (0.9.0) merged: v0.9.0 is a GitHub release.
- **Milestone 6, Phase 6.5 (OpenAI /v1/decisions adapter and image state):** complete on 2026-10-11.
  - **Merged:** #156, in the 0.10.0 release PR #157 with one breaking change. Pre-push review PASS: `docs/plans/2026-10-11-phase-6.5-pre-push-review.md`.
  - **What shipped:**
    - image state in the core: `DecisionImage`, with data URLs written unescaped, and `DecisionRequest.Images`, compared by value. SystemOne sends images in `state` as a text part followed by `image_url` parts; a top-level `images` field is rejected by the providers.
    - `DecisionCapabilities` and `QuestionKinds` in the core, replacing 0.9.0's `SystemOneCapabilities` and `SystemOneQuestionKinds`, and a client answers `GetService` for `DecisionCapabilities`. New run-time checks MIN204 (Noul `WhenTrue`/`WhenFalse` on OpenAI), MIN205 (criterion `Examples`/`NotFor`) and MIN206 (images unsupported). `DecisionErrorKind.Refused = 13`.
    - the new package `Minos.NET.OpenAI`, in beta and written from OpenAI's docs: `OpenAIDecisionClient`, its options, `OpenAIDefaults` (`https://api.openai.com/v1/`, `OPENAI_API_KEY`, `OPENAI_BASE_URL` including `/v1`) and `AddOpenAIDecisionClient`.
    - provider differences documented in the guide.
    - AOT gates: SystemOne image call 2888 B, OpenAI typed call 3384 B, OpenAI image call 2776 B. The SystemOne typed call is 3256 B.
  - **Live tests through OpenRouter:** images on `perplexity/pplx-decider-v1.1-27b`, Clef on `cloudflare/clef-flash` (closes #151), and Luna on `openai/gpt-6-luna-decisions`, which runs only when the `MINOS_LIVE_LUNA` variable is 1. OpenRouter's zero-data-retention setting (https://openrouter.ai/settings/privacy) blocks Luna on this account; turning it off is the maintainer's call.
  - **#115** stays open for Phases 6.6 and 6.7; its analyzer item is covered at run time by MIN206, because image use is not statically knowable.
  - **CI fix after the merge:** Renovate #154 had moved `local-systemone.yml` to Python 3.15, and ollajev 0.4.0 requires Python >=3.12,<3.13, so the job failed on `main` from #154 on. It is back on 3.12, and a Renovate rule keeps it below 3.13.
  - #157 (0.10.0) merged: v0.10.0 is a GitHub release.
- **Milestone 6, Phase 6.6 (conformance suite):** complete on 2026-10-12.
  - **Merged:** #162, in the 0.11.0 release PR #163. Pre-push review PASS: `docs/plans/2026-10-11-phase-6.6-pre-push-review.md`.
  - **What shipped:**
    - `DecisionError.RequestId`, read from `x-request-id`, then `x-typesafe-request-id`, then `request-id` in the shared error mapper. Event 1002 logs it, and a failed call's span carries `minos.request_id`.
    - `Minos.NET.Conformance`, not packed until Phase 8.3: targets, seven probes, fifteen checks S1 to R3, a runner with live, record and replay modes, JSON and markdown reports. A check that cannot run is skipped, never passed.
    - The replay suite: no check may fail on any fixture, and each fixture skips exactly the expected checks.
  - **First recording:** Live smoke run 38201115464 on `main`, 2026-10-12. TypeSafe 51 passed, 0 failed, 5 skipped; OpenRouter 49 passed, 0 failed, 7 skipped. TypeSafe's errors carry `x-typesafe-request-id`, so `E3` passes there; OpenRouter's 400 and 401 carry no request-id header.
  - **Found by the recording and fixed in the complete-phase PR:** a recorded body dropped no account identifier, so OpenRouter's `user_id` would have been committed, and every exchange was written with the derived `isSuccess`. Both are left out now, and the fixture scan forbids `user_id`.
  - **Partly met:** the Milestone 6 item on recorded OpenAI fixtures. OpenAI's success fixtures are labelled `guide`; #161 tracks recording them once a key exists.
  - #163 (0.11.0) merged: v0.11.0 and v0.11.1 are GitHub releases.
- **Milestone 6, Phase 6.7 (Providers docs and samples):** complete on 2026-10-12. Every Milestone 6 phase is now complete.
  - **Merged:** #167 (`bfea1c8`), with the recordings in the complete-phase PR that closes #166. Pre-push review PASS: `docs/plans/2026-10-12-phase-6.7-pre-push-review.md`.
  - **What shipped:**
    - the Providers page: the presets, the merged capability matrix with the provider differences, switching providers, running a local server and adding OpenAI. The links into the moved sections were repointed.
    - the provider-switch sample, `samples/Minos.NET.Samples.ProviderSwitch`: it routes eight support tickets to a team with one Choice question, and `Minos:Active` or `--provider` picks TypeSafe, OpenRouter or a local server. No change under `src/`.
    - CI replays each file in the sample's `recordings/` folder with `--provider`.
  - **Recorded 2026-10-12:** Live smoke run 38214563649 recorded `typesafe.json` from `jev-1.13.0` and `openrouter.json` from `typesafe/jev-1.13-20260917`. Local systemone run 38212769290 recorded `local.json` from `Mapika/decider-2b-GGUF:Q4_K_M`. All three route every ticket to the same team. TypeSafe and OpenRouter answer 1.00 throughout, and the local model is less sure, 0.80 to 0.99.
  - **Moved to Milestone 7 after the audit,** both waiting on an OpenAI key and tracked in #161: a live run against OpenAI, and recorded OpenAI conformance fixtures.
- **Milestone 6, Phase 6.8 (One question set through both protocols):** complete on 2026-10-12, in #170 (`ec75f56`).
  - The gap phase from the first audit: `ProtocolParityTests` sends one generated set through the System One and the OpenAI client and pins each request body against its own protocol's fixture. Pre-push review PASS: `docs/plans/2026-10-12-phase-6.8-pre-push-review.md`.
  - v0.11.2 (#168) is a GitHub release. Release PR #171 (0.11.3) is open and carries #170's three commits.
- **Milestone 7 (1.0 release):** started 2026-10-12 with five phases: caching and rate-limiting stages (#143), the public API review, live verification, AOT and benchmark re-verification (#104), and the 1.0 publish (#145, #29, #28).
- **Milestone 6 (Provider-neutral core):** complete on 2026-10-12. The first audit failed with one fixable gap; the re-audit at ec75f56 passed (`docs/plans/2026-10-12-milestone-6-audit.md`). There is no tag; release-please owns releases.
- **Old Phase 5.5 (1.0 release):** removed from Milestone 5 and folded into Phase 7.4.
  - Its reviewed pipeline work sits on the local branch `phase/5.5-release`, not pushed:
    - inspection script;
    - publish job with a 0.x guard;
    - rescue workflow;
    - api-compat;
    - guide version line.
  - Task 3 there was implemented but not reviewed.
  - The SDD ledger is `.superpowers/sdd/2026-10-09-phase-5.5-1.0-release/progress.md`, local and git-ignored.
  - At Phase 7.4, rebase or replay that branch onto the renamed code and update the package ids.

## Open Decisions
- **Name: decided 2026-10-09: Minos.** The repository moves to `MarcelRoozekrans/Minos.NET` and leaves the ZeroAlloc org. Packages are `Minos.NET[.X]`, the namespace is `Minos`, analyzer IDs are `MIN`. See the Phase 6.1 spec. The repositioning as a provider-neutral decision client follows OpenAI's Decisions API and Cloudflare's Clef launching. The proposal is recorded verbatim in `docs/plans/2026-10-09-provider-neutral-direction.md`, items 1 to 6.
  - **Item 1, blocking:** rename packages, namespaces, `[JevQuestions]`, `IJevClient`, `JevError`, the JEV analyzer IDs and the docs site before the first NuGet publish.
  - Nothing is published under `ZeroAlloc.Jev` yet; both ids were still free on nuget.org on 2026-10-09.
- **Issues:** items 1–6 are tracked in #120 (new) and #115–#119, updated on 2026-10-09 to the revised text; #29 and #28 re-pointed to Phase 7.4.

## Blockers
- None. `phase/5.5-release` is superseded by Phase 7.5 and can be deleted.

## Recommended Next Step
1. Milestone 9, Local and private decisions, ran from 2026-10-21 to 2026-11-04 (design `docs/superpowers/specs/2026-10-21-milestone-9-design.md`). It revises the roadmap's "Hosted to local": the in-process ONNX spike and provider (#117) are parked, and a local decision server through the `Custom` or `VllmSemanticRouter` preset is the local path. Daedalus.NET is the first workload; its requirements are binding (off by default, decorate not replace, no state in logs or traces, redaction before persisting, erasure, shadow off the decision path, AOT clean). Phase 9.1, the decision recorder, is complete: `Minos.NET.Recording` shipped in 1.3.0 (#255). Milestone 8 is complete (audit `docs/plans/2026-10-17-milestone-8-audit.md`).
   - **Done since:** #230 shipped in 1.4.0. A cancelled dataset run keeps its paid results through `DatasetRunCanceledException`, and `minos calibrate` saves on Ctrl+C or SIGTERM; the calibration workflows run tool 1.4.0 (#265). #254, caching with a relative endpoint, shipped in 1.4.0 too.
   - **Outside the milestone:** #276 added `Minos.NET.Extensions.AI`, an `IDecisionClient` over `IChatClient`, and `ProbabilitySource` on every answer. It shipped in 1.5.0 (#278).
   - **1.6.0 (#286), on nuget.org for all ten packages on 2026-10-28:**
     - #285 closes #260: a probability or confidence outside 0 to 1 read off the wire is an `InvalidResponse`.
     - #284 closes #281: `MaxParallelCalls` limits the chat bridge's parallel calls per question set.
     - #287 closes #280: `CacheScope` lets a decision client scope its cache entries, so the chat bridge's `ProbabilityMode` no longer collides in the cache key.
     - #288 closes #279: evaluation results keep each answer's `ProbabilitySource`.
   - **Phase 9.2 (export to the dataset format) is complete** on 2026-10-30: PR #297, squash `16b54aa8`, with BEGIN_COMMIT_OVERRIDE for its three `feat:` lines and the docs line. Pre-push review PASS: `docs/plans/2026-10-28-phase-9.2-pre-push-review.md`.
     - **What shipped:** `DecisionDatasetExport` and `DatasetExportSummary` in `Minos.NET.Evaluation`, which now depends on `Minos.NET.Recording`; a signals companion file; `minos export`, which writes owner-only files on Unix; the "Exporting recorded decisions" section in `docs/datasets.md`.
     - **Found in review and fixed in the PR:** a repeated decision id across composed input is skipped so an export always loads; an unreadable records file is an input error, exit 2; the docs say an export is a copy of recorded state that a later erasure does not reach.
     - **Found by CI:** `tools/release/inspect_packages.py` lists each package's expected Minos dependencies; a new package dependency must be added there too.
   - **Phase 9.3 (shadow mode and its report) is complete** on 2026-10-31: PR #304, squash `75abc31c`, released in 1.8.0 (#305); the changelog lists all five BEGIN_COMMIT_OVERRIDE lines. It was planned on branch `phase/9.3-shadow`. The maintainer skipped the brainstorm questions, so the spec's decisions are my calls, and a builder check settled nine more.
     - **Spec:** `docs/superpowers/specs/2026-10-31-phase-9.3-shadow-design.md`.
     - **Plan:** `docs/superpowers/plans/2026-10-31-phase-9.3-shadow.md`, eight tasks; Tasks 2, 3 and 5 are marked opus.
     - **Key calls:**
       - The candidate's answers arrive as a second `WriteAsync` of the same record, so `IDecisionRecordSink` does not change. A custom sink must upsert by decision id when shadow mode is on.
       - The recorder drops a late shadow write after an erasure.
       - `ShadowOptions(candidate, dailyCap)` takes a required cap.
       - The report reads the record file, and `minos shadow-report` builds it.
     - **Built** subagent-driven on 2026-10-31: all eight plan tasks are done and reviewed. Build, all 18 test projects, pack validation (Recording against 1.3.0), and the AOT smoke and surface runs are green. Pre-push review PASS: `docs/plans/2026-10-31-phase-9.3-pre-push-review.md`.
     - **Changes on top of the plan, found in review:**
       - The stage registers the shadow before it queues the primary's record, with an uncounted `CancelShadow`, so a missed erasure cannot resurrect a decision.
       - The cap and the running count live on the `ShadowOptions` instance.
       - A candidate that ignores its token is released at `Timeout`.
       - `ShadowReport` gained `CalibrationPrimaryOnlyKeys` and `CalibrationCandidateOnlyKeys`.
       - Signals are split by agreement per question.
       - The shipped `UseRecording(builder, recorder = null)` became `UseRecording(builder)` plus `UseRecording(builder, recorder)`, as RS0026 requires. It is source and binary compatible, and ApiCompat is clean.
   - **Phase 9.4 (a shadow report on recorded traffic) is complete**; it was designed and planned on 2026-11-01 on branch `phase/9.4-shadow-traffic` (pushed; no PR yet). PR #306 closed 9.3 on `main`.
     - **Spec:** `docs/superpowers/specs/2026-10-31-phase-9.4-shadow-traffic-design.md`. A builder check found nothing open.
     - **Plan:** `docs/superpowers/plans/2026-11-01-phase-9.4-shadow-traffic.md`. PR 1 has five build tasks, and Task 2, the replay loop, is marked opus. Then Task 6, the approved run, and Task 7, PR 2 with the report folder.
     - **Maintainer's choices:**
       - The report is evidence only, with no switch verdict.
       - The replay waits for each decision's shadow write through a signalling sink decorator.
       - Execution is subagent-driven.
     - **Key calls:**
       - The new sample is `Minos.NET.Samples.ShadowReplay`. The item id is the decision id, and the confirmed outcome's source is `banking77-label`.
       - `ShadowOptions(local, dailyCap: 400)` with `MaxConcurrent = 1` and a 60 s `Timeout`.
       - `local-systemone.yml` gets a `job` input, `calibrate` by default or `shadow`, and a `shadow` job on `live-api` that runs tool 1.8.0's `shadow-report`.
       - The folder is `docs/reports/shadow/banking77/`, with `records.jsonl` committed for a rebuild test.
     - **PR 1, Tasks 1 to 5, built** subagent-driven on 2026-11-01, each task reviewed. The changes on top of the plan:
       - The loop class is `ShadowReplayLoop`, because a type named like its namespace trips MA0049. The command line lives in `ShadowReplayApp.RunAsync`, so its exit-2 paths are tested.
       - The sample deletes an existing `--records` file first, because `JsonlDecisionRecordSink` appends.
       - The replay runs with `--no-build` after a separate build step.
       - `docs/samples.md` and the root README count six samples, and five of them run offline.
       - In this sandbox, three ProviderSwitchSampleTests fail on the inotify instance limit of 128. This is environmental, and CI is the check.
     - **PR 1 merged** on 2026-11-01: #307, squash `d893febf`, with BEGIN_COMMIT_OVERRIDE. Pre-push review PASS: `docs/plans/2026-11-01-phase-9.4-pre-push-review.md`. CI found one more defect: the samples page's front matter held an unquoted `: `, which is invalid YAML. It is fixed, and `FrontMatterTests.UnquotedValues_AreValidYamlScalars` now guards every page.
     - **Task 6 done:** the run succeeded and ended with `items=400 decided=400 primary_failed=0 shadowed=400 waits_run_out=0`. TypeSafe served `jev-1.14.0`, not priced in `prices.json`; the maintainer supplied its price on 2026-11-01, 0.042 input and 0 output per million tokens, and the report was rebuilt from the records with it.
     - **Task 7 built** on branch `phase/9.4-shadow-report`: the folder `docs/reports/shadow/banking77/` with its README, `records.jsonl` at 2.0 MB, and the rebuilt report. `ReportFolderTests` gained `ShadowFolders`, `ShadowRunIds` and four shadow checks, including a byte-for-byte rebuild from the records; the calibration theories skip `shadow/`.
     - **Figures, for reference only:** agreement 0.96 on `intent`, 0.93 on `card_not_arrived`, 0.945 on `about_a_payment`; median latency 50.5 ms for TypeSafe and 4043.8 ms for the local model on a CPU runner.
     - **PR 2 merged** on 2026-11-01: #309, squash `fd8b7546`. Pre-push review PASS: `docs/plans/2026-11-01-phase-9.4-report-pre-push-review.md`. **Phase 9.4 is complete** on 2026-11-01.
   - **Phase 9.5 (the "Running decisions locally and privately" guide) is complete** on 2026-11-04. It was designed on 2026-11-03, and planned and built on 2026-11-04.
     - **Spec:** `docs/superpowers/specs/2026-11-03-phase-9.5-guide-design.md`, including "Decided by the maintainer during the build".
     - **Plan:** `docs/superpowers/plans/2026-11-04-phase-9.5-guide.md`.
     - **Maintainer's choices:**
       - The guide teaches the switch call: a checklist worked through on the Banking77 numbers. The report stays evidence only.
       - One small app from start to finish, with snippets in `Minos.NET.Docs.Tests`.
       - Approach A: `docs/running-locally.md` at sidebar position 14, after Recording.
       - The page names no project for the zero-data-retention case.
       - Execution is subagent-driven.
     - **Decided during the build (2026-11-04):**
       - `UseRecording(shadow, recorder)` needs the candidate when the pipeline is described, but a keyed DI candidate exists only once the container builds. The library therefore gains `UseShadowRecording(Func<IServiceProvider, ShadowOptions>)`, with the recorder taken from the Build services.
       - It is a new name, not an overload: a delegate overload makes the shipped `UseRecording(null)` ambiguous. An optional recorder parameter hits RS0026/RS0027.
     - **PR #313 merged** on 2026-11-04: `feat/recording-shadow-factory`, squash `381217c8`, `feat(recording): add UseShadowRecording...`. It was reviewed twice. Release build 0 warnings; Recording.Tests 187, Docs.Tests 617, AotSmoke.Tests 65; the linux-x64 AOT smoke run gives 241 PASS.
     - **PR #314 merged** on 2026-11-04: `phase/9.5-local-guide`, squash `4b157d92`, with BEGIN_COMMIT_OVERRIDE. Pre-push review PASS: `docs/plans/2026-11-04-phase-9.5-pre-push-review.md`. The old `phase/9.5-guide` holds only the spec and plan commits and can be deleted.
     - **#316** (complete phase 9.5) merged as `1b6928ec`.
     - **Release PR #315 (1.9.0)** merged as `f974539e` after its `release-tracking` check went green; the `ship-release-tracking` job had failed on a GitHub 500 and was re-run. v1.9.0 is tagged, and publish run 41831623981 pushed all ten packages with symbols to nuget.org on 2026-11-04; nuget.org lists `Minos.NET.Recording` 1.9.0.
   - **Milestone 9 audit: PASS** on 2026-11-04 at `f974539e`, with no gaps: `docs/plans/2026-11-04-milestone-9-audit.md`. All 18 local test projects pass (4,123 tests), and CI on `main` is green.
   - **Milestone 9 is complete** on 2026-11-04: #317 (audit PASS and completion) merged as `ad1402da`. No tag, because release-please owns releases.
   - **Milestone 10, Escalation (#119), started** on 2026-11-04 (design `docs/superpowers/specs/2026-11-04-milestone-10-design.md`, approved by the maintainer; planning PR from branch `milestone/10-escalation`).
     - **Maintainer's choices:** Daedalus.NET is the binding first workload; local first, then the zero-data-retention hosted decider; escalate only when the time left fits the target's expected latency; thresholds per question key in the stage options; two core stages, `UseEscalation` and `UseFallback`, in `Minos.NET/Pipeline`; the escalated answer wins even when less confident; the dotnet/extensions proposal is a draft the maintainer posts; Daedalus's adoption is outside the DoD.
     - **My calls, in the design:** a Noul is unsure when max(p, 1-p) is below its threshold; only unsure questions are re-asked, as a subset `QuestionSetDefinition`, and merged by key; the path per question is an additive init property on `DecisionResponse`; the deadline is an absolute `TimeProvider` timestamp, not in equality or the cache key; expected latency is configured per target, with no measured median; escalation composes outside fallback; re-asks carry `RetryAttempt` 0; the triage sample extends the provider-switch sample; costs come from `prices.json`; OpenAI is not shown live (#161).
     - **Constraint to remember:** the local model's median is about 4 s on a CPU runner, and Daedalus's whole decision budget is 5 s, so on that hardware escalation is mostly skipped for time.
   - **Milestone 10 planning PR #318 merged** as `94ca5e7a` on 2026-11-04.
   - **Phase 10.1 (Escalation middleware) is complete** on 2026-11-05: PR #323 merged as squash `acc5f397`, with BEGIN_COMMIT_OVERRIDE. Release PR #325 (1.10.0) lists all eight override lines.
     - **Branch:** `phase/10.1-escalation`, rebased on `main` at `ae5b80ec`, 39 commits. A force push to `phase-10.1-escalation-brainstorm` was denied, so the work moved to the new branch. The old remote branch holds only the spec and plan commits, and they are also on the new branch. Delete it after the merge, with the maintainer's approval.
     - **Spec and plan:** `docs/superpowers/specs/2026-11-04-phase-10.1-escalation-design.md` and `docs/superpowers/plans/2026-11-05-phase-10.1-escalation.md`. All eight tasks ran subagent-driven, each with a task review.
     - **Pre-push review PASS:** `docs/plans/2026-11-05-phase-10.1-pre-push-review.md`. The whole-branch review found 8 warnings and they were fixed in one wave. The Release build has 0 warnings, all 18 test projects pass, and the linux-x64 AOT smoke passes 255 checks.
     - **Names that changed from the spec's API block:**
       - `DecisionCall.ClientName`, not `Client`.
       - `RecordedAnswer.Reason`, the spec's name; the plan said `Route`.
       - The DI class is `KeyedEscalationDecisionClientBuilderExtensions`.
     - **Calls for Phase 10.2 to make:**
       - The escalation stage replaces a `Path` that its inner client already set, so `UseFallback` must decide how paths compose.
       - `ShadowRunner` does not copy `Deadline` to the shadow call.
       - Escalation telemetry lives in an internal `EscalationTelemetry` on `DecisionPath`. It is reported only on the response the stage built, through `Owner`.
       - A merged response's token and cost metrics sum all calls under the primary's model.
     - **Filed:** #322, the flaky Benchmarks `MockHostTests` port test.
     - **The four calls are settled** in the 10.2 spec: calls 9, 12, 10 and 11.
   - **Phase 10.2 (Provider fallback chain) is complete** on 2026-11-05: PR #328 merged as squash `9bcc8add`, with BEGIN_COMMIT_OVERRIDE. Release PR #325 (1.10.0) lists all eight override lines.
     - **Built** on branch `phase/10.2-fallback`, rebased on `main` at `22bff6ab` after #326 merged. It ran subagent-driven, with a task review per task, a whole-branch review and one fix wave.
     - **Spec and plan:** `docs/superpowers/specs/2026-11-05-phase-10.2-fallback-design.md` and `docs/superpowers/plans/2026-11-05-phase-10.2-fallback.md`. Tasks 1 to 6 and 8 to 10 are done and ticked.
     - **Task 7 (spec call 11, token metrics per call) is deferred** by the maintainer to #327. It is blocked on ZeroAlloc-Net/ZeroAlloc.Telemetry#241, which I filed: the generator cannot tag one measurement per element. Its Steps 2 to 6 stay unticked on purpose, so `complete-phase` must accept that Task 7 moved to #327.
     - **Maintainer's choices during the run:** call 11 moved to a follow-up; the public enum is `CallStatus` with `DecisionCall.Status` and the record member `status`, not `CallOutcome`, which clashed with the ground-truth "outcome" vocabulary; `Disposed` always stops the chain, whatever `ShouldFallBack` says.
     - **My rulings, all in the PR body:**
       - stage order is recording, telemetry, escalation, fallback, caching, retries, rate limiting;
       - after a cut, the next step's time check measures from the scheduled cut instant;
       - a step that answered the wrong question set keeps its usage, and `Usage` sums every call on the path, in both stages;
       - an outer escalation keeps a confident question's inner route unless it is `FellBack`;
       - a cached copy keeps its path calls as recorded, and `IsCached` marks the hit;
       - the record format is version 4 only when a call did not answer;
       - the AOT smoke was published for linux-x64 only.
     - **Verification:** Release build 0 warnings; all 18 runnable test projects pass; the linux-x64 AOT smoke gives 266 PASS with 0 IL2 and IL3 warnings, and the fallback allocation gate is at 0; the pack is clean.
     - **Release PR #325 (1.10.0)** was still open at the end of the run, so the ApiCompat baseline did not move.
   - **Next:**
     1. Done 2026-11-05: pre-push review PASS (`docs/plans/2026-11-05-phase-10.2-pre-push-review.md`), PR #328 merged, and `complete-phase` for 10.2, noting Task 7 moved to #327.
     2. **Phase 10.3 (Ticket-triage sample) is designed and approved** on 2026-11-05: `docs/superpowers/specs/2026-11-05-phase-10.3-ticket-triage-design.md`, on branch `phase/10.3-triage-brainstorm`, which builds on `chore/complete-phase-10.2` (PR #329, open). Rebase on `main` after #329 merges.
        - **Maintainer's choices:** the report covers accuracy and the confidence signal, so Banking77 (400 labelled items, one Choice and two Noul questions each), not hand-written tickets; fixed thresholds from the local calibration sweep, `intent` 0.85 and both Nouls 0.80; Daedalus's 5 s budget; TypeSafe as the target; a new `Minos.NET.Samples.TicketTriage` that builds its own report (no new CLI command).
        - **Builder check done;** its seven points are settled as my calls in the spec. Notable: the `calibrate` job's condition becomes `inputs.job == 'calibrate'`; the sample reads `prices.json` into `PriceTable` itself; no billed price probe.
        - **Done 2026-11-06:** the plan is written, `docs/superpowers/plans/2026-11-05-phase-10.3-ticket-triage.md` (12 tasks: Tasks 1 to 10 are PR 1, Tasks 11 and 12 are PR 2), and `list-phase-assumptions` is confirmed. The maintainer chose subagent-driven development in a fresh session. The plan's "Decisions made in this plan" section adds six calls on top of the spec. Open point: Task 3 Step 1 finds out whether `UseEscalation` returns a path when no question is unsure.
        - **Branch:** `phase/10.3-triage-brainstorm` on origin holds the spec, the plan and this state; PR #329 is still open, so rebase on `main` only after it merges. A locked worktree still has that branch checked out, so work on a local branch cut from `origin/phase/10.3-triage-brainstorm` and push back to that name.
        - **Done 2026-11-06:** Tasks 1 to 10 are built and reviewed, and PR 1 is open as #331, stacked on #329. The pre-push review is `docs/plans/2026-11-05-phase-10.3-pre-push-review.md` (PASS). The plan checkboxes for Tasks 1 to 10 are ticked; Tasks 11 and 12 are not.
        - **Resume here:** wait for the maintainer to merge #329 and #331, then retarget or rebase as needed. Tasks 11 and 12 then run from `main` in a fresh branch. Ask the maintainer through `AskUserQuestion` before the billed run, and before approving or merging the `.website` bot submodule PR with the Minos docs when it appears.
        - **Update 2026-11-06:** #329 and #331 are merged. The maintainer approved the billed run and it ran as Actions run 42230673543 (artifact `triage-local-typesafe-banking77`, kept 90 days). It decided all 400 items with 0 target calls, so nothing was billed: the local call took a median of 5.5 s and p95 6.1 s on the CI runner, over the fixed 5 s budget, and all 106 below-threshold questions ended as `NoTimeLeft`. The local answers scored 1112 of 1200 (0.9267). The maintainer chose to add a budget option and re-run. #332 adds `--budget-seconds` and the `triage_budget_seconds` workflow input.
        - **Update 2026-11-06, later:** #332 is merged. The maintainer approved the second run (`triage_budget_seconds=15`, Actions run 42239475037): 400 decided, 0 failed, 106 escalated questions over 104 target calls, priced at jev-1.14.0. The report folder `docs/reports/triage/banking77/` and its Docs test are in PR #334 (pre-push review PASS, `docs/plans/2026-11-06-phase-10.3-report-pre-push-review.md`). **Resume here:** when the maintainer has merged #334, run `complete-phase` for 10.3 (the plan checkboxes are all ticked), then ask the maintainer through `AskUserQuestion` before approving or merging the `.website` bot submodule PR with the Minos docs when it appears.
        - **Phase 10.3 closed 2026-11-06:** #334 is merged and `complete-phase` ran. Next: Phase 10.4, Confidence routing as a framework feature (a docs guide and a dotnet/extensions proposal draft for the maintainer to post), through `start-next-phase`. Still open: ask the maintainer through `AskUserQuestion` before approving or merging the `.website` bot submodule PR with the Minos docs when it appears.
        - **Phase 10.4 (Confidence routing as a framework feature) is complete** on 2026-11-07: PR #339 merged as `5f2847a2`, and the maintainer approved the proposal draft and will post it themselves. Next: `audit-milestone` for Milestone 10, then `complete-milestone`. Ask the maintainer through `AskUserQuestion` before approving or merging a `.website` bot PR that includes Minos docs (#127 was still open on 2026-11-07). Earlier note, kept: PR #339 was open (2026-11-07), branch `phase/10.4-confidence-routing`. Pre-push review PASS: `docs/plans/2026-11-07-phase-10.4-pre-push-review.md`. Spec `docs/superpowers/specs/2026-11-06-phase-10.4-confidence-routing-design.md` (approved), plan `docs/superpowers/plans/2026-11-07-phase-10.4-confidence-routing.md` (all ticked except Task 9 Step 4, on purpose).
          - **What shipped:** the `docs/escalation/` category (index plus thresholds, time-budget, fallback, composing-and-privacy and chat-model-target), position 18, with figures tied to the committed reports by tests; the proposal draft `docs/plans/2026-11-06-dotnet-extensions-decision-proposal-draft.md`; one sentence corrected in the triage report README.
          - **Maintainer's choices:** the proposal is a discussion first, with the API sketch appended; the guide is a concept page plus recipes; the pages live in a new Escalation category; history rewritten before the push to drop a private domain from three commits.
          - **Upstream finding:** dotnet/extensions already has an open decision-abstraction proposal (issue 7764), an experimental PR 7795 and a Layer 2 PR 7796. The draft is therefore a comment on 7764 with a narrower question (escalation per question on probability, and which decider answered). Where to post it is the maintainer's call. Before posting, re-check that those are still open and that 7795's API has not changed.
          - **Code over spec, recorded in the pages:** the deadline does not bound the first decider's call, except when a fallback stage sits inside escalation; a response the first client answers has no Path; the escalated answer replaces the first even when less confident.
          - **Resume here:** (1) CI on #339 and the maintainer's review; (2) ask the maintainer through `AskUserQuestion` whether they approve the draft and where to post it; (3) only after approval and the merge, tick Task 9 Step 4, set the draft approved in the spec status line, run `complete-phase` for 10.4 (ROADMAP and MILESTONE), and then `audit-milestone` for Milestone 10; (4) `.website` bot PR #127 was open on 2026-11-07 and covered orm, rest and telemetry; when a bot PR includes Minos docs, ask the maintainer through `AskUserQuestion` before approving or merging it. The SDD workspace `.superpowers/sdd/2026-11-07-phase-10.4-confidence-routing/` is git-ignored and local to the first checkout; delete it after the merge.
          - **Rulings I made during the run** (full list in that ledger): spec call 14's plain-domain denylist was replaced by a URL-host allowlist; the triage README budget sentence was corrected; running the snippets in tests was dropped; the milestone design's looser deadline wording was left alone.
   - **Milestone 11 position (2026-11-07):** Phases 11.1 and 11.2 merged. Phase 11.3 is deferred on #352: no `Microsoft.Extensions.AI.Abstractions` package with `IDecisionClient` exists (newest 10.11.0; `tools/upstream/find-decisions-package.sh` exited 1). Recheck with that script; on exit 0 run Tasks 2-5 of the 11.3 plan, attended. Next: the milestone 11 audit.
   - **Milestone 10 audit PASS and complete** on 2026-11-07: `docs/plans/2026-11-07-milestone-10-audit.md`, in the PR from `chore/audit-milestone-10` (never merged by me). No tag, because release-please owns releases; v1.10.0 carries `UseEscalation` and `UseFallback`. Open for the maintainer: post the approved dotnet/extensions comment (re-check issue 7764 and PR 7795 first); #327 waits on ZeroAlloc.Telemetry#241; `.website` bot PR #127 has no Minos docs, so no approval question yet. **Milestone 11 started** on 2026-11-07 (design `docs/superpowers/specs/2026-11-07-milestone-11-design.md`, approved): adapters both ways with the Microsoft.Extensions.AI decision abstraction, phased and with shipping gated on an upstream package. **Groomed 2026-11-07:** designs (approved) and plans for 11.1, 11.2 and 11.3, with guard checks 11.2 and 11.3. Next, done: Phases 11.1 and 11.2 merged, 11.3 deferred on #352 (see the Milestone 11 position above). PR 7795 has no released package yet.
        - **Earlier resume note, done:** once #332 is merged, ask the maintainer through `AskUserQuestion` before the second billed run, proposing `triage_budget_seconds=15` (`gh workflow run local-systemone.yml --ref main -f job=triage -f triage_budget_seconds=15`). Then Task 12 on a fresh branch from `main`: the folder `docs/reports/triage/banking77/` with the README field Budget, the first run's finding, and the Docs test; open PR 2 with `BEGIN_COMMIT_OVERRIDE`; `complete-phase` after the maintainer merges it. Ask the maintainer before approving or merging the `.website` bot PR.
        - **Rulings in PR 1:** the cost per 1,000 divides by the tickets that could be costed; the report credits the target only for `Escalated` questions; `TriageRun` disposes the local client and the app disposes the target; a missing or repeated record id exits 2.
        - **Earlier next step, done:** run `superpowers:subagent-driven-development` on Tasks 1 to 10, then `pre-push-review` and PR 1 (never merge it). Part 2 (Tasks 11 and 12) waits for PR 1 to merge and the maintainer's `AskUserQuestion` approval of the billed run. Original routing note: Two PRs: the sample, job, tests and docs first; then, after the maintainer approves the billed run from `main` (about 180 TypeSafe calls), the report folder.
     3. The `.website` bot submodule PR with the Minos docs has not appeared yet; .website#127 covers only orm, rest and telemetry. When one includes Minos, ask the maintainer before approving and merging it.
     4. Done 2026-11-05: the maintainer approved deleting the remote branches `phase-10.1-escalation-brainstorm` and `phase-10.2-fallback-brainstorm`, and both are gone.
   - **Waiting on the maintainer:** a peer message to the Daedalus session "daedalus: phase 3.3 Task 16 onward" saying the recorder shipped in 1.3.0. It needs approval in the app; the `daedalus-b9` session no longer exists. The #119 comment is posted.
2. Decided 2026-10-12: OpenAI is not verified in Milestone 7, because the maintainer has no OpenAI account. `Minos.NET.OpenAI` ships as 1.0.0, labelled unverified against the live API. #161 stays open.
3. Phases 7.1 to 7.5 are complete. On 2026-10-15 nuget.org reserved `Minos.NET` and `Minos.NET.*` to MarcelRoozekrans, which lifted the 409 "package ID is reserved" block. The Trusted Publishing policy is ci.yml, no environment, glob `*`. `gh workflow run ci.yml --ref v1.0.1 -f publish_to_nuget=true` ([run 38726515640](https://github.com/MarcelRoozekrans/Minos.NET/actions/runs/38726515640)) published all six packages as 1.0.1, with symbols. 1.0.0 was never published. `PackageValidationBaselineVersion` is 1.0.1, which closes #28. Milestone 7 is complete; its audit passed (`docs/plans/2026-10-15-milestone-7-audit.md`). Next: Milestone 8, Choosing a provider and a threshold, starting with `new-milestone`.
4. Releases go out when the maintainer merges the release-please PR. Renovate titles updates to shipped ZeroAlloc dependencies `deps:`, so raised floors reach the changelog. Consider narrowing the Trusted Publishing package glob from `*` to `Minos.NET*` on nuget.org.
5. Release PR #177 (0.12.0) merged on 2026-10-12.
6. Run `pre-push-review` on each feature branch before its PR, and keep the report in `docs/plans/`: the docs tests treat every file at the top of `docs/` as a site page.
7. Allocation gates run only in the published AOT smoke executable, not in `dotnet test`: publish and run it for any change under `src/`.

## Operational notes
- **Live keys:** `TYPESAFE_API_KEY` and `OPENROUTER_API_KEY` are in the `live-api` environment, which deploys only from `main`. Run the suite with `gh workflow run live-smoke.yml --ref main`. About 13 small billed calls per run, plus the image and Clef tests Phase 6.5 added and seven conformance probes per provider for TypeSafe and OpenRouter; Luna runs too when `MINOS_LIVE_LUNA` is 1. The run uploads the recorded fixtures as the `conformance-fixtures` artifact; copy them into `tests/Minos.NET.Conformance.Tests/Fixtures` through a PR. The same run records the provider-switch sample for TypeSafe and OpenRouter and uploads `typesafe.json` and `openrouter.json` as the `provider-switch-recordings` artifact; `local-systemone.yml` records `local.json` and uploads it as `provider-switch-local`. Download both into `samples/Minos.NET.Samples.ProviderSwitch/recordings/` with `gh run download` and commit them through a PR. A recorded sample call is billed too.
- **Website updates:**
  - .website's bot "update submodules" PRs hold their `build` run (`action_required`). Approve it with `gh api -X POST repos/ZeroAlloc-Net/.website/actions/runs/<id>/approve`, then merge with `--admin`, after asking the maintainer.
  - jev.zeroalloc.net only updates when that PR merges.
- **Org-wide publishing:** ZeroAlloc-Net/.github#49 tracks one shared publish workflow for the org. It no longer applies here: Minos publishes the way Thalos.NET does.
- **CI on a branch without a PR:** `gh workflow run ci.yml --ref <branch>`. Add `-f aot-smoke-runs=20` to repeat the AOT smoke run.

## What Phase 5.4 shipped
- **Live evidence:** Live smoke on `main`.
  - Probe [run 37913354273](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/actions/runs/37913354273): 8/8, the first run with a real TypeSafe key.
  - Post-merge [run 37918889031](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/actions/runs/37918889031): 12/13.
  - [Run 37925900075](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/actions/runs/37925900075): 13/13.
- **Aliases:**
  - TypeSafe answers `jev-latest` and `jev-preview` with `jev-1.13.0`, and accepts `jev-1.13.0` as a model. Its `/v1/models` lists only the two aliases.
  - OpenRouter answers `jev-latest` as `typesafe/jev-1.13-20260917`. It has no `jev-preview`: HTTP 400, "Model typesafe/jev-preview does not exist", because OpenRouter prefixes the alias itself.
  - `OpenRouter_Preview_IsRejectedAsAnUnknownModel` pins that rejection, and fails when OpenRouter starts offering the preview (#111).
- **Error bodies:**
  - TypeSafe's 422 is `{"detail":[{type, loc, msg, input, ctx}]}` and its 401 is `{"detail":{error_type, message}}`. OpenRouter's errors are `{"error":{message, code}}`.
  - Pinned in `JevErrorMapperTests`, and asserted live in `InvalidRequest_IsValidation`.
- **Retry-After:** not seen live; no 429 or 529 was met. TypeSafe's API docs say only to back off, and its Python SDK reads both headers. This is recorded in the guide.
- **Guide (`client-and-errors.md`):**
  - the real 422 example, and the `ValidationProblems.List` snippet, which skips malformed entries;
  - OpenRouter's error shape;
  - the Retry-After record;
  - model ids: aliases, versioned ids, and `jev-preview` as TypeSafe-only.
- **Website:** jev.zeroalloc.net had been stale since Phase 4.4, because .website#84 was never merged and so `Json = true` was still shown. It was merged on 2026-10-09 and the site now serves the current guide.

## What Phase 5.3 shipped
- `samples/ZeroAlloc.Jev.AotSurface` + `aot-surface` CI job: roots both packages (`TrimmerRootAssembly`, `TrimMode=full`) and instantiates every public open generic over an enum (rooting cannot instantiate `where T : struct` generics), so every public member is trim and AOT analysed; 0 warnings on win-x64 and linux-x64. A test fails if a new public generic is not instantiated.
- Entry-point coverage: `tests/ZeroAlloc.Jev.AotSmoke.Tests` rebuilds the smoke app's real compilation (same features, editorconfig options and generators) and requires a `[Covers("<PublicAPI line>")]` on a check that really calls each of the 137 public entry points; default interface methods count only when called on a type that does not override them; record members are excluded by `[CompilerGenerated]`.
- Measurement: flaky allocation gates were caused by the measuring loop (warm-up, then forced gen2 GC, then ArrayPool's trim drops the warmed arrays under high machine memory load, so the measurement pays to refill them). Fixed in Jev's helpers and upstream in ZeroAlloc.TestHelpers 1.5.1 (#62), now pinned; relative gates use `AssertNoMoreThanValueTask` (#73, #79 closed). #74's unit tests use `AllocationGate`. #68's creep was the same artefact: true costs unchanged across phases except -384 B from ZeroAlloc.Rest 3.2.1. The yielding disabled-logger check keeps a 16 B tolerance sized from 800 runs; Jev's async helpers wait for TestHelpers#65 (tracked in #104).
- Proof: the AOT smoke app passed 20 consecutive runs on win-x64 and 20 on linux-x64 CI.

## What Phase 5.2 shipped
- Client comparison benchmark in `benchmarks/compare/`: ZeroAlloc.Jev against a hand-written HttpClient + System.Text.Json client, JevSharp 0.2.0, TypeSafe.AI.Sdk 0.3.0, Jev.Net 0.4.0 (all MIT, checks in `docs/plans/2026-10-04-phase-5.2-library-checks.md`), TypeSafe's JS SDK 0.6.0 and Python SDK 0.7.2.
  - Mock: our own minimal Kestrel endpoint (WireMock dropped: its request log halved throughput), serving one recorded Jev answer, counting requests at `/count`.
  - Harnesses: .NET (`ZeroAlloc.Jev.Benchmarks.Compare`, BenchmarkDotNet for bytes), Node, Python; same per-call latency method, warm-up of the measured instance, 16-worker throughput, verified request counts. .NET latency runs in 20 interleaved rotating rounds; throughput order rotates per run. All .NET clients share one SocketsHttpHandler setup.
  - Runners `run.ps1`/`run.sh` + `cores.py` (mock and clients on separate physical cores, by core type on hybrid CPUs) + `merge.py`; reusable for the org-wide sweep via `--project`, `--results`, `--bench-root`.
  - CI: `benchmarks-compare.yml` smoke on PRs, full run on the `benchmarks:compare` label or dispatch.
  - Published in `docs/performance.md` from three CI runs on fcc4cee (`benchmarks/compare/results/ci-run-1..3.json`): ZeroAlloc.Jev had the lowest mean latency, the highest throughput (small lead over raw) and the fewest bytes per call in all three; every claim is tested against the JSON. Local idle-machine table tracked in #97.
- Investigation: the first-run 2x latency gap was a cold-JIT artefact of measurement order, not Jev; Jev's pipeline costs about 5.9 us CPU per call against 5.3 for raw.
- Upstream: ZeroAlloc.Rest#406 (per-call Accept header, unguarded metric tags, params array, Host read) fixed in 3.2.1 by the org session; adopted here (#95), every AOT budget tightened by about 384 B, Linux CI confirms.
- Versioning: builds read the release manifest; non-release builds are `<version>-local` (prereleases sort below their release); `-p:JevRelease=true` applies to build and pack (Phase 5.4 must pass it to both). A missing or malformed manifest fails the build clearly.
- Docs tests read the analyzer release history as one sequence, so cutting a release can't break them.

## What Phase 5.1 shipped
- API review: `docs/plans/2026-10-04-phase-5.1-api-review.md`, 59 types and 445 members, findings R1–R14 each linked to its fix; impact analysis `docs/plans/2026-10-04-phase-5.1-public-api-review-impact-analysis.md`.
- Breaking (all in `PublicAPI.Unshipped.txt`, 43 removed and 40 added lines):
  - `Json = true` removed from `[Noul]`, `[Choice]`, `[Score]`, `[Criteria]`, `[Level]` (#67); the generator's `JsonMinifier` and the JSON branches of JEV003 and JEV004 removed; JEV109 and the JEV108 analyzer descriptor removed (listed under Removed Rules); JEV108 stays as a run-time builder failure, documented in its own `diagnostics.md` section.
  - `JevError(kind, message)` with init properties `StatusCode`, `RetryAfter`, `Detail` (`JsonElement?`) and `Exception` (#24).
  - `JevErrorKind` numbered 1–12 with no zero member, plus `Disposed` (#23). CA1008 is not in the `latest-recommended` set, so no suppression.
  - Builder overloads that could never build removed (keyed Choice, keyed Score, enum Score without a configurator); `NoulAttribute.True`/`False` renamed `WhenTrue`/`WhenFalse`; public `ct` parameters renamed `cancellationToken`, and the guide and samples follow.
- Disposal (#25): a call in flight when its client is disposed returns `Disposed`; a disposed client never retries, owned or borrowed `HttpClient` (maintainer-approved ruling); a borrowed client's attempt already in flight keeps its own result. `DisposalGuardJevApi` sits inside the retry proxy and inspects only faulted attempts, so the success path allocates nothing.
- Telemetry (#85): ZeroAlloc.Telemetry 1.11.0, `ExceptionDescription = false` on every `[Trace]`; a thrown call's span carries `error.type` = the exception's `FullName` and no status description.
- Additive: `Noul` value equality (0 B AOT gate); `JevOptionSet<T>` hidden from IntelliSense; XML docs completed (R11–R14).
- Measurement notes: AOT absolute gates pass; figures crept since Phase 3 (non-yielding +~20 B, a yielding call 5254 → 5363 B), noted on #68 for Phase 5.3; the relative gates still flake (#79). #21 closed.

## What Phase 4.4 shipped
- ZeroAlloc-Net/.website#81 (open): `repos/jev` submodule, `apps/docs-jev` copied from docs-rest with `onBrokenLinks: 'throw'` and `planning`/`superpowers` excluded, a zeroalloc.net home-page entry (`available: true`, maintainer decision), README row and lockfile. Its `build` workflow passed.
- Logo: `assets/icon.svg` and `icon.png` are byte-identical copies of ZeroAlloc.Rest's shared icon (maintainer decision); pack tests pin both hashes and check the packed icon.
- README cut from 531 to about 95 lines: logo as a Markdown image (nuget.org renders no raw HTML), disclaimer and Status line verbatim, install, a compiled and tested example, one absolute jev.zeroalloc.net link per guide page, samples, building, testing and license. Tests check every site link against the site's routing (folder plus front-matter `id`, index pages, `slug: /`), anchors at h2 to h6, sidebar order, titles, absolute links and no raw HTML. The docs tests' heading ids matched a real Docusaurus build for all 17 pages.
- CI: `docs-site.yml` checks out .website, checks this repository out into `website/repos/jev`, and builds `@zeroalloc/docs-jev` on changes to `docs/**` or `assets/**`. Not a required check. `trigger-website.yml` now also dispatches on `assets/**`.
- Guide: `client-and-errors.md` names both ambiguous bare-null constructor calls, CS0121.
- Maintainer to-do: create the Cloudflare Workers project `za-docs-jev` and the `jev.zeroalloc.net` custom domain; until then the README's site links do not load. #29 has a note to reword the README Status line when publishing starts.

## What Phase 4.3 shipped
- The user guide in `docs/`, in the org's Docusaurus layout: getting-started (`slug: /`), question-types, typed-evaluation, question-sets-at-run-time, client-and-errors, dependency-injection, observability, native-aot, diagnostics, testing-your-code, patterns/ (with `_category_.json`), samples and performance. Maintainer decision: the guide is the single source of user docs; Phase 4.4 cuts the README to an overview, and every README reference fact now has a guide home.
- Every C# block is a compiled MarkdownSnippets region in `tests/ZeroAlloc.Jev.Docs.Tests`; each page's main example runs as a test. 318 docs tests, including front matter (ids, positions, the root slug), every internal link and anchor under the github-slugger rule (links that wrap across lines included), a `## Next` on every page, and tests tying copied tables and quoted figures to the code (JEV rules, AOT gates, `JevDefaults`, telemetry names, sample commands).
- Published scope excludes `docs/planning`, `docs/plans` and `docs/superpowers`, matching Phase 4.4's site exclusions.
- The docs tests reference `OpenTelemetry.Extensions.Hosting` 1.19.1 (test-only) so the observability page's wiring compiles; the packages still take no OpenTelemetry dependency, which a test checks.
- README fixes on the way: removing a defaults handler from Jev's client, and the telemetry notes (ZeroAlloc.Telemetry#184 is fixed in 1.11.0; adoption tracked in #85).
- Not reproduced: one docs test-host crash seen once during the final fix round, clean in six reruns.

## What Phase 4.2 shipped
- `samples/ZeroAlloc.Jev.Samples.Shared`: `SampleMode` (replay default, live, record), `ReplayHandler` (primary handler, answers by SHA-256 of the request body, fails with the re-record command), `RecordingHandler` (successful response bodies only, never headers), `RecordingSession` (throws on mixed models), `RecordingsFile` (bodies stored as raw JSON, LF-only), `SampleHost` (wires a mode onto `AddJevClient`; replay supplies a placeholder key). Live runs need no checkout; replay and record read and write the recordings in the clone.
- Three original samples recorded on OpenRouter (`typesafe/jev-1.13-20260917`, 2026-10-02), each crediting and linking its TypeSafe cookbook:
  - Guardrails: 15 authored messages, Strict and Lenient policies. Ruling: advice requests are review-only (`BlockAt` null); severity still blocks. g15 (indirect instruction probe, 0.61) is where the policies part on recorded answers: Strict blocks, Lenient reviews — a 0.01 margin, documented.
  - Intent routing: 12 travel requests; 8 of 12 need no language model. "asdf" came back as high-confidence Other, so it reaches a person by intent, not by the low-confidence rule (documented).
  - Re-ranking: 25 authored help-centre articles, keyword shortlist of 8, one fan-out request per query with a keyed Noul per candidate built at run time; hit@1 1/5 to 5/5, hit@3 2/5 to 5/5 (a small corpus and a deliberately weak baseline, documented).
- `tests/ZeroAlloc.Jev.Samples.Tests` (139 tests): every rule pinned on canned answers, every recorded decision pinned, report snapshots via ZeroAlloc.TestHelpers 1.5.0 `TextSnapshot.VerifyText`, and a recordings safety scan (key shapes, auth headers case-insensitive, exact entry shape).
- CI (maintainer request): the `build` job runs every discovered sample's real entry point in replay mode with an empty key and `timeout 120s`. Other ZeroAlloc repos only run their AotSmoke apps.
- Upstream: ZeroAlloc.TestHelpers #59 (`TextSnapshot`, BCL-only) filed and shipped in 1.5.0 by the org session.

## What Phase 4.1 shipped
- Core: `ConfidenceTier { Low, Medium, High }` and `readonly struct ConfidenceThresholds`. Its `default` means 0.5 and 0.9, the cut points TypeSafe's confidence guide uses in an example, so an unset value never classifies every answer as High; a value on a threshold goes to the higher tier and NaN is Low. `Normalized` on `Score<T>` and `KeyedScore`: Expected / (levels − 1), clamped, 0 below two levels.
- AOT: the `PatternHelpers` gate holds `Classify` and both `Normalized` properties to 0 B per call; the check tells a strict instance from the default.
- Docs: guides for fan-out, confidence routing, composite scoring and intent routing in `docs/patterns/`, with an index and a `## Patterns` README section. Every C# block comes from a `#region` in `tests/ZeroAlloc.Jev.Docs.Tests`, written in by MarkdownSnippets 28.5.0 (`mdsnippets.json`, local tool); each example runs against canned answers, a test fails when a snippet block has more than one source, and CI runs `dotnet mdsnippets` then `git diff --exit-code`.
- Maintainer ruling at the final review: the guides use our own example data (app-store reviews, shop refunds, pull-request rubrics, an IT helpdesk); TypeSafe's example data has no known reuse terms. Each guide links TypeSafe's pattern page.
- Lessons: MarkdownSnippets excludes directories only by bare name, and reads snippet regions from any untracked text file, including `.superpowers` review diffs, so `ExcludeSnippetDirectories` lists `.superpowers`.
- Issue filed: #79 (the relative AOT allocation gates compare two noisy measurements with zero headroom; one flaked once during verification).

## What Phase 3.4 shipped
- Core: public `JevClientOptions.Validate()` runs `JevClientSettings.Resolve`, the check every constructor runs, so it throws what the constructor would throw. The invalid-option cases live in one shared test source, `InvalidOptionsCases`.
- DI:
  - Every `AddJevClient` registration adds an internal `JevClientOptionsValidator` for its options name, plus `ValidateOnStart()`. A generic host fails at `StartAsync`; without a host the first resolve throws `OptionsValidationException` with the core's message.
  - New overloads `AddJevClient(IConfiguration)` and `AddJevClient(string name, IConfiguration)`. Binding is source-generated through `EnableConfigurationBindingGenerator`. New dependency `Microsoft.Extensions.Options.ConfigurationExtensions` 10.0.0.
- Plan-probe finding: `TryAddEnumerable` keeps one validator for every options name, because it compares implementation types. The validator is added on the first registration of a name instead.
- Behaviour changes, documented in the README:
  - Options are still validated when the app registers its own `IJevClient`; a test host needs a placeholder key.
  - Creating Jev's named `HttpClient` from the factory directly needs valid options, an API key included.
  - A configuration value the binder cannot convert fails at the same moment with the binder's `InvalidOperationException`.
- Cost: a client bound from configuration measures 4376 B per call under Native AOT, equal to a hand-built client, checked by a relative gate. Existing budgets are unchanged.
- ZeroAlloc.Validation.Options was dropped from the milestone; startup validation reuses the core's own rules.
- Maintainer decision still open: config errors carry the core's `(Parameter 'options')` suffix, which the spec keeps.

## What Phase 3.3 shipped
- New package `ZeroAlloc.Jev.DependencyInjection` with four overloads, all returning `IHttpClientBuilder`:
  - `AddJevClient()` and `AddJevClient(Action<JevClientOptions>)` register the default `IJevClient` singleton.
  - `AddJevClient(name)` and `AddJevClient(name, configure)` register keyed singletons, injected with `[FromKeyedServices(name)]`.
- How each registration is wired:
  - Named options: the default client uses `Options.DefaultName`, a keyed client uses its key.
  - A named `HttpClient`, `ZeroAlloc.Jev` or `ZeroAlloc.Jev:{name}`, with a pooled `SocketsHttpHandler` (2 min) and an infinite handler lifetime, configured through `JevClient.ConfigureHttpClient`.
  - The `HttpClient` is configured on the first registration of each name only, guarded by a private marker service. The client is registered with TryAdd, so an `IJevClient` the app registered itself wins.
- Maintainer decision: `AddJevClient` removes the factory's request loggers, which cost 344 B per call (4720 vs 4376 B). `.AddDefaultLogger()` on the builder restores them.
- Core: public `JevClient.ConfigureHttpClient(HttpClient, JevClientOptions?)` applies the timeout, the base address (only when none is set) and the User-Agent, and needs no API key. `EnsureValidTimeout` rejects a time-out above `int.MaxValue` ms up front, which fixed a half-configured client and a leaked owned client.
- Cost: a DI-resolved call measures 4376 B under Native AOT, equal to a hand-built client. A relative gate and an absolute 4864 B gate check this. Existing budgets are unchanged.
- The pack fixture no longer packs with `--no-build`, which used to let a stale build pass.
- The milestone's ZeroAlloc.Inject and ZeroAlloc.Rest.DependencyInjection dependencies were dropped as unneeded.
- Issues filed: #73 (adopt ZeroAlloc.TestHelpers#56's measuring API, implemented in TestHelpers PR #57 but not released yet) and #74 (hand-rolled zero-allocation tests can flake under load).
- Lesson: the ZeroAlloc org session is `zeroalloc-0f` this time; check ListAgents for its current name before messaging it.

## What Phase 3.2 shipped
- Internal `[Instrument("ZeroAlloc.Jev")] IJevOperations`, with four methods, implemented by `JevOperations` over the retry proxy. `JevClient` calls the generated `JevOperationsInstrumented`. Source and meter are both `ZeroAlloc.Jev`. No constructor changes.
- One GenAI CLIENT span per operation, `evaluate {model}` or `list_models`, with start tags and success/failure end tags. Failures get `error.type` = the `JevErrorKind` name and Error status with no description. The span nests each retried attempt's `ZeroAlloc.Rest` span.
- Metrics: `gen_ai.client.operation.duration` in seconds, the GenAI token histograms and counters (`gen_ai.token.modality=text`), and `jev.answer.confidence`, one point per Choice or Score answer. Each has explicit buckets.
- `Evaluated<T>` defers the model, usage and confidence reads from the pooled response until the proxy asks, which it does only while something listens. `GeneratedQuestionCount<T>` is now read on every typed call and is 0 for a malformed hand-written set.
- Cost with nothing listening:
  - 0 B on the raw path, list-models and synchronously completing typed and built-set calls.
  - About 211 B on an asynchronously completing typed or built-set call, for the unwrap. The limit is 344 B.
- Cost while listening: about 1.0–1.8 KB per call. New AOT budgets: 6272, 5440 and 5760 B while listening, and 5056 B for an async typed call with telemetry off. Existing budgets are unchanged.
- The AOT smoke app's yielding measurements now take the median of five runs, because the least of three made a logging check flaky.
- New runtime dependency ZeroAlloc.Telemetry 1.10.0. Its generator reaches consumers transitively and stays inert, which the pack tests assert.
- Upstream: ZeroAlloc-Net/ZeroAlloc.Telemetry#184 is filed by the ZeroAlloc org session. On the exception path the span gets the exception message as its description and no `error.type`. The README documents this. #68 has a comment on the third loose budget, `EvaluateBuiltSetRoundTrip`: 4736 B against 3656 B measured.
- Lesson: the plan quoted a stale 4288 B for the built-set call. `main` measured 3656 B. Re-measure baselines on `main` before a plan asserts them.

## What Phase 3.1 shipped
- `JevClient(JevClientOptions?, ILoggerFactory?)` and `JevClient(HttpClient, JevClientOptions?, ILoggerFactory?)`; category `ZeroAlloc.Jev.JevClient`; the four older constructors log nothing. `new JevClient(null, null)` is now CS0121 (accepted; it always threw).
- Six source-generated `[LoggerMessage]` events in internal `JevLog`, ids 1001–1006, none with more than six fields (a larger one generates a struct HLQ006 rejects). Success at Debug, failures and retries at Warning, unexpected exceptions at Error.
- Retried attempts are logged by the internal `LoggingJevApi` decorator between the ZeroAlloc.Resilience proxy and the transport, using the proxy's own `RetryPolicy`.
- Privacy: no state, instructions, criteria, answers, API key, headers or `JevError.Detail` in logs. `Network` and `InvalidResponse` messages are logged as a fixed text, because they can quote the request or response; the privacy tests found and closed a real leak of exception text on the network path.
- Cost: nothing with no logger or every level disabled, proven by an async discriminating check in the AOT smoke app (5254 B per call either way). An enabled logger adds 0 B on a synchronous call and about 480 B on a truly asynchronous one.
- New runtime dependency `Microsoft.Extensions.Logging.Abstractions` 10.0.0; its `[LoggerMessage]` generator reaches consumers transitively (NuGet/Home#6720) and stays inert.
- Issues filed: #67 (remove `Json = true` from attributes, deferred to Phase 5.1), #68 (tighten two AOT budgets, needs a linux-x64 re-measurement).

## What Phase 2.4 shipped
- `JevQuestionSet.CreateBuilder()`: Noul, enum and keyed Choice, enum and keyed Score questions with configurators (closed after their callback) and handles. `Build()` returns `Result<JevQuestionSet, JevError>` after checking the analyzers' rules with ZeroAlloc.Validation 2.0.3; failures come back as the new `JevErrorKind.InvalidQuestions` with `JevError.Failures`, warnings on `JevQuestionSet.Warnings`. `QuestionsUtf8` is byte-identical to the generator's for the same set, which a differential test pins.
- `JevAnswers.Get(handle)` reads `Noul`, `Choice<T>`, `Score<T>`, `KeyedChoice` and `KeyedScore` without allocating; a handle from another builder, a `default` handle or one added after the build throws `ArgumentException`. `IJevClient.EvaluateAsync(JevQuestionSet questionSet, JevContent state)` with its CancellationToken overload are default interface methods; `JevClient` overrides them on its pooled path.
- Shared single sources: `JevLimits` (generator, analyzers, library), `Utf8Keys`, the generator's linked `SnakeCase.cs` and `DiagnosticIds.cs`, and `SystemOneJsonEncoder`, which escapes as the generator does.
- Budgets: Build 7296 B, evaluating a built set 4736 B, parsing a built set 256 B, `JevAnswers.Get` 0 B. A 20-question built parse runs at 1.26× the generated one, so no key map.
- Maintainer decisions: enum options are read from the enum's public fields in declaration order under `DynamicallyAccessedMembers` (exception to the no-reflection goal, since `Enum.GetName` names aliases by the alias in larger enums; verified under Native AOT). NuGet flows ZeroAlloc.Validation's analyzers to consumers transitively (NuGet/Home#6720); they stay inert. Score answers require `legend`, as the TypeSafe API does (#61, fixed in #64).
- Upstream: ZeroAlloc-Net/ZeroAlloc.Validation#282 (InclusiveBetween with When ignored its upper bound) was fixed in 2.0.3 by the zeroalloc-ae session, which owns upstream ZeroAlloc work.
- Lesson: phase PRs are squash-merged, so a plain PR title makes release-please drop the whole phase. Put a `BEGIN_COMMIT_OVERRIDE` block in the PR body; after merging, confirm the entries appear in the release PR.

## What Phase 2.3 shipped
- `Examples` / `NotFor` in attributes, sent as a criterion object; object and array instructions and criteria; `state` helpers and the `JevContent` factories, with budgets and `ContentBenchmarks`. Merged as PR #58.

## What Phase 2.2 shipped
- `ZeroAlloc.Jev.Analyzers` reports every Jev diagnostic, and the generator reports none. New rules: JEV001–002 (Error: empty Choice or Score enum, from the SDK schema), JEV003 (Warning: blank text), JEV004 (Warning: a backticked name that matches no `State` member), JEV005 (Warning: the sketch's level and option ranges), JEV006 (Info: a Choice member without `[Criteria]`). JEV101–107 moved out of the generator, with #5–#11 fixed. Enum rules are local, so the IDE shows them. The analyzer also runs on generated code.
- Invalid sets get throwing stub properties, so command-line builds show the JEV error rather than CS9248.
- `ZeroAlloc.Jev.CodeFixes` inserts `[Criteria]` and `[Level]`. Its Roslyn `ImportAdder` workarounds are tracked in #51; upstream, dotnet/roslyn#85804 and a comment on #77119.
- The package ships the generator, analyzers and code fixes. `Microsoft.CodeAnalysis.CSharp.Workspaces` is pinned at `[5.0.0]`.

## What Phase 2.1 shipped
- `IJevClient.EvaluateAsync<T>` (string, `JsonElement`), `EvaluateUtf8Async<T>`, `EvaluateAsync<T, TState>` as default interface methods; `JevClient` overrides with a raw pooled-buffer path through `IJevApi.EvaluateRawAsync` and `JevRawSerializer`. Overload pairs without / with required `ct` (RS0026).
- `[JevQuestions(State = typeof(...))]` → `IJevQuestionSet<TSelf, TState>`; JEV107 for invalid State types (moves to the analyzers in 2.2).
- `JevClientOptions.Model`; value equality for `ProbabilityMap<T>`, `Choice<T>`, `Score<T>`.
- Allocation gates: typed round trip 3784 B / budget 4224 B (identical on linux-x64). Upstream: ZeroAlloc.Rest#362.

## What Phase 1.8 shipped
- The AOT smoke app enforces `AllocationGate` budgets (Parse 192 B, readers 0 B, `EvaluateAsync` 5120 B) and treats every warning as an error.
- `benchmarks/ZeroAlloc.Jev.Benchmarks` plus `benchmarks.yml` (org smoke gate; `smoke / benchmarks` not required); record the first full run in `docs/performance.md`.
- The generator is packed from `GetTargetPath`; `tests/ZeroAlloc.Jev.PackTests` checks the nupkg layout and dependencies.
- `trigger-website.yml` (user docs only); Phase 4.3 now targets the org website. Org issue ZeroAlloc-Net/.github#43.

## What Phase 1.7 shipped
- `tests/ZeroAlloc.Jev.Integration.Tests`: WireMock.Net 2.18.0 over real sockets, 15 tests, public API only, runs in the CI `build` job.
- `tests/ZeroAlloc.Jev.Live.Tests`: 6 live tests that run only with `JEV_LIVE=1` and the provider's key; `.github/workflows/live-smoke.yml` runs them on manual dispatch from the `live-api` environment.
- OpenRouter live evaluation passes with the default model `jev-latest` (run locally 2026-09-27).
- Maintainer to-do: create the `live-api` environment (deployment branches `main`), add `TYPESAFE_API_KEY` and `OPENROUTER_API_KEY`, dispatch **Live smoke**, then record below whether TypeSafe sends `Retry-After` and what the 422 body looks like.

## What Phase 1.6 shipped
- `JevClient` retries 429, 503/529, other 5xx, 408, network failures and client time-outs with exponential backoff through ZeroAlloc.Resilience 3.2.0's `[Retry]` on the internal `IJevApi`, honouring `retry-after-ms` and `Retry-After` capped by `MaxRetryDelay`; exhausted retries return the last `JevError`.
- Public options `MaxRetries` (2), `InitialBackoff` (500 ms), `MaxRetryDelay` (30 s), `Jitter` (true); `Timeout` is per attempt.
- `RetryAfterHeader` reads all RFC 9110 date forms, pivots RFC 850 years on the current date, clamps overflow and rejects non-finite `retry-after-ms`.
- Tracked: ZeroAlloc-Net/ZeroAlloc.Resilience#195 (the `JevClient.ThrowDeclined` unwrap is a workaround until it ships), ZeroAlloc-Net/ZeroAlloc.Resilience#197 (unused package dependencies), #38 (HLQ005 pragmas), #40 (`X-TypeSafe-Retry-Count` parity).
- Lesson (superseded 2026-09-30): this assumed merge commits. Phase PRs are squash-merged, and a plain title then drops the phase from the changelog; see Phase 2.4's lesson.

## What Phase 1.5 shipped
- Repository https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev, public; `main` protected by ruleset "Main" (required checks `build`, `aot-smoke`; pull requests with 1 approval; admin bypass for merges, since the only maintainer cannot approve their own pull request).
- Release PR #33 (`chore(main): release 0.1.0`) is open and stays open: releases and NuGet publishing wait until the maintainer declares the package mature. There is no publish job; the org's `NUGET_API_KEY` is visible to this repository, so any future publish workflow must be a deliberate step.
- Renovate is on the org configuration. It merged two dependency PRs into `main` before the ruleset existed; the deliberate `Microsoft.CodeAnalysis.CSharp` 5.0.0 pin is now guarded with the exact NuGet range `[5.0.0]` (a bare `5.0.0` means 5.0.0 or higher, which is why #34 appeared).

## What Phase 1.4 shipped
- Public `IJevClient` / `JevClient` (four constructors without optional parameters), `JevClientOptions` (`set` accessors), `JevProvider`, `JevError` / `JevErrorKind`; internal `IJevApi` over ZeroAlloc.Rest 2.1.0 with `[ErrorMapper(typeof(JevErrorMapper))]`, `JevClientSettings`, `RetryAfterHeader`.
- OpenRouter: `SystemOneResponse.Id` / `Provider`, `JevUsage.Cost`; `ListModelsAsync` returns `Unsupported` without a request; `TYPESAFE_BASE_URL` applies to TypeSafe only.
- Upstream issues filed: ZeroAlloc-Net/ZeroAlloc.Rest#335 (HLQ001 in generated code, which `ZeroAlloc.Jev.csproj` suppresses project-wide until it ships) and #336 (transitive dependency footprint).
- Follow-ups for later phases are listed at the end of the phase 1.4 plan.

## What Phase 1.3 shipped
- Runtime types in `ZeroAlloc.Jev`: `Noul`, `Choice<T>`, `Score<T>`, `ProbabilityMap<T>` (internal constructor), `JevOptionSet<T>`, `IJevQuestionSet<TSelf>`, the six question attributes, and `JevAnswerReader`, a public helper hidden from IntelliSense that the generated code calls.
- Generator `src/ZeroAlloc.Jev.Generator` (netstandard2.0, Roslyn 5.0.0): `QuestionsUtf8` as a pure-ASCII u8 literal, a `Parse` that dispatches to `JevAnswerReader`, and one private option set per Choice/Score question. It reports JEV101–JEV106.
- Decisions taken without the user while they were away. They are listed with what each costs if wrong in the session's final message, and recorded in the plan's "Follow-ups from the final review":
  - Work went directly on `main`, as the trunk conventions allow.
  - `LocationInfo` holds the `SyntaxTree`, so diagnostics are reported at in-source locations.
  - Subagent commits carry their own `Co-Authored-By: Claude Sonnet 5` or `Claude Haiku 4.5` trailers.
  - The `ProbabilityMap<T>` constructor is internal.

## Upstream check (2026-09-26)
- ZeroAlloc.Rest 2.1.0 fixed #298 (error body) and #300 (custom error type); 2.0.0 fixed #299 and #301 (breaking; see `docs/migrating-to-v2.md`).
- ZeroAlloc.Resilience 3.2.0 fixed #142 (`RetryWhen`) and #143 (`DelayHint`).
- ZeroAlloc.Validation 2.0.0 is released (breaking; the generator is now bundled).
- Still open: Telemetry #142, needed only by Phase 3.3.
- Milestone 1 has no upstream blockers.

## Open Decisions
- Decided 2026-09-27: the repository is public at https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev (`origin`, `main` unprotected, no PRs required). NuGet publishing, including alpha pushes, waits until the maintainer declares the package mature — no NuGet secret is configured.
- Decided 2026-09-27: the NuGet id `Jev.Net` is taken by another publisher, so the project becomes `ZeroAlloc.Jev` (package and root namespace), published from the ZeroAlloc.NET NuGet account with the GitHub repo in the ZeroAlloc-Net org. The rename is Phase 1.5, right after 1.4; Resilience moved to 1.6, Test harness 1.7, CI and release 1.8.
- Decided 2026-09-27: former phases 1.4 Transport and 1.5 Error model merged into 1.4 "Transport and error model"; Resilience is now 1.5, Test harness 1.6, CI and release 1.7. OpenRouter model listing fails fast with `JevErrorKind.Unsupported`; configuration is a `JevProvider` enum plus `JevClientOptions`; `JevError` is one sealed type with a `Kind` enum.
- Decided 2026-09-27 (phase 1.6): retry 429, 503/529, other 5xx, 408, network failures and time-outs; defaults mirror the official TypeSafe Python SDK.
- Phase 1.3 and 1.4 follow-ups are tracked as issues labelled `follow-up` on ZeroAlloc-Net/ZeroAlloc.Jev.

## Blockers
- None for Milestone 3's start.
- Still unknown until a TypeSafe live run (needs `TYPESAFE_API_KEY` and the `live-api` environment): whether TypeSafe sends `Retry-After`, the 422 body schema, and whether Phase 2.4's `BuiltQuestionSet_ParsesAKeyedChoice` passes.

## Recommended Next Step
Open and merge the Phase 5.3 PR, check its release-please entries, then Phase 5.4 (needs a TypeSafe key) or Phase 5.5's planning.




Open maintainer items:
- the `live-api` environment and the TypeSafe live run;
- record the performance baseline from a full Benchmarks run;
- decide #68, which now covers three gates;
- answer ZeroAlloc.Telemetry#184's two API questions;
- decide whether to report to dotnet/runtime that IHttpClientFactory's request loggers allocate 344 B per call even when no logger is enabled;
- Renovate PRs #70 and #71;
