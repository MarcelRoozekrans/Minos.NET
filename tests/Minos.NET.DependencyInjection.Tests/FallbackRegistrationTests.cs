using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Results;

namespace Minos.DependencyInjection.Tests;

/// <summary>The by-key <c>UseFallback</c>, which asks keyed clients registered with <c>AddDecisionClient</c> after the inner one fails.</summary>
public sealed class FallbackRegistrationTests
{
    private static readonly DecisionContent State = DecisionContent.FromString("Card was charged twice");

    private static QuestionSetDefinition Triage() => new(
        QuestionDefinition.Noul("is_urgent", DecisionContent.FromString("Is this urgent?")));

    [Fact]
    public async Task Keyed_steps_resolve_from_the_container()
    {
        var backup = new TestClient(fail: false);
        var services = new ServiceCollection();
        services.AddDecisionClient("backup", _ => backup);
        services.AddDecisionClient(_ => new TestClient(fail: true))
            .UseFallback(new KeyedFallbackStep("backup", TimeSpan.Zero));
        using var provider = services.BuildServiceProvider();

        var result = await provider.GetRequiredService<IDecisionClient>().EvaluateAsync(new DecisionRequest(Triage(), State));

        Assert.True(result.IsSuccess);
        Assert.Equal(1, backup.Calls);
    }

    [Fact]
    public async Task Steps_are_named_by_their_keys()
    {
        var services = new ServiceCollection();
        services.AddDecisionClient("first", _ => new TestClient(fail: true));
        services.AddDecisionClient("second", _ => new TestClient(fail: false));
        services.AddDecisionClient(_ => new TestClient(fail: true))
            .UseFallback(new KeyedFallbackStep("first", TimeSpan.FromMilliseconds(5)), new KeyedFallbackStep("second", TimeSpan.FromMilliseconds(7)));
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IDecisionClient>();

        var response = (await client.EvaluateAsync(new DecisionRequest(Triage(), State))).Value;

        var options = client.GetService<FallbackOptions>()!;
        Assert.Equal(["first", "second"], options.Steps.Select(s => s.Name));
        Assert.Equal([TimeSpan.FromMilliseconds(5), TimeSpan.FromMilliseconds(7)], options.Steps.Select(s => s.ExpectedLatency));
        Assert.Equal(["primary", "first", "second"], response.Path!.Calls.Select(c => c.ClientName));
    }

    [Fact]
    public void A_missing_key_throws_naming_it()
    {
        var services = new ServiceCollection();
        services.AddDecisionClient(_ => new TestClient(fail: true))
            .UseFallback(new KeyedFallbackStep("nowhere", TimeSpan.Zero));
        using var provider = services.BuildServiceProvider();

        var ex = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IDecisionClient>());

        Assert.Contains("nowhere", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Configure_sets_the_primary_name_budget_and_predicate()
    {
        Func<DecisionError, bool> predicate = _ => true;
        var services = new ServiceCollection();
        services.AddDecisionClient("backup", _ => new TestClient(fail: false));
        services.AddDecisionClient(_ => new TestClient(fail: true))
            .UseFallback(
                o =>
                {
                    o.PrimaryName = "local";
                    o.Budget = TimeSpan.FromSeconds(3);
                    o.ShouldFallBack = predicate;
                },
                new KeyedFallbackStep("backup", TimeSpan.Zero));
        using var provider = services.BuildServiceProvider();

        var options = provider.GetRequiredService<IDecisionClient>().GetService<FallbackOptions>()!;

        Assert.Equal("local", options.PrimaryName);
        Assert.Equal(TimeSpan.FromSeconds(3), options.Budget);
        Assert.Same(predicate, options.ShouldFallBack);
        Assert.Equal("backup", Assert.Single(options.Steps).Name);
    }

    [Fact]
    public void A_cycle_between_keyed_clients_throws_naming_a_key()
    {
        var services = new ServiceCollection();
        services.AddDecisionClient("a", _ => new TestClient(fail: true)).UseFallback(new KeyedFallbackStep("b", TimeSpan.Zero));
        services.AddDecisionClient("b", _ => new TestClient(fail: true)).UseFallback(new KeyedFallbackStep("a", TimeSpan.Zero));
        using var provider = services.BuildServiceProvider();

        var ex = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredKeyedService<IDecisionClient>("a"));

        Assert.Equal(
            "UseFallback found a cycle: the decision client 'a' leads back to itself through the clients it escalates or falls back to.",
            ex.Message);
    }

    [Fact]
    public void A_builder_outside_the_container_resolves_its_keyed_steps_from_the_services_passed_to_Build()
    {
        var backup = new TestClient(fail: false);
        var services = new ServiceCollection();
        services.AddDecisionClient("backup", _ => backup);
        using var provider = services.BuildServiceProvider();
        var builder = new DecisionClientBuilder(new TestClient(fail: true)).UseFallback(new KeyedFallbackStep("backup", TimeSpan.Zero));

        using var client = builder.Build(provider);

        var step = Assert.Single(client.GetService<FallbackOptions>()!.Steps);
        Assert.Equal("backup", step.Name);
        Assert.Same(provider.GetRequiredKeyedService<IDecisionClient>("backup"), step.Client);
    }

    [Fact]
    public void The_same_key_in_another_container_is_not_a_cycle()
    {
        // P's client 'b' builds by resolving Q's client 'c', which falls back to Q's own 'b': the chain is acyclic, though
        // both containers use the key 'b' and the resolution runs on one thread.
        var other = new ServiceCollection();
        other.AddDecisionClient("b", _ => new TestClient(fail: true));
        other.AddDecisionClient("c", _ => new TestClient(fail: true)).UseFallback(new KeyedFallbackStep("b", TimeSpan.Zero));
        using var q = other.BuildServiceProvider();
        var services = new ServiceCollection();
        services.AddDecisionClient("a", _ => new TestClient(fail: true)).UseEscalation("b");
        services.AddDecisionClient("b", _ => q.GetRequiredKeyedService<IDecisionClient>("c"));
        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredKeyedService<IDecisionClient>("a");

        Assert.NotNull(client);
    }

    [Fact]
    public void Value_equal_providers_are_still_told_apart()
    {
        // P's 'b' builds a fallback pipeline against Q, whose own 'b' is a leaf. P and Q compare equal by value, so only
        // reference identity keeps this acyclic chain from looking like a cycle.
        var leaf = new ServiceCollection();
        leaf.AddDecisionClient("b", _ => new TestClient(fail: false));
        using var qInner = leaf.BuildServiceProvider();
        var q = new ValueEqualProvider(qInner);
        var outer = new ServiceCollection();
        outer.AddDecisionClient("b", _ => new DecisionClientBuilder(new TestClient(fail: true))
            .UseFallback(new KeyedFallbackStep("b", TimeSpan.Zero))
            .Build(q));
        using var pInner = outer.BuildServiceProvider();
        var p = new ValueEqualProvider(pInner);

        using var client = new DecisionClientBuilder(new TestClient(fail: true)).UseEscalation("b").Build(p);

        Assert.NotNull(client);
    }

    [Fact]
    public void A_cycle_through_escalation_and_fallback_throws_naming_the_key()
    {
        var services = new ServiceCollection();
        services.AddDecisionClient("a", _ => new TestClient(fail: true)).UseEscalation("b");
        services.AddDecisionClient("b", _ => new TestClient(fail: true)).UseFallback(new KeyedFallbackStep("a", TimeSpan.Zero));
        using var provider = services.BuildServiceProvider();

        var ex = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredKeyedService<IDecisionClient>("a"));

        Assert.Equal(
            "UseFallback found a cycle: the decision client 'a' leads back to itself through the clients it escalates or falls back to.",
            ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void An_empty_or_null_key_throws_naming_its_index(string? key)
    {
        var builder = new ServiceCollection().AddDecisionClient(_ => new TestClient(fail: true));

        var ex = Assert.ThrowsAny<ArgumentException>(
            () => builder.UseFallback(new KeyedFallbackStep("ok", TimeSpan.Zero), new KeyedFallbackStep(key!, TimeSpan.Zero)));

        Assert.Contains("index 1", ex.Message, StringComparison.Ordinal);
    }

    // Wraps a container and claims equality with every other wrapper, as a provider that overrides Equals could.
    private sealed class ValueEqualProvider(ServiceProvider inner) : IKeyedServiceProvider
    {
        public object? GetService(Type serviceType) => inner.GetService(serviceType);

        public object? GetKeyedService(Type serviceType, object? serviceKey) => inner.GetKeyedService(serviceType, serviceKey);

        public object GetRequiredKeyedService(Type serviceType, object? serviceKey) => inner.GetRequiredKeyedService(serviceType, serviceKey);

        public override bool Equals(object? obj) => obj is ValueEqualProvider;

        public override int GetHashCode() => 0;
    }

    private sealed class TestClient(bool fail) : IDecisionClient
    {
        private int _calls;

        public int Calls => _calls;

        public ValueTask<Result<DecisionResponse, DecisionError>> EvaluateAsync(DecisionRequest request, CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref _calls);
            if (fail)
            {
                return new(new DecisionError(DecisionErrorKind.Server, "down"));
            }

            var answers = request.Definition.Questions.Select(_ => QuestionAnswer.Noul(0.9)).ToArray();
            return new(new DecisionResponse(request.Definition, answers));
        }

        public object? GetService(Type serviceType, object? serviceKey = null)
            => serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

        public void Dispose()
        {
        }
    }
}
