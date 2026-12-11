---
id: extensions-ai-decisions
title: Microsoft.Extensions.AI decisions
sidebar_position: 1
description: How Minos relates to the experimental decision abstractions of Microsoft.Extensions.AI 11.1, and the adapter package that converts between the two.
---

# Microsoft.Extensions.AI decisions

Microsoft.Extensions.AI has decision abstractions: an `IDecisionClient` that answers binary, choice and score questions
with probabilities. They were proposed in
[dotnet/extensions issue 7764](https://github.com/dotnet/extensions/issues/7764) and merged into the `main` branch of
`dotnet/extensions` in December 2026: the abstractions in
[pull request 7795](https://github.com/dotnet/extensions/pull/7795), typed definitions in
[7796](https://github.com/dotnet/extensions/pull/7796), dependency injection and middleware in
[7999](https://github.com/dotnet/extensions/pull/7999), and an OpenAI adapter in
[7957](https://github.com/dotnet/extensions/pull/7957). Minos has its own `IDecisionClient` with the same three
question kinds. These pages compare the two.

## Status of the upstream API

The upstream API shipped in `Microsoft.Extensions.AI.Abstractions` 11.1.0, released in December 2026. It is
experimental: its types carry the `MEAI001` diagnostic, so it can still change in a later release.

The [mapping](mapping.md) is checked against that package. A test in the docs test project reads the public types of
the `Microsoft.Extensions.AI.Abstractions` assembly the repository builds with, and fails when the mapping page names an
upstream type or member it does not have, so moving to a newer release checks the mapping again.

## The adapter package

```shell
dotnet add package Minos.NET.Extensions.AI.Decisions
```

`Minos.NET.Extensions.AI.Decisions` is in beta. It brings `Minos.NET` and `Microsoft.Extensions.AI.Abstractions` 11.1.0,
its types are in the `Minos.Extensions.AI.Decisions` namespace, and each of them carries the upstream `MEAI001` marker,
because it changes with the upstream types it adapts. It holds two adapters:

- `AsMinosDecisionClient` returns an `UpstreamDecisionClient`, a Minos `IDecisionClient` over an upstream client, so the
  Minos pipeline (retry, escalation, fallback, caching, recording) can run over any upstream provider;
- `AsUpstreamDecisionClient` returns a `MinosDecisionClient`, an upstream `IDecisionClient` over a Minos client, so code
  written against the upstream API can use a Minos provider or a whole Minos pipeline.

Each adapter owns the client it wraps and disposes it with itself.

<!-- snippet: ExtensionsAiDecisions_Adapters -->
```cs
// The upstream decision abstractions are experimental, and so is every adapter type: opt in to MEAI001.
#pragma warning disable MEAI001
using Microsoft.Extensions.Caching.Memory;
using Minos;
using Minos.Extensions.AI.Decisions;

public static class DecisionAdapters
{
    // An upstream client answered by a Minos client or a whole Minos pipeline, for code written against
    // Microsoft.Extensions.AI. Disposing it disposes minos.
    public static Microsoft.Extensions.AI.IDecisionClient ToUpstream(IDecisionClient minos)
        => minos.AsUpstreamDecisionClient();

    // A Minos client over any upstream client, so Minos stages, here caching, run over it. Disposing it disposes upstream.
    public static IDecisionClient ToMinos(Microsoft.Extensions.AI.IDecisionClient upstream, IMemoryCache cache)
        => upstream.AsMinosDecisionClient().AsBuilder().UseCaching(cache).Build();
}
#pragma warning restore MEAI001
```
<!-- endSnippet -->

Upstream has no decision exception type. `MinosDecisionClient` throws a `MinosDecisionException` that carries the Minos
`DecisionError`, and `UpstreamDecisionClient` turns it back into that error. [The mapping](mapping.md) gives every
conversion.

Both adapters run under Native AOT: the smoke application calls each of them, and the whole-assembly check roots the
package, as [Native AOT](../native-aot.md) describes.

It is a different package from `Minos.NET.Extensions.AI`, which asks a Microsoft.Extensions.AI chat client
(`IChatClient`) decision questions. [Chat clients](../chat-clients.md) describes that one, and why a file that imports
both the `Minos` and the `Microsoft.Extensions.AI` namespaces needs aliases.

## What the mapping covers

[The mapping](mapping.md) has one table per area: the client interface, the request and its options, the question
kinds, the answers and their distributions, errors, metadata and capabilities, and the parts of Minos with no upstream
counterpart. Each row says whether the two sides map one to one, map with a loss, or have no counterpart, and what an
adapter does about it.

## Next

- [The mapping](mapping.md): every Minos decision type next to its upstream counterpart.
- [The client and its errors](../client-and-errors.md): the Minos client interface the adapters implement.
- [Question types](../question-types.md): the Minos question kinds the mapping starts from.
