using Microsoft.Extensions.DependencyInjection;

namespace Minos.DependencyInjection;

// Resolves the keyed clients that UseEscalation and UseFallback name, and stops a cycle among them with a message that
// names the key. A keyed client is a factory registration that builds its pipeline synchronously on the resolving
// thread, so a key met again on this thread is a cycle. Microsoft.Extensions.DependencyInjection 10 does not detect such
// a cycle, and 11 reports it naming only the service type, so the guard records the client being built as well as its
// target: it then sees the cycle one step before the container would resolve the first client again.
internal static class KeyedClientResolver
{
    // Shared by both stages, so a cycle that mixes escalation and fallback is found too.
    [ThreadStatic]
    private static HashSet<string>? t_resolving;

    public static IDecisionClient Resolve(IServiceProvider services, string? ownerKey, string targetKey, string stage)
    {
        var resolving = t_resolving ??= new HashSet<string>(StringComparer.Ordinal);
        var ownerAdded = ownerKey is not null && resolving.Add(ownerKey);
        try
        {
            if (!resolving.Add(targetKey))
            {
                throw new InvalidOperationException(
                    $"{stage} found a cycle: the decision client '{targetKey}' leads back to itself through the clients it escalates or falls back to.");
            }

            try
            {
                return (services is IKeyedServiceProvider keyed ? keyed.GetKeyedService(typeof(IDecisionClient), targetKey) as IDecisionClient : null)
                    ?? throw new InvalidOperationException(
                        $"{stage} found no decision client keyed '{targetKey}': register one with AddDecisionClient(\"{targetKey}\", …) in the services passed to Build.");
            }
            finally
            {
                resolving.Remove(targetKey);
            }
        }
        finally
        {
            if (ownerAdded)
            {
                resolving.Remove(ownerKey!);
            }
        }
    }
}
