using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

namespace Minos.DependencyInjection;

// Resolves the keyed clients that UseEscalation and UseFallback name, and stops a cycle among them with a message that
// names the key. A keyed client is a factory registration that builds its pipeline synchronously on the resolving
// thread, so a key met again on this thread is a cycle. Microsoft.Extensions.DependencyInjection 10 does not detect such
// a cycle, and 11 reports it naming only the service type, so the guard records the client being built as well as its
// target: it then sees the cycle one step before the container would resolve the first client again. Each entry pairs the
// key with the services it is resolved from, compared by reference, so a factory that resolves a client from another
// container with the same key on this thread is not taken for a cycle, even when the two providers compare equal.
internal static class KeyedClientResolver
{
    // Shared by both stages, so a cycle that mixes escalation and fallback is found too.
    [ThreadStatic]
    private static HashSet<(IServiceProvider Services, string Key)>? t_resolving;

    public static IDecisionClient Resolve(IServiceProvider services, string? ownerKey, string targetKey, string stage)
    {
        var resolving = t_resolving ??= new HashSet<(IServiceProvider, string)>(EntryComparer.Instance);
        var ownerAdded = ownerKey is not null && resolving.Add((services, ownerKey));
        try
        {
            if (!resolving.Add((services, targetKey)))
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
                resolving.Remove((services, targetKey));
            }
        }
        finally
        {
            if (ownerAdded)
            {
                resolving.Remove((services, ownerKey!));
            }
        }
    }

    // The services by reference, the key by ordinal. The non-short-circuit & evaluates both, as both are cheap.
    private sealed class EntryComparer : IEqualityComparer<(IServiceProvider Services, string Key)>
    {
        public static readonly EntryComparer Instance = new();

        public bool Equals((IServiceProvider Services, string Key) x, (IServiceProvider Services, string Key) y)
            => ReferenceEquals(x.Services, y.Services) & string.Equals(x.Key, y.Key, StringComparison.Ordinal);

        public int GetHashCode((IServiceProvider Services, string Key) obj)
            => HashCode.Combine(RuntimeHelpers.GetHashCode(obj.Services), StringComparer.Ordinal.GetHashCode(obj.Key));
    }
}
