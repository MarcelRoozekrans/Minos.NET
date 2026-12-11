# Minos.NET.Extensions.AI.Decisions

Adapters between Minos.NET decision clients and the decision abstractions of Microsoft.Extensions.AI
(`IDecisionClient` in `Microsoft.Extensions.AI.Abstractions` 11.1.0 and later).

**Beta.** The upstream decision abstractions are experimental, so every public type here carries their `MEAI001`
marker and can change with them. Opt in to `MEAI001` to use it.

```shell
dotnet add package Minos.NET.Extensions.AI.Decisions
```

Each entry point is named after the client it returns:

- `minosClient.AsUpstreamDecisionClient()` returns a `MinosDecisionClient`, an upstream `IDecisionClient` that asks the
  Minos client or pipeline.
- `upstreamClient.AsMinosDecisionClient()` returns an `UpstreamDecisionClient`, a Minos `IDecisionClient` that asks the
  upstream client, so Minos stages such as retry, escalation, fallback, caching and recording run over it.

Each adapter owns the client it wraps and disposes it.

Upstream has no decision exception type. `MinosDecisionClient` throws a `MinosDecisionException` that carries the Minos
`DecisionError`, and returns a Minos refusal as `UnansweredDecisionAnswer` values; `UpstreamDecisionClient` turns those
back into the same errors.

Both namespaces name some types the same, such as `IDecisionClient` and `DecisionRequest`. A file that imports both
`Minos` and `Microsoft.Extensions.AI` writes them with their namespace or with an alias.

The package is Native AOT-compatible. The docs at https://marcelroozekrans.github.io/Minos.NET/extensions-ai-decisions/
describe the adapters, and the mapping page gives every conversion.
