namespace Minos.Docs.Tests;

#region ExtensionsAiDecisions_Adapters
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
#endregion
