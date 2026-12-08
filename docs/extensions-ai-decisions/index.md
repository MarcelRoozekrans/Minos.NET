---
id: extensions-ai-decisions
title: Microsoft.Extensions.AI decisions
sidebar_position: 1
description: How Minos relates to the experimental decision abstractions proposed for Microsoft.Extensions.AI, which commit the comparison was checked against, and what the adapter package does.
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

The upstream API is experimental. It is merged but not yet in a released NuGet package, and its types carry the
`MEAI001` experimental diagnostic, so it can still change before it ships.

So Minos compares against one commit. The file
[`tools/upstream/decisions-pin.json`](https://github.com/MarcelRoozekrans/Minos.NET/blob/main/tools/upstream/decisions-pin.json)
names the repository, `dotnet/extensions`, and the commit `8cd9df35b8582c9d61a58ef52dd6abc7f8a7b78e` on its `main`
branch, with the date it was checked. The script `tools/upstream/build-decisions.sh` clones that commit and builds
`Microsoft.Extensions.AI.Abstractions` from it. A test in the docs test project loads that build and fails when the
mapping page names an upstream type or member it does not have. Moving to a newer commit is a deliberate change to the pin
file, and the mapping is checked again when it moves.

## The adapter package

`Minos.NET.Extensions.AI.Decisions` holds two adapters:

- a Minos `IDecisionClient` over an upstream client, so the Minos pipeline (retry, escalation, fallback, caching,
  recording) can run over any upstream provider;
- an upstream `IDecisionClient` over a Minos client, so code written against the upstream API can use a Minos provider or
  a whole Minos pipeline.

The adapters are in the repository and built, but not published until Phase 11.3, which waits for a released upstream
package. They build only against the upstream assembly from `tools/upstream/build-decisions.sh`, in the `Decisions`
configuration; [the project README](https://github.com/MarcelRoozekrans/Minos.NET/blob/main/src/Minos.NET.Extensions.AI.Decisions/README.md) gives the commands.

It is a different package from `Minos.NET.Extensions.AI`, which asks a Microsoft.Extensions.AI chat client
(`IChatClient`) decision questions. [Chat clients](../chat-clients.md) describes that one.

## What the mapping covers

[The mapping](mapping.md) has one table per area: the client interface, the request and its options, the question
kinds, the answers and their distributions, errors, metadata and capabilities, and the parts of Minos with no upstream
counterpart. Each row says whether the two sides map one to one, map with a loss, or have no counterpart, and what an
adapter does about it.

## Next

- [The mapping](mapping.md): every Minos decision type next to its upstream counterpart.
- [The client and its errors](../client-and-errors.md): the Minos client interface the adapters implement.
- [Question types](../question-types.md): the Minos question kinds the mapping starts from.
