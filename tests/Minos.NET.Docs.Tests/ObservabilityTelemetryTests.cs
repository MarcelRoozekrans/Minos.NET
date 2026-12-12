using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Minos.SystemOne;

namespace Minos.Docs.Tests;

/// <summary>Listeners are process-wide, so every test that attaches one runs alone, after the parallel ones.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class DocsTelemetryListeners
{
    public const string Name = "Docs telemetry listeners";
}

[Collection(DocsTelemetryListeners.Name)]
public sealed class ObservabilityTelemetryTests
{
    private const string Page = "observability.md";
    private const string Model = "docs-observed-model";

    private const string TicketResponse = """
        {
          "model": "jev-1.13.0",
          "answers": {
            "is_urgent": { "type": "noul", "noul": 0.92 },
            "department": { "type": "choice", "choice": "billing", "probabilities": { "billing": 0.7, "technical": 0.2, "sales": 0.1 }, "confidence": 0.64 },
            "mood": { "type": "score", "score": 0.5, "legend": { "0": "Annoyed or angry", "1": "Neutral", "2": "Pleased or grateful" }, "probabilities": { "0": 0.6, "1": 0.3, "2": 0.1 }, "confidence": 0.7 }
          },
          "usage": { "input_tokens": 150, "output_tokens": 20 }
        }
        """;

    private const string OpenRouterResponse = """
        {
          "id": "gen-1727400000-abc123",
          "provider": "TypeSafe",
          "model": "~typesafe/jev-latest",
          "answers": { "is_urgent": { "type": "noul", "noul": 0.95 } },
          "usage": { "input_tokens": 296, "output_tokens": 20, "cost": 0.000296 }
        }
        """;

    private const string UrgentResponse = """
        { "model": "jev-1.13.0", "answers": { "is_urgent": { "type": "noul", "noul": 0.93 } }, "usage": { "input_tokens": 41, "output_tokens": 3 } }
        """;

    private const string ModelsResponse = """
        { "models": [ { "name": "jev-latest", "description": "The most recent stable release.", "release_date": "2026-09-15" } ] }
        """;

    private static SystemOneDecisionClientOptions Options(int maxRetries = 0)
    {
        var options = ScriptedDecision.Quick(maxRetries);
        options.Model = Model;
        return options;
    }

    private static async Task RunAsync(Func<SystemOneDecisionClient, Task> call, SystemOneDecisionClientOptions options, params Reply[] script)
    {
        var (http, client, _) = ScriptedDecision.Client(options, script);
        using (http)
        using (client)
        {
            await call(client);
        }
    }

    // Two identical calls through a cache stage: the second is the one call whose span and metrics carry minos.cache.hit.
    private static async Task CachedAsync(SystemOneDecisionClientOptions options, params Reply[] script)
    {
        options.UseStandardPipeline = false;
        var services = new ServiceCollection();
        services.AddMemoryCache();
        await using var provider = services.BuildServiceProvider();
        var (http, transport, _) = ScriptedDecision.Client(options, script);
        using (http)
        using (transport)
        using (var cached = transport.AsBuilder().UseOpenTelemetry().UseCaching().Build(provider))
        {
            await cached.EvaluateAsync<TicketAnalysis>("Help! SECRET-STATE", CancellationToken.None);
            await cached.EvaluateAsync<TicketAnalysis>("Help! SECRET-STATE", CancellationToken.None);
        }
    }

    // Two calls through an escalation stage whose first answer is unsure of the department: the target answers the first,
    // and fails the second, so the span and the counter carry both the escalated and the skipped values.
    private static async Task EscalatedAsync(SystemOneDecisionClientOptions options)
    {
        options.UseStandardPipeline = false;
        const string Department = """
            { "model": "jev-1.13.0", "answers": { "department": { "type": "choice", "choice": "technical", "probabilities": { "billing": 0.05, "technical": 0.9, "sales": 0.05 }, "confidence": 0.9 } }, "usage": { "input_tokens": 20, "output_tokens": 3 } }
            """;
        foreach (var targetReply in new[] { Reply.Ok(Department), Reply.Error(422) })
        {
            var (primaryHttp, primary, _) = ScriptedDecision.Client(options, Reply.Ok(TicketResponse));
            var (targetHttp, target, _) = ScriptedDecision.Client(options, targetReply);
            using (primaryHttp)
            using (primary)
            using (targetHttp)
            using (target)
            using (var escalating = primary.AsBuilder()
                .UseOpenTelemetry()
                .UseEscalation(target, escalation =>
                {
                    escalation.TargetName = "hosted";
                    escalation.DefaultThreshold = 0.65;
                })
                .Build())
            {
                await escalating.EvaluateAsync<TicketAnalysis>("Help! SECRET-STATE", CancellationToken.None);
            }
        }
    }

    // Two calls through a fallback stage whose first step fails: a later step answers the first, and fails the second, so
    // the span carries the fallback tags and the counter both outcomes.
    private static async Task FellBackAsync(SystemOneDecisionClientOptions options)
    {
        options.UseStandardPipeline = false;
        foreach (var stepReply in new[] { Reply.Ok(TicketResponse), Reply.Error(503) })
        {
            var (primaryHttp, primary, _) = ScriptedDecision.Client(options, Reply.Error(503));
            var (stepHttp, step, _) = ScriptedDecision.Client(options, stepReply);
            using (primaryHttp)
            using (primary)
            using (stepHttp)
            using (step)
            using (var fallback = primary.AsBuilder()
                .UseOpenTelemetry()
                .UseFallback(fallback => fallback.Steps.Add(new FallbackStep("clef", step)))
                .Build())
            {
                await fallback.EvaluateAsync<TicketAnalysis>("Help! SECRET-STATE", CancellationToken.None);
            }
        }
    }

    private static Task Typed(SystemOneDecisionClient client) => client.EvaluateAsync<TicketAnalysis>("Help! SECRET-STATE", CancellationToken.None).AsTask();

    private static Task Raw(SystemOneDecisionClient client) => RawRequests.UrgencyAsync(client, "Help! SECRET-STATE", CancellationToken.None);

    private static Task Listing(SystemOneDecisionClient client) => client.ListModelsAsync(CancellationToken.None).AsTask();

    private static string[] Keys(IEnumerable<KeyValuePair<string, object?>> tags) => [.. tags.Select(tag => tag.Key)];

    private static string Value(KeyValuePair<string, object?>[] tags, string key)
        => Convert.ToString(tags.First(tag => string.Equals(tag.Key, key, StringComparison.Ordinal)).Value, CultureInfo.InvariantCulture)!;

    private static DecisionMeasurement[] Points(DecisionTelemetryListener listener, string metric)
        => [.. listener.Measurements.Where(point => string.Equals(point.Name, metric, StringComparison.Ordinal))];

    private static SortedSet<string> Attributes(DecisionTelemetryListener listener, string metric)
        => new(Points(listener, metric).SelectMany(point => Keys(point.Tags)), StringComparer.Ordinal);

    private static double[] Buckets(DecisionTelemetryListener listener, string metric)
        => [.. ((Histogram<double>)listener.Instruments[metric]).Advice!.HistogramBucketBoundaries!];

    private static string Describe(IEnumerable<KeyValuePair<string, object?>> tags)
        => string.Join(' ', tags.Select(tag => tag.Key + "=" + Convert.ToString(tag.Value, CultureInfo.InvariantCulture)));

    private static string Show(double value) => value.ToString("R", CultureInfo.InvariantCulture);

    private static bool EveryStepIs(double[] boundaries, double factor)
        => boundaries.Zip(boundaries.Skip(1), (a, b) => Math.Abs((b / a) - factor) < 1e-9).All(step => step);

    [Fact]
    public async Task ATypedEvaluation_IsOneClientSpan_NamedAfterTheModel_WithTheTagsOnThePage()
    {
        using var listener = new DecisionTelemetryListener();

        await RunAsync(Typed, Options(), Reply.Ok(TicketResponse));

        var span = Assert.Single(listener.Spans);
        Assert.Equal($"evaluate {Model}", span.DisplayName);
        Assert.Equal(ActivityKind.Client, span.Kind);
        Assert.Equal(ActivityStatusCode.Unset, span.Status);
        Assert.Equal("evaluate", span.GetTagItem("gen_ai.operation.name"));
        Assert.Equal("typesafe", span.GetTagItem("gen_ai.provider.name"));
        Assert.Equal(Model, span.GetTagItem("gen_ai.request.model"));
        Assert.Equal("docs.example", span.GetTagItem("server.address"));
        Assert.Equal(443, span.GetTagItem("server.port"));
        Assert.Equal("evaluate-set", span.GetTagItem("minos.operation"));
        Assert.Equal(3, span.GetTagItem("minos.request.question_count"));
        Assert.Equal("jev-1.13.0", span.GetTagItem("gen_ai.response.model"));
        Assert.Equal(150, span.GetTagItem("gen_ai.usage.input_tokens"));
        Assert.Equal(20, span.GetTagItem("gen_ai.usage.output_tokens"));
        Assert.Null(span.GetTagItem("gen_ai.response.id"));
    }

    [Fact]
    public async Task AModelListing_IsAListModelsSpan_ThatNamesNoModel()
    {
        using var listener = new DecisionTelemetryListener();

        await RunAsync(Listing, Options(), Reply.Ok(ModelsResponse));

        var span = Assert.Single(listener.Spans);
        Assert.Equal("list_models", span.DisplayName);
        Assert.Equal("list_models", span.GetTagItem("gen_ai.operation.name"));
        Assert.Equal("list-models", span.GetTagItem("minos.operation"));
        Assert.Null(span.GetTagItem("gen_ai.request.model"));
        Assert.Null(span.GetTagItem("minos.request.question_count"));
    }

    [Fact]
    public async Task OpenRouterNeverGetsAModelListingSpan_BecauseNoRequestIsMade()
    {
        using var listener = new DecisionTelemetryListener();
        var options = Options();
        options.Provider = SystemOneProvider.OpenRouter;

        await RunAsync(Listing, options, Reply.Ok(ModelsResponse));

        Assert.Empty(listener.Spans);
    }

    [Fact]
    public async Task AFailedResult_MarksTheSpanError_WithItsKind_AndNoDescription()
    {
        using var listener = new DecisionTelemetryListener();

        await RunAsync(Typed, Options(), Reply.Error(422, "{\"detail\":\"SECRET-ERROR-BODY\"}"));

        var span = Assert.Single(listener.Spans);
        Assert.Equal(ActivityStatusCode.Error, span.Status);
        Assert.Null(span.StatusDescription);
        Assert.Equal("Validation", span.GetTagItem("error.type"));
        Assert.Null(span.GetTagItem("gen_ai.response.model"));
    }

    [Fact]
    public async Task ARetriedCall_IsOneMinosSpan_OverTheRestSpansOfItsAttempts()
    {
        var spans = new List<Activity>();
        using var activities = new ActivityListener
        {
            ShouldListenTo = source => source.Name is "Minos" or "ZeroAlloc.Rest",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = span =>
            {
                lock (spans)
                {
                    spans.Add(span);
                }
            },
        };
        ActivitySource.AddActivityListener(activities);

        await RunAsync(Typed, Options(2), Reply.Error(503), Reply.Ok(TicketResponse));

        var clientSpan = Assert.Single([.. spans.Where(span => span.Source.Name is "Minos")]);
        var rest = spans.Where(span => span.Source.Name is "ZeroAlloc.Rest").ToArray();
        Assert.Equal(2, rest.Length);
        Assert.All(rest, attempt => Assert.Equal(clientSpan.SpanId, attempt.ParentSpanId));
    }

    // The exceptions section of the page describes ZeroAlloc.Telemetry 2.0.1: a caller's cancellation leaves the span Unset,
    // and any other exception sets error.type and leaves the message out.
    [Fact]
    public void TheTelemetryVersion_IsStillTheOneThePageDescribes()
    {
        var props = File.ReadAllText(Path.Combine(PublishedPages.Root, "Directory.Packages.props"));

        Assert.True(
            props.Contains("<PackageVersion Include=\"ZeroAlloc.Telemetry\" Version=\"2.0.1\" />", StringComparison.Ordinal),
            "ZeroAlloc.Telemetry is no longer at 2.0.1. Check what its exception and cancellation paths record, "
            + "then update the 'When an exception is thrown' note in docs/observability.md and this test.");
    }

    [Fact]
    public async Task ACallTheCallerCancels_LeavesTheSpanUnset_AndRecordsNoErrorType()
    {
        using var listener = new DecisionTelemetryListener();
        var (http, client, _) = ScriptedDecision.Client(Options(), new Reply(HttpStatusCode.OK, TicketResponse, Delay: TimeSpan.FromSeconds(30)));
        using (http)
        using (client)
        using (var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(100)))
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                async () => await client.EvaluateAsync<TicketAnalysis>("Help!", cancel.Token));
        }

        var span = Assert.Single(listener.Spans);
        Assert.Equal(ActivityStatusCode.Unset, span.Status);
        Assert.Equal(true, span.GetTagItem("cancelled"));
        Assert.Null(span.GetTagItem("error.type"));
        var duration = Assert.Single(Points(listener, "gen_ai.client.operation.duration"));
        Assert.DoesNotContain("error.type", Keys(duration.Tags));
    }

    [Fact]
    public async Task ACallThatTimesOut_IsAFailedResult_NotAThrownException()
    {
        using var listener = new DecisionTelemetryListener();
        var options = Options();
        options.Timeout = TimeSpan.FromMilliseconds(100);
        var (http, client, _) = ScriptedDecision.Client(options, new Reply(HttpStatusCode.OK, TicketResponse, Delay: TimeSpan.FromSeconds(30)));
        using (http)
        using (client)
        {
            var result = await client.EvaluateAsync<TicketAnalysis>("Help!", CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal(DecisionErrorKind.Timeout, result.Error.Kind);
        }

        var span = Assert.Single(listener.Spans);
        Assert.Equal(ActivityStatusCode.Error, span.Status);
        Assert.Null(span.GetTagItem("cancelled"));
    }

    [Fact]
    public void TheExceptionsSection_SaysWhatTheClientDoes()
    {
        var page = PageTables.Text(Page);
        var section = page[page.IndexOf("### When an exception is thrown", StringComparison.Ordinal)..];
        var end = section.IndexOf("\n## ", StringComparison.Ordinal);
        section = section[..end].ReplaceLineEndings(" ");

        Assert.Contains("`error.type`", section, StringComparison.Ordinal);
        Assert.Contains("full name", section, StringComparison.Ordinal);
        Assert.Contains("no description", section, StringComparison.Ordinal);
        Assert.Contains("`Unset`", section, StringComparison.Ordinal);
        Assert.Contains("`cancelled`", section, StringComparison.Ordinal);
        Assert.Contains("2.0.1", section, StringComparison.Ordinal);
        Assert.DoesNotContain("1.11.0", section, StringComparison.Ordinal);
    }

    // The span table: every attribute on the page is one a span carries, and the start ones are the ones the sampler sees.
    [Fact]
    public async Task TheSpanTableOnThePage_IsTheAttributesTheClientSets()
    {
        using var listener = new DecisionTelemetryListener();
        await RunAsync(Typed, Options(), Reply.Ok(TicketResponse));
        await RunAsync(Raw, Options(), Reply.Ok(OpenRouterResponse));
        await RunAsync(Typed, Options(), Reply.Error(422, string.Empty, ("x-typesafe-request-id", "req_docs")));
        await RunAsync(Listing, Options(), Reply.Ok(ModelsResponse));
        await CachedAsync(Options(), Reply.Ok(TicketResponse));
        await EscalatedAsync(Options());
        await FellBackAsync(Options());

        var onSpans = new SortedSet<string>(listener.Spans.SelectMany(span => Keys(span.TagObjects)), StringComparer.Ordinal);
        var atStart = new SortedSet<string>(listener.StartTags.SelectMany(Keys), StringComparer.Ordinal);
        var rows = PageTables.Rows(Page, "The span's attributes");
        var all = new SortedSet<string>(rows.Select(row => PageTables.Code(row[0])), StringComparer.Ordinal);
        var start = new SortedSet<string>(
            rows.Where(row => row[1].StartsWith("start", StringComparison.Ordinal)).Select(row => PageTables.Code(row[0])),
            StringComparer.Ordinal);

        Assert.Equal(onSpans, all);
        Assert.Equal(atStart, start);
        Assert.Equal(
            ["evaluate", "evaluate-set", "list-models"],
            listener.Spans.Select(span => (string)span.GetTagItem("minos.operation")!).Distinct().Order(StringComparer.Ordinal));
        Assert.Equal("gen-1727400000-abc123", listener.Spans[1].GetTagItem("gen_ai.response.id"));
        Assert.Equal(0.000296, listener.Spans[1].GetTagItem("minos.usage.cost"));
        Assert.Equal("req_docs", listener.Spans[2].GetTagItem("minos.request_id"));
    }

    // The metric table: the meter has exactly these instruments, with these kinds and units, and each records these attributes.
    [Fact]
    public async Task TheMetricTableOnThePage_IsTheInstrumentsTheMeterPublishes()
    {
        using var listener = new DecisionTelemetryListener();
        await RunAsync(Typed, Options(), Reply.Ok(TicketResponse));
        await RunAsync(Typed, Options(), Reply.Error(422));
        await RunAsync(Listing, Options(), Reply.Ok(ModelsResponse));
        await CachedAsync(Options(), Reply.Ok(TicketResponse));
        await EscalatedAsync(Options());
        await FellBackAsync(Options());

        var rows = PageTables.Rows(Page, "Metrics");

        // The recorder's instruments share the meter once its package is loaded; the next test checks their table.
        var client = listener.Instruments.Keys.Where(name => !IsRecorders(name)).ToList();
        Assert.Equal(8, client.Count);
        Assert.Equal(client.Order(StringComparer.Ordinal), rows.Select(row => PageTables.Code(row[0])).Order(StringComparer.Ordinal));
        Assert.Equal(
            rows.Select(row => $"{row[1]} {PageTables.Code(row[2])}"),
            rows.Select(row => $"{KindOf(listener.Instruments[PageTables.Code(row[0])])} {listener.Instruments[PageTables.Code(row[0])].Unit}"));
        Assert.Equal(
            rows.Select(row => string.Join(',', Attributes(listener, PageTables.Code(row[0])))),
            rows.Select(row => string.Join(',', new SortedSet<string>(PageTables.AllCode(row[3]), StringComparer.Ordinal))));
    }

    // The recorder's metric table: the meter has exactly these minos.recording instruments, with these kinds and units.
    [Fact]
    public async Task TheRecordersMetricTableOnThePage_IsTheInstrumentsTheRecorderPublishes()
    {
        using var listener = new DecisionTelemetryListener();
        _ = await RecordingInTests.RecordOneAsync(new RecordedClient(), CancellationToken.None);

        var rows = PageTables.Rows(Page, "The recorder's metrics");
        var recorders = listener.Instruments.Keys.Where(IsRecorders).ToList();

        Assert.Equal(5, recorders.Count);
        Assert.Equal(recorders.Order(StringComparer.Ordinal), rows.Select(row => PageTables.Code(row[0])).Order(StringComparer.Ordinal));
        Assert.Equal(
            rows.Select(row => $"{row[1]} {PageTables.Code(row[2])}"),
            rows.Select(row => $"{KindOf(listener.Instruments[PageTables.Code(row[0])])} {listener.Instruments[PageTables.Code(row[0])].Unit}"));
    }

    private static bool IsRecorders(string instrument) => instrument.StartsWith("minos.recording.", StringComparison.Ordinal);

    private static string KindOf(Instrument instrument)
        => instrument switch
        {
            Histogram<double> or Histogram<long> => "Histogram",
            Counter<long> or Counter<double> => "Counter",
            ObservableCounter<long> => "Observable counter",
            ObservableGauge<long> => "Observable gauge",
            _ => instrument.GetType().Name,
        };

    // Answers every SupportTriage request, for the recorder's table.
    private sealed class RecordedClient : IDecisionClient
    {
        public ValueTask<ZeroAlloc.Results.Result<DecisionResponse, DecisionError>> EvaluateAsync(DecisionRequest request, CancellationToken cancellationToken = default)
            => new(ZeroAlloc.Results.Result<DecisionResponse, DecisionError>.Success(new DecisionResponse(
                request.Definition, [QuestionAnswer.Noul(0.9), QuestionAnswer.Choice(1, 0.8, [0.2, 0.8])])));

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose()
        {
        }
    }

    [Fact]
    public async Task TheBucketAdviceOnThePage_IsTheInstrumentsAdvice()
    {
        using var listener = new DecisionTelemetryListener();
        await RunAsync(Typed, Options(), Reply.Ok(TicketResponse));
        var page = PageTables.Text(Page);

        var duration = Buckets(listener, "gen_ai.client.operation.duration");
        var input = Buckets(listener, "gen_ai.client.inference.operation.input_tokens");
        var output = Buckets(listener, "gen_ai.client.inference.operation.output_tokens");
        var confidence = Buckets(listener, "minos.answer.confidence");

        Assert.Equal(14, duration.Length);
        Assert.True(EveryStepIs(duration, 2));
        Assert.Contains($"from `{Show(duration[0])}` to `{Show(duration[^1])}` seconds, doubling", page, StringComparison.Ordinal);
        Assert.Equal(input, output);
        Assert.Equal(14, input.Length);
        Assert.True(EveryStepIs(input, 4));
        Assert.Contains($"from `{Show(input[0])}` to `{Show(input[^1])}`, four times", page, StringComparison.Ordinal);
        Assert.Equal([0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 0.95, 0.99], confidence);
        Assert.Contains("`0.1` to `0.9` in steps of `0.1`, then `0.95` and `0.99`", page, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Confidence_IsOnePointForEachChoiceAndScoreAnswer_AndNoneForNoul()
    {
        using var listener = new DecisionTelemetryListener();

        await RunAsync(Typed, Options(), Reply.Ok(TicketResponse));
        Assert.Equal([0.64, 0.7], Points(listener, "minos.answer.confidence").Select(point => point.Value).Order());

        listener.Measurements.Clear();
        await RunAsync(
            client => client.EvaluateAsync<ObservedUrgency>("Help!", CancellationToken.None).AsTask(),
            Options(),
            Reply.Ok(UrgentResponse));
        Assert.Empty(Points(listener, "minos.answer.confidence"));
    }

    [Fact]
    public async Task TheDuration_CarriesTheResponseModelOnSuccess_AndTheErrorTypeOnFailure_NeverBoth()
    {
        using var listener = new DecisionTelemetryListener();
        await RunAsync(Typed, Options(), Reply.Ok(TicketResponse));
        await RunAsync(Typed, Options(), Reply.Error(422));
        await RunAsync(Listing, Options(), Reply.Ok(ModelsResponse));
        await RunAsync(Listing, Options(), Reply.Error(500));

        var durations = Points(listener, "gen_ai.client.operation.duration");

        Assert.Equal(4, durations.Length);
        Assert.Equal(
            ["gen_ai.operation.name,gen_ai.provider.name,gen_ai.request.model,gen_ai.response.model,server.address,server.port",
             "error.type,gen_ai.operation.name,gen_ai.provider.name,gen_ai.request.model,server.address,server.port",
             "gen_ai.operation.name,gen_ai.provider.name,server.address,server.port",
             "error.type,gen_ai.operation.name,gen_ai.provider.name,server.address,server.port"],
            durations.Select(point => string.Join(',', Keys(point.Tags).Order(StringComparer.Ordinal))));
        Assert.Equal("Validation", Value(durations[1].Tags, "error.type"));
        Assert.Equal("Server", Value(durations[3].Tags, "error.type"));
    }

    [Fact]
    public async Task Counters_AddTheTokens_WithATextModality()
    {
        using var listener = new DecisionTelemetryListener();

        await RunAsync(Typed, Options(), Reply.Ok(TicketResponse));

        var input = Assert.Single(Points(listener, "gen_ai.client.inference.usage.input_tokens"));
        var output = Assert.Single(Points(listener, "gen_ai.client.inference.usage.output_tokens"));
        Assert.Equal(150, input.Value);
        Assert.Equal(20, output.Value);
        Assert.Equal("text", Value(input.Tags, "gen_ai.token.modality"));
    }

    [Fact]
    public async Task NoSpanAndNoMetric_CarriesTheState_TheKey_OrTheServersErrorBody()
    {
        using var listener = new DecisionTelemetryListener();
        var options = Options();
        options.ApiKey = "SECRET-KEY-VALUE";
        await RunAsync(Typed, options, Reply.Ok(TicketResponse));
        await RunAsync(Typed, options, Reply.Error(422, "{\"detail\":\"SECRET-ERROR-BODY\"}"));
        await RunAsync(Raw, options, Reply.Ok("SECRET-ERROR-BODY not json"));
        await RunAsync(Typed, options, Reply.Refused);

        var seen = new StringBuilder();
        foreach (var span in listener.Spans)
        {
            seen.Append(span.DisplayName).Append(span.OperationName).Append(span.StatusDescription);
            seen.Append(Describe(span.TagObjects));
        }

        foreach (var point in listener.Measurements)
        {
            seen.Append(Describe(point.Tags));
        }

        Assert.Equal(4, listener.Spans.Count);
        Assert.DoesNotContain("SECRET-STATE", seen.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("SECRET-KEY-VALUE", seen.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("SECRET-ERROR-BODY", seen.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("refused", seen.ToString(), StringComparison.Ordinal);
    }
}
