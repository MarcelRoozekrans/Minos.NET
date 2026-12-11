---
compress_memory: disabled
---

# Project Roadmap

> Source spec: `docs/superpowers/specs/2026-09-24-roadmap-design.md`

## Milestone 1: Foundation & core client [status: complete]
**Goal:** A working, AOT-clean `JevClient` covering both endpoints, with CI gates (tests, AOT smoke, benchmarks); NuGet publishing is deferred until the maintainer declares the package mature (#29).
**Started:** 2026-09-24
**Completed:** 2026-09-27
**Definition of Done:**
- [x] `JevClient` calls `POST /v1/systemone` (Noul, Choice, Score) and `GET /v1/models`, returning `Result<T, JevError>`
- [x] `[JevQuestions]` generator emits question JSON and parses answers, verified against the wire fixtures
- [x] 401/422/429/529, network failures and timeouts map to `JevError`; 429/529 retried honoring `retry-after`
- [x] WireMock.Net component tests and key-gated live smoke suite pass
- [x] AOT smoke app publishes with zero IL2xxx/IL3xxx warnings in CI
- [x] BenchmarkDotNet smoke gate and `AllocationGate` budgets in CI
- [x] release-please wired; NuGet publishing deferred (#29)

### Phase 1.1: Repo scaffolding [status: complete]
**Goal:** Solution skeleton following AdoNet.Async standards: `.slnx`, `Directory.Build.props`, analyzers, `.editorconfig`, commitlint, Renovate, logo placeholder.
**Surface:** Infra
**HelpWanted:** no
**Plan:** `docs/superpowers/plans/2026-09-24-phase-1.1-repo-scaffolding.md`
**Completed:** 2026-09-24

### Phase 1.2: Wire model [status: complete]
**Goal:** Request/response types mirroring the HTTP API, serialised via System.Text.Json source generation / ZeroAlloc.Serialisation.
**Surface:** Backend
**HelpWanted:** no
**Plan:** `docs/superpowers/plans/2026-09-24-phase-1.2-wire-model.md`
**Completed:** 2026-09-24

### Phase 1.3: Question generator core [status: complete]
**Goal:** Incremental `[JevQuestions]` source generator with its attribute and runtime types (`[Noul]`, `[Choice]`, `[Score]`, `[Criteria]`, `[Level]`, `IJevQuestionSet<TSelf>`, typed `Noul` / `Choice<T>` / `Score<T>`), emitting `QuestionsUtf8` and a `Utf8JsonReader` answer parser, verified against the Phase 1.2 wire model and fixtures. No transport, `EvaluateAsync` or analyzers. Change spec: `docs/superpowers/specs/2026-09-25-question-generator-roadmap-design.md`.
**Surface:** Backend
**HelpWanted:** no
**Plan:** `docs/superpowers/plans/2026-09-26-phase-1.3-question-generator-core.md`
**Completed:** 2026-09-27

### Phase 1.4: Transport and error model [status: complete]
**Goal:** Public `JevClient` (`IJevClient`) calling `/v1/systemone` and `/v1/models` on TypeSafe or OpenRouter through an internal ZeroAlloc.Rest 2.1.0 interface, returning `Result<T, JevError>` for every outcome via `[ErrorMapper]` — 401/422/429/529, other statuses, network failures, time-outs and unreadable responses. `JevClientOptions` with `JevProvider`, API key and base address from options or `TYPESAFE_API_KEY` / `OPENROUTER_API_KEY` / `TYPESAFE_BASE_URL`. Merges the former 1.4 Transport and 1.5 Error model (2026-09-27).
**Surface:** Backend
**HelpWanted:** no
**Plan:** `docs/superpowers/plans/2026-09-27-phase-1.4-transport-and-error-model.md`
**Completed:** 2026-09-27

### Phase 1.5: Rename to ZeroAlloc.Jev [status: complete]
**Goal:** Rename the package, root namespace, projects and generator references from `Jev.Net` to `ZeroAlloc.Jev` — the NuGet id `Jev.Net` is owned by another publisher (JohnCampionJr, since 2026-09-20). Covers namespaces, project and folder names, the solution, generator metadata names and emitted `global::` references, snapshots, PublicAPI files, package metadata and docs; the package is published from the ZeroAlloc.NET NuGet account with the repo in the ZeroAlloc-Net GitHub org. The result must fit the ZeroAlloc-Net org: conventions surveyed from the sibling repos (ZeroAlloc.Rest, .Results, .Resilience) for naming, layout, build props, package metadata, docs and CI shape; and Native AOT: a smoke app publishes with `PublishAot` and zero IL2xxx/IL3xxx warnings, with the `aot-smoke` CI job landing in this phase and becoming a required check.
**Surface:** Refactor
**HelpWanted:** no
**Plan:** `docs/superpowers/plans/2026-09-27-phase-1.5-rename-to-zeroalloc-jev.md`
**Completed:** 2026-09-27

### Phase 1.6: Resilience [status: complete]
**Goal:** ZeroAlloc.Resilience retry with exponential backoff on 429, 503/529, other 5xx, 408, network failures and time-outs, honouring `Retry-After` and `retry-after-ms`; `MaxRetries`, `InitialBackoff`, `MaxRetryDelay` and `Jitter` on `JevClientOptions`, defaulting to the official TypeSafe SDK's 2 retries, 500 ms, 30 s and jitter. Completes `RetryAfterHeader` (#18).
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-27-phase-1.6-resilience-design.md`
**Plan:** `docs/superpowers/plans/2026-09-27-phase-1.6-resilience.md`
**Completed:** 2026-09-27

### Phase 1.7: Test harness [status: complete]
**Goal:** Unit tests, WireMock.Net component tests, and a live smoke suite skipped when no API key is present — covering both TypeSafe direct and OpenRouter.
**Surface:** Infra
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-27-phase-1.7-test-harness-design.md`
**Plan:** `docs/superpowers/plans/2026-09-27-phase-1.7-test-harness.md`
**Completed:** 2026-09-27

### Phase 1.8: CI and release pipeline [status: complete]
**Goal:** Build/test, AOT smoke with `AllocationGate`, a BenchmarkDotNet smoke gate, release-please, a pack test verifying the packed nupkg carries the generator under `analyzers/dotnet/cs`, every trim and AOT warning promoted to an error, and a website trigger workflow that notifies the org site on `docs/` changes. Publishing to nuget.org and api-compat stay switched off until the maintainer declares the package mature; the repository itself is already public. Tracked: #28 (api-compat once a released baseline exists), #29 (NuGet publishing when mature); versioning is by release-please.
**Surface:** Infra
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-27-phase-1.8-ci-and-release-pipeline-design.md`
**Plan:** `docs/superpowers/plans/2026-09-27-phase-1.8-ci-and-release-pipeline.md`
**Completed:** 2026-09-27

## Milestone 2: Typed .NET API [status: complete]
**Goal:** Questions and answers become strongly typed, idiomatic C# with no reflection. They are declared as `[JevQuestions]` types or built fluently at runtime, evaluated through `EvaluateAsync<T>`, AOT-clean and within CI-enforced allocation budgets.
**Started:** 2026-09-27
**Completed:** 2026-09-30
**Design:** `docs/superpowers/specs/2026-09-27-milestone-2-design.md`
**Definition of Done:**
- [x] `[JevQuestions]` types evaluate end-to-end through `EvaluateAsync<T>` → `Result<T, JevError>`, with no reflection, plus raw `JsonElement` / string / UTF-8 overloads
- [x] All Jev diagnostics come from `ZeroAlloc.Jev.Analyzers` (JEV001–006, and JEV101–107 moved out of the generator); code fixes adding a missing `[Criteria]` or `[Level]` in `ZeroAlloc.Jev.CodeFixes`; #4–#11 closed
- [x] Structured instructions and criteria work in attributes and builders
- [x] Fluent builders cover all three question types, with runtime API-limit validation via ZeroAlloc.Validation
- [x] Every phase adds `AllocationGate` budgets and benchmarks for what it ships; the AOT smoke app stays clean; #12, #13 and #22 closed

### Phase 2.1: Typed evaluation [status: complete]
**Goal:** `EvaluateAsync<T>` returning `Result<T, JevError>`, with:
- typed state via `[JevQuestions(State = typeof(...))]` and a caller-supplied `JsonTypeInfo`;
- raw `JsonElement` / string / UTF-8 overloads;
- a non-breaking `IJevClient` shape (#22);
- the record-equality fix (#12) and the ProbabilityMap boxing fix (#13), with budgets and benchmarks.

**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-27-phase-2.1-typed-evaluation-design.md`
**Plan:** `docs/superpowers/plans/2026-09-27-phase-2.1-typed-evaluation.md`
**Completed:** 2026-09-27

### Phase 2.2: Analyzers and code fixes [status: complete]
**Goal:** `ZeroAlloc.Jev.Analyzers` hosts JEV001–006 (empty enums, empty text, state-member references, option and level guidance, missing criteria) and the JEV101–107 checks, which move out of the generator (#4; #5–#11 fixed along the way). `ZeroAlloc.Jev.CodeFixes` adds code fixes for a missing `[Criteria]` and a missing `[Level]`. Both are packed under `analyzers/dotnet/cs` and asserted by the pack tests.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-27-phase-2.2-analyzers-and-code-fixes-design.md`
**Plan:** `docs/superpowers/plans/2026-09-28-phase-2.2-analyzers-and-code-fixes.md`
**Completed:** 2026-09-28

### Phase 2.3: Structured instructions and criteria [status: complete]
**Goal:** `Examples` / `NotFor` in attributes, sent as a criterion object, which is a Jev.Net convention and not an API field; object and array instructions and criteria; and `state` helpers. This spans the attributes, the generator and the analyzers, with budgets for the new paths.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-28-phase-2.3-structured-instructions-and-criteria-design.md`
**Plan:** `docs/superpowers/plans/2026-09-28-phase-2.3-structured-instructions-and-criteria.md`
**Completed:** 2026-09-28

### Phase 2.4: Fluent question builders [status: complete]
**Goal:** Builders for runtime-defined Noul, Choice and Score questions that share the typed answer types, with:
- runtime API-limit validation via ZeroAlloc.Validation, using limits shared with the analyzers;
- allocation budgets and benchmarks for the builders.

**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-28-phase-2.4-fluent-question-builders-design.md`
**Plan:** `docs/superpowers/plans/2026-09-28-phase-2.4-fluent-question-builders.md`
**Completed:** 2026-09-30

## Milestone 3: .NET integration [status: complete]
**Goal:** Jev feels native in a .NET generic-host app: one-call registration, including keyed clients per provider; options bound from configuration and failing fast, carrying the retry and timeout settings; and structured logs, spans and metrics for tokens, latency and confidence. Logging and telemetry live in the core package, and the DI package wires them up. AOT-clean and within CI-enforced allocation budgets.
**Started:** 2026-09-30
**Completed:** 2026-10-01
**Design:** `docs/superpowers/specs/2026-09-30-milestone-3-design.md`
**Definition of Done:**
- [x] `ZeroAlloc.Jev.DependencyInjection` registers the client in one call, and keyed clients with their own options and `HttpClient`, over `IHttpClientFactory`
- [x] `JevClientOptions` bind from `IConfiguration` and fail fast on invalid values, validated at startup; retry and timeout settings are configurable this way
- [x] Source-generated `[LoggerMessage]` logging through `ILogger`, with no payload or key in logs and no cost without a logger
- [x] Spans and metrics for tokens, latency and confidence via ZeroAlloc.Telemetry, named per the GenAI conventions plus `jev.*`, nesting the `ZeroAlloc.Rest` span
- [x] Every phase adds `AllocationGate` budgets and benchmarks for what it ships, and existing budgets hold; the AOT smoke app exercises logging, telemetry and DI

### Phase 3.1: Logging [status: complete]
**Goal:** Source-generated `[LoggerMessage]` logging across `JevClient`, with constructor overloads that accept an `ILoggerFactory`.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-09-30-phase-3.1-logging-design.md`
**Plan:** `docs/superpowers/plans/2026-09-30-phase-3.1-logging.md`
**Completed:** 2026-09-30

### Phase 3.2: Telemetry [status: complete]
**Goal:** ZeroAlloc.Telemetry spans and metrics in the core package for tokens, latency and confidence, named per the GenAI conventions plus `jev.*`.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-01-phase-3.2-telemetry-design.md`
**Plan:** `docs/superpowers/plans/2026-10-01-phase-3.2-telemetry.md`
**Completed:** 2026-10-01

### Phase 3.3: DI package [status: complete]
**Goal:** `ZeroAlloc.Jev.DependencyInjection` with `AddJevClient(...)` and keyed clients over `IHttpClientFactory`, wiring logging and telemetry.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-01-phase-3.3-di-package-design.md`
**Plan:** `docs/superpowers/plans/2026-10-01-phase-3.3-di-package.md`
**Completed:** 2026-10-01

### Phase 3.4: Options and configuration [status: complete]
**Goal:** `IConfiguration` binding validated at startup with the core's own rules, with retry and timeout settings through configuration. Absorbs the roadmap's former Phase 3.5, configurable resilience (2026-09-30).
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-01-phase-3.4-options-configuration-design.md`
**Plan:** `docs/superpowers/plans/2026-10-01-phase-3.4-options-configuration.md`
**Completed:** 2026-10-01

## Milestone 4: Patterns & docs [status: complete]
**Goal:** A C# developer can learn Jev from its own docs site and apply TypeSafe's documented patterns in idiomatic C#, with thin allocation-free helpers, original runnable samples kept honest by replayed recordings, and a user guide served at jev.zeroalloc.net.
**Started:** 2026-10-02
**Completed:** 2026-10-03
**Design:** `docs/superpowers/specs/2026-10-02-milestone-4-design.md`
**Definition of Done:**
- [x] Pattern helpers ship in the core: a normalized Score value and a confidence-tier gate, allocation-free and exercised under Native AOT
- [x] Guides for fan-out, confidence routing, composite scoring and intent routing, with C# snippets that compile in CI
- [x] Original guardrails, intent-routing and re-ranking samples run as C# projects, live or from replayed recordings, and CI checks their decisions in replay mode
- [x] The user guide in `docs/` is served at jev.zeroalloc.net through ZeroAlloc-Net/.website
- [x] README carries the unofficial-client disclaimer and the logo, and links the site

### Phase 4.1: Pattern helpers and guides [status: complete]
**Goal:** Two allocation-free helpers, a normalized Score value and a confidence-tier gate with overridable defaults, plus guides for the four documented patterns with C# snippets that compile in CI.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-02-phase-4.1-pattern-helpers-design.md`
**Plan:** `docs/superpowers/plans/2026-10-02-phase-4.1-pattern-helpers.md`
**Completed:** 2026-10-02

### Phase 4.2: Cookbook samples [status: complete]
**Goal:** Original guardrails, intent-routing and re-ranking samples that run live or in replay mode from recorded OpenRouter answers, with CI checking their decisions in replay mode.
**Surface:** Docs
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-02-phase-4.2-cookbook-samples-design.md`
**Plan:** `docs/superpowers/plans/2026-10-02-phase-4.2-cookbook-samples.md`
**Completed:** 2026-10-02

### Phase 4.3: User guide [status: complete]
**Goal:** The user guide in `docs/`, in the org layout: getting started, every question type, typed evaluation and builders, DI and configuration, logging and telemetry, Native AOT, patterns and samples. Closes #16.
**Surface:** Docs
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-02-phase-4.3-user-guide-design.md`
**Plan:** `docs/superpowers/plans/2026-10-02-phase-4.3-user-guide.md`
**Completed:** 2026-10-02

### Phase 4.4: Docs site, logo and README [status: complete]
**Goal:** Register the repository in ZeroAlloc-Net/.website (`repos/jev` submodule and `apps/docs-jev` app) so `trigger-website.yml` publishes the guide to jev.zeroalloc.net; add a logo and slim the README to point at the site, keeping the disclaimer.
**Surface:** Docs
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-03-phase-4.4-docs-site-design.md`
**Plan:** `docs/superpowers/plans/2026-10-03-phase-4.4-docs-site.md`
**Completed:** 2026-10-03

## Milestone 5: 1.0 hardening [status: complete]
**Goal:** Harden the client before 1.0: a reviewed public API, benchmarks against hand-written .NET and TypeSafe's official JS and Python SDKs, a passing TypeSafe live run, and full-surface Native AOT verification. Re-scoped 2026-10-09: the 1.0 publish moved to Milestone 7, after the provider-neutral rework in Milestone 6 (`docs/superpowers/specs/2026-10-09-roadmap-design.md`).
**Started:** 2026-10-04
**Completed:** 2026-10-09
**Design:** `docs/superpowers/specs/2026-10-04-milestone-5-design.md`
**Definition of Done:**
- [x] Public API reviewed: sealing, naming, nullability and XML docs; #67, #23, #24 and #25 resolved; Telemetry 1.11.0 adopted (#85); #21 closed
- [x] Published benchmarks against a raw HttpClient + STJ client and the official JS and Python SDKs, on one local mock server
- [x] TypeSafe live suite passed once with a real key; `jev-latest` and `jev-preview` checked live
- [x] Full-surface AOT/trim verification green; #68, #73, #74 and #79 closed

### Phase 5.1: Public API review [status: complete]
**Goal:** Review and freeze the public surface (sealing, naming, nullability, XML docs), make the breaking changes #67, #23, #24 and #25, adopt Telemetry 1.11.0 (#85) and close #21.
**Surface:** Refactor
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-04-phase-5.1-public-api-review-design.md`
**Plan:** `docs/superpowers/plans/2026-10-04-phase-5.1-public-api-review.md`
**Completed:** 2026-10-04

### Phase 5.2: Benchmark suite [status: complete]
**Goal:** A raw .NET baseline in BenchmarkDotNet plus Node and Python harnesses running TypeSafe's official SDKs, all against one local mock server serving recorded Jev responses; results published.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-04-phase-5.2-benchmark-suite-design.md`
**Plan:** `docs/superpowers/plans/2026-10-04-phase-5.2-benchmark-suite.md`
**Completed:** 2026-10-04

### Phase 5.3: AOT, trim and measurement verification [status: complete]
**Goal:** Root both packages in a full-trim Native AOT publish with no IL2xxx or IL3xxx warnings, require the AOT smoke app to exercise every public entry point, fix the flaky allocation gates at their cause, and trace the allocation creep; closes #68, #73, #74 and #79.
**Surface:** Infra
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-04-phase-5.3-aot-and-measurement-verification-design.md`
**Plan:** `docs/superpowers/plans/2026-10-04-phase-5.3-aot-and-measurement-verification.md`
**Completed:** 2026-10-07

### Phase 5.4: Live and alias verification [status: complete]
**Goal:** Pass the TypeSafe live suite with a real key, record whether TypeSafe sends Retry-After and what its 422 body looks like, and check the `jev-latest` and `jev-preview` aliases live on both providers. Starts when the maintainer has a TypeSafe key.
**Surface:** Infra
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-09-phase-5.4-live-and-alias-verification-design.md`
**Plan:** `docs/superpowers/plans/2026-10-09-phase-5.4-live-and-alias-verification.md`
**Completed:** 2026-10-09
**Evidence:** Live smoke on main: probe [run 37913354273](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/actions/runs/37913354273) (8/8), post-merge [run 37918889031](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/actions/runs/37918889031) (12/13, OpenRouter rejects jev-preview, fixed in #111) and [run 37925900075](https://github.com/ZeroAlloc-Net/ZeroAlloc.Jev/actions/runs/37925900075) (13/13). TypeSafe answers jev-latest and jev-preview with jev-1.13.0 and accepts jev-1.13.0 as a model; OpenRouter answers jev-latest as typesafe/jev-1.13-20260917 and has no jev-preview.

## Milestone 6: Provider-neutral core [status: complete]
**Goal:** Rename to a vendor-neutral name and reshape the core around a neutral question model, an `IDecisionClient` and two protocol adapters, `/v1/systemone` and OpenAI's `/v1/decisions`, validated by a conformance suite, before any 1.0 API freeze.
**Started:** 2026-10-09
**Completed:** 2026-10-12
**Design:** `docs/superpowers/specs/2026-10-09-milestone-6-design.md`
**Audit:** `docs/plans/2026-10-12-milestone-6-audit.md`, PASS on re-audit
**Definition of Done:**
- [x] A vendor-neutral name is decided and applied to packages, namespaces, attributes, client and error types, analyzer IDs, the repository and the docs site; the fate of `ZeroAlloc.Jev` is decided
- [x] The generator emits a provider-neutral question set; serialization lives in protocol adapters
- [x] `IDecisionClient` with a builder pipeline carries retries, telemetry and logging
- [x] The same question type runs against TypeSafe, OpenAI and a local `/v1/systemone` server by configuration only, with capability flags and typed errors for unsupported combinations; the live OpenAI run moved to Milestone 7 (#161)
- [x] A conformance suite passes against recorded TypeSafe fixtures; recording OpenAI's moved to Milestone 7 (#161)
- [x] A Providers docs page documents the presets and the capability matrix

### Phase 6.1: Rename to Minos and move out of the ZeroAlloc org [status: complete]
**Goal:** Rename to Minos (`Minos.NET` packages, `Minos` namespace, `MIN` analyzer IDs, the approved type-naming rule) and move the repository to `MarcelRoozekrans/Minos.NET`. Follow the maintainer's personal-library conventions: an in-repo Docusaurus site on GitHub Pages, an own logo, no ZeroAlloc-org workflows. The README explains the name. No behaviour change (#120).
**Surface:** Refactor
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-09-phase-6.1-rename-design.md`
**Impact analysis:** `docs/plans/2026-10-09-phase-6.1-rename-impact-analysis.md`
**Plan:** `docs/superpowers/plans/2026-10-09-phase-6.1-rename-to-minos.md`
**Completed:** 2026-10-10

### Phase 6.2: Neutral question model and adapter boundary [status: complete]
**Goal:** The generator emits a provider-neutral question-set description; `/v1/systemone` serialization moves behind a protocol-adapter boundary, with no behaviour change (#115).
**Surface:** Refactor
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-10-phase-6.2-neutral-question-model-design.md`
**Impact analysis:** `docs/plans/2026-10-10-phase-6.2-neutral-question-model-impact-analysis.md`
**Plan:** `docs/superpowers/plans/2026-10-10-phase-6.2-neutral-question-model.md`
**Completed:** 2026-10-10

### Phase 6.3: IDecisionClient abstraction and pipeline [status: complete]
**Goal:** An `IDecisionClient` following Microsoft.Extensions.AI conventions, with a builder pipeline in which retries, telemetry and logging become stages (core of #119). The client chooses its protocol, and the parts Phase 6.2 left outside the seam move behind it: the endpoint path in `IDecisionApi`, finding `answers` in the response envelope, telemetry's `ResponseFields` and `ConfidenceValues`, `DecisionErrorMapper`, and the typed path of the default `IDecisionClient` interface methods, which still builds a raw `SystemOneRequest` for clients other than `DecisionClient`.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-10-phase-6.3-decision-client-pipeline-design.md`
**Plan:** `docs/superpowers/plans/2026-10-10-phase-6.3-decision-client-pipeline.md`
**Completed:** 2026-10-11

### Phase 6.4: /v1/systemone adapter [status: complete]
**Goal:** Configurable base URL and model with presets for TypeSafe, OpenRouter, vLLM-SR and local servers (Cloudflare Clef: #151); capability flags with typed errors naming provider and question; optional auth; keyed DI clients (#115).
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-11-phase-6.4-systemone-adapter-design.md`
**Plan:** `docs/superpowers/plans/2026-10-11-phase-6.4-systemone-adapter.md`
**Completed:** 2026-10-11

### Phase 6.5: OpenAI /v1/decisions adapter and image state [status: complete]
**Goal:** An adapter for OpenAI's Decisions API, its schema and question-type mapping verified against OpenAI's docs, and typed state that can carry images where a provider supports it (#115).
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-11-phase-6.5-openai-decisions-adapter-design.md`
**Plan:** `docs/superpowers/plans/2026-10-11-phase-6.5-openai-decisions-adapter.md`
**Completed:** 2026-10-11

### Phase 6.6: Conformance suite [status: complete]
**Goal:** Checks any endpoint's request and response shapes, multi-question requests, distributions, error shapes and model reporting, green against recorded TypeSafe and OpenAI fixtures (#116, conformance part).
**Surface:** Infra
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-11-phase-6.6-conformance-suite-design.md`
**Plan:** `docs/superpowers/plans/2026-10-11-phase-6.6-conformance-suite.md`
**Completed:** 2026-10-12

### Phase 6.7: Providers docs and samples [status: complete]
**Goal:** A Providers page with presets and the capability matrix, and a sample running one question type against three providers by configuration only.
**Surface:** Docs
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-12-phase-6.7-providers-docs-and-samples-design.md`
**Plan:** `docs/superpowers/plans/2026-10-12-phase-6.7-providers-docs-and-samples.md`
**Completed:** 2026-10-12

### Phase 6.8: One question set through both protocols [status: complete]
**Goal:** Close the Milestone 6 audit's gap: a test sends one generated question set through the `/v1/systemone` and OpenAI adapters and pins both request bodies, proving the set carries no wire JSON of its own (`docs/plans/2026-10-12-milestone-6-audit.md`, gap 1).
**Surface:** Backend
**HelpWanted:** no
**Plan:** _none; a bounded change approved in chat on 2026-10-12_
**Pre-push review:** `docs/plans/2026-10-12-phase-6.8-pre-push-review.md`
**Completed:** 2026-10-12, in #170

## Milestone 7: 1.0 release [status: complete]
**Goal:** Ship Minos.NET 1.0.0 on NuGet with an API worth freezing: the caching and rate-limiting stages, one review of the whole public surface, live, AOT and allocation checks on the final API, and every package published as 1.0.0 through release-please and Trusted Publishing, with api-compat guarding later changes. The OpenAI adapter ships as 1.0.0, labelled unverified against the live API.
**Started:** 2026-10-12
**Completed:** 2026-10-15
**Design:** `docs/superpowers/specs/2026-10-12-milestone-7-design.md`
**Audit:** `docs/plans/2026-10-15-milestone-7-audit.md`, PASS
**Definition of Done:**
- [x] The client has caching and rate-limiting pipeline stages (#143), documented; core gains no new package dependency
- [x] The whole public API, including the new stages, is reviewed, and `PublicAPI.Shipped.txt` describes 1.0.0
- [x] Live runs pass on the final API against TypeSafe, OpenRouter and a local `/v1/systemone` server
- [x] The OpenAI adapter is labelled unverified against the live API on the Providers page, its README and its NuGet description, pinned by a docs test
- [x] Native AOT and trim verification covers the whole public API with no warnings; every allocation budget is unchanged or tightened; the yielding checks use TestHelpers 1.7.0's async API (#104)
- [x] The pack tests run locally without hanging (#145)
- [x] 1.0.0 of every package is on NuGet through release-please and Trusted Publishing (#29), the guide states its version, the site links to NuGet, and api-compat guards later changes (#28)

Removed on 2026-10-12, because the maintainer has no OpenAI account: the live OpenAI run and the recorded OpenAI conformance fixtures, both moved here from Milestone 6. #161 stays open.

### Phase 7.1: Caching and rate-limiting stages [status: complete]
**Goal:** `UseCaching` and `UseRateLimiting` pipeline stages (#143). Rate limiting wraps `System.Threading.RateLimiting` and fails with a `RateLimited` error before a request is sent; caching keys on the definition, state and model, with its storage and its effect on usage and telemetry decided in the phase spec.
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-12-phase-7.1-pipeline-stages-design.md`
**Plan:** `docs/superpowers/plans/2026-10-12-phase-7.1-pipeline-stages.md`
**Evidence:** #176, merged 2026-10-12, in release PR #177 (0.12.0); pre-push review PASS, `docs/plans/2026-10-12-phase-7.1-pre-push-review.md`. The packages are `Minos.NET.Caching`, over `IMemoryCache` and an optional `IDistributedCache`, and `Minos.NET.RateLimiting`. HybridCache was dropped because it is not AOT-clean (dotnet/extensions#5624). Follow-up for 7.2: #175.

### Phase 7.2: Public API review of the whole surface [status: complete]
**Goal:** Review sealing, naming, nullability and XML docs across every package, the new stages included; add the OpenAI "unverified" label with its docs test; check #51's Roslyn issues.
**Surface:** Refactor
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-12-phase-7.2-public-api-review-design.md`
**Plan:** `docs/superpowers/plans/2026-10-12-phase-7.2-public-api-review.md`
**Evidence:** findings `docs/plans/2026-10-12-phase-7.2-api-findings.md`: 20 breaking findings, all approved by the maintainer on 2026-10-13, none rejected or amended, and 19 non-breaking ones. `PublicAPI.Shipped.txt` describes 1.0.0 in all six packages (cb3c423). Four guard tests in `SurfaceRuleTests`. The "Upgrading to 1.0" section in `docs/pipeline.md`. #175 closed by CACHE-01; #185 and #186 filed for 1.x; #51 commented, both Roslyn issues still open. 2,953 tests pass, the AOT smoke and surface publishes are clean, and every allocation budget is unchanged. Pre-push review PASS, `docs/plans/2026-10-12-phase-7.2-pre-push-review.md`.

### Phase 7.3: Live verification on the final API [status: complete]
**Goal:** Pass the live suites and the provider-switch sample against TypeSafe, OpenRouter and a local `/v1/systemone` server; each billed run needs the maintainer's approval.
**Surface:** Infra
**HelpWanted:** no
**Plan:** bounded phase, approved in chat on 2026-10-13: run the existing workflows on the final API and commit what they record. No spec or plan document.
**Evidence:** on 91cc456, the 1.0 API: Live smoke run 38373439809, approved by the maintainer, passed 17 live tests with 3 skipped, Luna off and the two local tests in their own workflow; the conformance probes passed, 51 and 49 checks with the rest skipped for a stated reason; both provider-switch recordings were made. Local systemone run 38370314508 passed its 2 tests and recorded `local.json`. The new fixtures and recordings differ only in request ids, dates and probabilities that moved by a point or two. The full suite passes on them. Pre-push review PASS, `docs/plans/2026-10-13-phase-7.3-pre-push-review.md`.

### Phase 7.4: AOT, trim and benchmark re-verification [status: complete]
**Goal:** Re-run the whole-surface AOT/trim check and the benchmarks on the final API with no allocation budget loosened, and move the yielding allocation checks to TestHelpers 1.7.0's async API (#104), re-measured over 30 or more runs.
**Surface:** Infra
**HelpWanted:** no
**Plan:** bounded phase, approved in chat on 2026-10-13. No spec or plan document.
**Evidence:** the ZeroAlloc packages moved to the versions Renovate proposed in #123, with Analyzers 1.11.0's new ZA0210 fixed at eight test sites. The AOT smoke app passed all 206 checks in 30 of 30 runs; the whole-surface publish with `TrimMode=full` has no warnings. The yielding checks use `AllocationGate`'s async API, closing #104; the `NullLoggerFactory` comparison's tolerance is 64 B per call, set over 60 runs, with ZeroAlloc.TestHelpers#76 filed for the gate's noise. No budget changed. The first full benchmark run, 38377937195, is the 1.0 baseline in `docs/performance.md`. Pre-push review PASS, `docs/plans/2026-10-13-phase-7.4-pre-push-review.md`.

### Phase 7.5: Publish 1.0 [status: complete]
**Goal:** Publish 1.0.0 the way Thalos.NET, Rag.NET and AdoNet.Async do: release-please, and NuGet Trusted Publishing from `ci.yml`'s `publish-nuget` job, rehearsed against a local feed. Reuse what still applies from the paused Phase 5.5 branch, such as the package inspection. Fix the pack-test hang (#145), then turn on api-compat (#29, #28), and add the NuGet links to the docs site's navbar and footer.
**Surface:** Infra
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-13-phase-7.5-publish-1.0-design.md`
**Plan:** `docs/superpowers/plans/2026-10-13-phase-7.5-publish-1.0.md`
**Completed:** 2026-10-15
**Evidence:** the release path is built and reviewed. `pack-validate` passes on GitHub; `publish-nuget` is gated to a dispatch on a `v*` tag and refuses 0.x; `RELEASING.md` describes it. #145 and #29 close with the phase PR. Pre-push review PASS, `docs/plans/2026-10-13-phase-7.5-pre-push-review.md`. Every push for 1.0.0 and 1.0.1 was refused with 409, because another owner's prefix reservation covered `Minos.NET*`. On 2026-10-15 nuget.org reserved `Minos.NET` and `Minos.NET.*` to MarcelRoozekrans, and [run 38726515640](https://github.com/MarcelRoozekrans/Minos.NET/actions/runs/38726515640) published all six packages as 1.0.1, with symbols, and attached the twelve files to the v1.0.1 release. 1.0.0 was never published. Package validation now compares each package with 1.0.1 (#28).

## Milestone 8: Choosing a provider and a threshold [status: complete]
**Goal:** A dotnet tool that measures accuracy, calibration, selective-prediction coverage, latency and cost per provider on a labeled dataset, and docs that use it to choose providers and thresholds.
**Started:** 2026-10-17
**Completed:** 2026-10-17
**Design:** `docs/superpowers/specs/2026-10-17-milestone-8-design.md`
**Definition of Done:**
- [x] A documented JSONL dataset format of state, questions and ground truth, with a loader
- [x] `Minos.NET.Evaluation`: accuracy, ECE and reliability per question kind on the number users gate on, a coverage/accuracy threshold sweep, latency and cost, as Markdown and JSON
- [x] `Minos.NET.Tool` (`minos calibrate`, `minos conformance`) on nuget.org
- [x] Committed calibration reports for TypeSafe, Clef Flash and the local model on a Banking77 sample
- [x] A "Choosing a provider and a threshold" guide backed by the tool

### Phase 8.1: Dataset format, loader and the Banking77 sample [status: complete]
**Goal:** The versioned JSONL format (state, questions, expected answers by key), shared later by the decision export (#118); its loader with line-numbered errors; and the Banking77 sample (CC BY 4.0) plus a small authored Score set, with attribution and a reproducible build script (#116).
**Surface:** Data
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-17-phase-8.1-dataset-design.md`
**Plan:** `docs/superpowers/plans/2026-10-17-phase-8.1-dataset.md`
**Completed:** 2026-10-17
**Evidence:** PR #224; pre-push review PASS, `docs/plans/2026-10-17-phase-8.1-pre-push-review.md`. The maintainer spot-checked the urgency labels on 2026-10-17, with three corrections, in Phase 8.4.

### Phase 8.2: Metrics and reports in Minos.NET.Evaluation [status: complete]
**Goal:** Accuracy, ECE, the reliability table, the threshold sweep, latency and cost from a run over a dataset through any IDecisionClient, one request per item, rendered as Markdown and JSON, with a dated price table for providers that report no cost (#116).
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-17-phase-8.2-metrics-design.md`
**Plan:** `docs/superpowers/plans/2026-10-17-phase-8.2-metrics.md`
**Completed:** 2026-10-17
**Evidence:** PR #229; pre-push review PASS, `docs/plans/2026-10-17-phase-8.2-pre-push-review.md`. Follow-up #228, partial results when a client exception stops a run, is decided in 8.3.

### Phase 8.3: The minos tool [status: complete]
**Goal:** `Minos.NET.Tool`, a dotnet tool with `calibrate` and `conformance` (bundling Minos.NET.Conformance) that reads the provider-switch configuration plus a model override, published to nuget.org through the release path (#116).
**Surface:** Infra
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-17-phase-8.3-tool-design.md`
**Plan:** `docs/superpowers/plans/2026-10-17-phase-8.3-tool.md`
**Completed:** 2026-10-17
**Evidence:** PR #231, which closed #228; pre-push review PASS, `docs/plans/2026-10-17-phase-8.3-pre-push-review.md`. The tool and Minos.NET.Evaluation publish with the 1.2.0 release PR. Follow-up #230, keeping finished results when a run is cancelled, needs a decision.

### Phase 8.4: Reports and the guide [status: complete]
**Goal:** Run `minos calibrate` on the sample against TypeSafe, Clef Flash and the local model, commit the reports, and write "Choosing a provider and a threshold" from them; each hosted run needs the maintainer's approval.
**Surface:** Docs
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-17-phase-8.4-reports-design.md`
**Plan:** `docs/superpowers/plans/2026-10-17-phase-8.4-reports.md`
**Completed:** 2026-10-17
**Evidence:** PR #234 and PR #235; pre-push reviews `docs/plans/2026-10-17-phase-8.4-part-1-pre-push-review.md` and `docs/plans/2026-10-17-phase-8.4-part-2-pre-push-review.md`.

## Milestone 9: Local and private decisions [status: complete]
**Goal:** Run decisions on a local decision server, offline and private, and show from recorded traffic that the local model decides well enough before switching: record, export, shadow, report, switch by configuration.
**Started:** 2026-10-21
**Completed:** 2026-11-04
**Design:** `docs/superpowers/specs/2026-10-21-milestone-9-design.md` (revises the roadmap design's "Hosted to local"; the in-process ONNX spike and provider, #117, are parked)
**Definition of Done:**
- [ ] `Minos.NET.Recording`: an opt-in decorator with a pluggable sink, redaction before persisting, outcomes by decision id, erasure by the app's key, AOT clean
- [ ] Export of recorded decisions to the Milestone 8 dataset format, loadable by `minos calibrate`
- [ ] Shadow mode off the decision path, with a daily cap, and an agreement and calibration report
- [ ] A committed shadow report of a hosted provider against the local model on recorded traffic
- [ ] A "Running decisions locally and privately" guide
- [ ] `Minos.NET.Recording` on nuget.org

### Phase 9.1: The decision recorder [status: complete]
**Goal:** An opt-in `IDecisionClient` decorator in `Minos.NET.Recording`, with a pluggable sink, a redaction hook, decision ids, confirmed and signal outcomes, and erasure, AOT clean, with file and in-memory sinks (#118).
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-22-phase-9.1-recorder-design.md`
**Plan:** `docs/superpowers/plans/2026-10-22-phase-9.1-recorder.md`
**Completed:** 2026-10-23
**Evidence:** PR #255, released in 1.3.0 (`Minos.NET.Recording` on nuget.org); pre-push review PASS, `docs/plans/2026-10-22-phase-9.1-pre-push-review.md`. Trimmed before release at the maintainer's request. Filed: #254, fixed in #258.

### Phase 9.2: Export to the dataset format [status: complete]
**Goal:** In `Minos.NET.Evaluation` and `minos`, turn recorded decisions and their confirmed outcomes into Milestone 8 dataset JSONL, document the record file and outcome schema, and prove the export runs through `minos calibrate` (#118).
**Surface:** Data
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-28-phase-9.2-export-design.md`
**Plan:** `docs/superpowers/plans/2026-10-28-phase-9.2-export.md`
**Completed:** 2026-10-30
**Evidence:** PR #297 (squash `16b54aa8`); pre-push review PASS, `docs/plans/2026-10-28-phase-9.2-pre-push-review.md`.

### Phase 9.3: Shadow mode and its report [status: complete]
**Goal:** A background candidate decorator in `Minos.NET.Recording`, off the decision's path, with a daily cap, writing candidate answers to the record. Plus the agreement and calibration report from recorded pairs, in `Minos.NET.Evaluation` and `minos`, with Milestone 8's code (#118).
**Surface:** Backend
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-31-phase-9.3-shadow-design.md`
**Plan:** `docs/superpowers/plans/2026-10-31-phase-9.3-shadow.md`
**Completed:** 2026-10-31
**Evidence:** PR #304 (squash `75abc31c`), released in 1.8.0 (#305) with all five changelog lines; pre-push review PASS, `docs/plans/2026-10-31-phase-9.3-pre-push-review.md`.

### Phase 9.4: A shadow report on recorded traffic [status: complete]
**Goal:** A sample replays the 400-item Banking77 set through the recorder and shadow mode, with TypeSafe as the primary and the local model as the candidate. The report is committed, and the hosted run needs the maintainer's approval.
**Surface:** Data
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-10-31-phase-9.4-shadow-traffic-design.md`
**Plan:** `docs/superpowers/plans/2026-11-01-phase-9.4-shadow-traffic.md`
**Completed:** 2026-11-01

### Phase 9.5: "Running decisions locally and privately" guide [status: complete]
**Goal:** The record, export, shadow, report and switch path as one guide, with the local server setup, backed by Phase 9.4's report (#118).
**Surface:** Docs
**HelpWanted:** no
**Spec:** `docs/superpowers/specs/2026-11-03-phase-9.5-guide-design.md`
**Plan:** `docs/superpowers/plans/2026-11-04-phase-9.5-guide.md`
**Completed:** 2026-11-04

## Milestone 10: Escalation [status: complete]
**Goal:** Fast decisions first: a local decision server answers, and only the questions it is unsure of go to a stronger decider within the time left, with a provider fallback chain on failure, as two core `IDecisionClient` stages, `UseEscalation` and `UseFallback`.
**Started:** 2026-11-04
**Completed:** 2026-11-07
**Design:** `docs/superpowers/specs/2026-11-04-milestone-10-design.md` (details the roadmap design's Milestone 10; Daedalus.NET is the first workload and its requirements are binding)
**Definition of Done:**
- [x] `UseEscalation` re-asks only the questions below their per-key threshold against a keyed target, merges the answers, skips escalation when the time left does not fit, and records the path per question on the response, span, counters and record
- [x] `UseFallback` moves through a chain of keyed clients on failure, composing with DI, `UseRetries` and `UseEscalation` in a documented, tested order
- [x] A ticket-triage sample with local-first decisions, escalation on low confidence and a committed report of the split by path, latency and cost
- [x] A guide turning confidence routing into a framework feature, and an approved dotnet/extensions proposal draft for the maintainer to post
- [x] The new API ships in a minor release, ApiCompat clean

### Phase 10.1: Escalation middleware [status: complete]
**Goal:** `UseEscalation` in the core: per-key thresholds, a partial re-ask merged by key, the time check, the path per question on the response, telemetry and the record (#119).
**Surface:** Backend
**HelpWanted:** no
**Design:** `docs/superpowers/specs/2026-11-04-phase-10.1-escalation-design.md`
**Plan:** `docs/superpowers/plans/2026-11-05-phase-10.1-escalation.md`
**Completed:** 2026-11-05

### Phase 10.2: Provider fallback chain [status: complete]
**Goal:** `UseFallback` in the core: a chain of keyed clients on failure, such as local, then Clef, then a hosted decider, sharing 10.1's time check and path, composing with DI, retries and escalation (#119).
**Surface:** Backend
**HelpWanted:** no
**Design:** `docs/superpowers/specs/2026-11-05-phase-10.2-fallback-design.md`
**Plan:** `docs/superpowers/plans/2026-11-05-phase-10.2-fallback.md`
**Completed:** 2026-11-05
**Deferred:** Task 7 (spec call 11, token metrics per call) moved to #327, blocked on ZeroAlloc-Net/ZeroAlloc.Telemetry#241; its Steps 2-6 stay unticked on purpose.

### Phase 10.3: Ticket-triage sample [status: complete]
**Goal:** Local-first ticket triage with escalation on low confidence, and a committed report of the split by path, latency and cost, from an approved hosted run (#119).
**Surface:** Mixed
**HelpWanted:** no
**Design:** `docs/superpowers/specs/2026-11-05-phase-10.3-ticket-triage-design.md`
**Plan:** `docs/superpowers/plans/2026-11-05-phase-10.3-ticket-triage.md`
**Completed:** 2026-11-06

### Phase 10.4: Confidence routing as a framework feature [status: complete]
**Goal:** The confidence-routing guide on the docs site, and a dotnet/extensions proposal draft for the maintainer to post (#119).
**Surface:** Docs
**HelpWanted:** no
**Plan:** `docs/superpowers/plans/2026-11-07-phase-10.4-confidence-routing.md`
**Completed:** 2026-11-07

## Milestone 11: Microsoft.Extensions.AI decision adapters [status: active]
**Goal:** Use Minos and the dotnet/extensions decision abstraction together: a Minos client wrapped as the upstream `IDecisionClient` and the reverse, so escalation and fallback work over upstream providers. Shipping waits for an upstream package.
**Started:** 2026-11-07
**Design:** `docs/superpowers/specs/2026-11-07-milestone-11-design.md`
**Definition of Done:**
- [ ] A tested mapping of the Minos and upstream decision types on the docs site, and a gap list for the upstream discussion
- [ ] Adapters both ways pass the applicable conformance checks and round-trip the same answers; `UseEscalation` and `UseFallback` run over an upstream-backed client, path included
- [ ] The adapter package builds against a pinned local build of the upstream PR head and stays unpacked until an upstream package exists
- [ ] If an upstream package with the decision types exists: shipped as a beta in a minor release, ApiCompat clean; otherwise the publish is a tracked issue

### Phase 11.1: Mapping and gap analysis [status: pending]
**Goal:** A tested mapping between the Minos and upstream decision types, a docs page, and a short gap list for the upstream discussion.
**Surface:** Docs
**HelpWanted:** no
**Design:** `docs/superpowers/specs/2026-11-07-phase-11.1-mapping-design.md`
**Plan:** `docs/superpowers/plans/2026-11-07-phase-11.1-mapping.md`

### Phase 11.2: Adapters [status: pending]
**Goal:** The two adapters in a new unpacked package, with conformance, round-trip and pipeline tests, built against a pinned local build of the upstream PR head.
**Surface:** Backend
**HelpWanted:** no
**Design:** `docs/superpowers/specs/2026-11-07-phase-11.2-adapters-design.md`
**Plan:** `docs/superpowers/plans/2026-11-07-phase-11.2-adapters.md`

### Phase 11.3: Publish when upstream ships [status: pending]
**Goal:** Pack and release the package as a beta against the first upstream package that contains the decision types, or record the wait as an issue and keep the phase pending with a Deferred line naming the issue.
**Surface:** Infra
**HelpWanted:** no
**Design:** `docs/superpowers/specs/2026-11-07-phase-11.3-publish-design.md`
**Plan:** `docs/superpowers/plans/2026-11-07-phase-11.3-publish.md`
**Unblocked:** `Microsoft.Extensions.AI.Abstractions` 11.1.0 shipped the decision types (#415, 2026-12-11). Tasks 2-5 ran attended on 2026-12-11: the adapters build against the package and pack as a beta. The phase completes when the release PR that ships the package merges, which is the maintainer's call.

## Later: not scheduled
Work with an issue but no milestone yet. Each needs a milestone design before it is planned.
- **A robust decision-policy layer** (#124): paraphrase ensembling, recalibration and cost-aware thresholds. It builds on Milestone 8's calibration reports and Milestone 9's recorded outcomes.
- **Precedent-based decisions with a human review loop** (#125). It depends on #124, Milestone 9's recorder and Milestone 10's escalation, and it first needs a decision on which repository it belongs in.
