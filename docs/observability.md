---
id: observability
title: Logging, traces and metrics
sidebar_position: 12
description: What the Minos client logs, which spans and metrics it emits, what it never records, and what listening costs.
---

# Logging, traces and metrics

A client that calls a remote model needs to be observable: you want to know how long each call took, which ones failed
and why, how many tokens you used, and how sure Jev was. `SystemOneDecisionClient` reports all of this through the three
signals that .NET has built in:

- **Logs**, through `Microsoft.Extensions.Logging`, when you give the client an `ILoggerFactory`.
- **Traces**, as `System.Diagnostics` spans, from an `ActivitySource` named `Minos`.
- **Metrics**, as `System.Diagnostics.Metrics` instruments, from a `Meter` named `Minos`.

Each signal comes from a stage of the [client pipeline](pipeline.md), which every `SystemOneDecisionClient` builds for
you. [Which stage emits what](#which-stage-emits-what) has the details.

All three describe the call and never its content. Your state, your questions, the answers, your API key and the
server's error text stay out of every one of them, and the sections below say exactly where the line is drawn. All
three are also cheap: with nothing listening they add nothing, and only an enabled logger adds a state machine to a
call that completes asynchronously. [The cost of listening](#the-cost-of-listening) and
[the cost of logging](#the-cost-of-logging) give the figures.

## Which stage emits what

A call through `EvaluateAsync(DecisionRequest)`, which every typed and built-set call makes, is observed by the stages
of the [pipeline](pipeline.md#what-every-call-goes-through). The raw System One calls do not run through the stages,
so `SystemOneDecisionClient` instruments them itself.

| Signal | Emitted by | When |
| --- | --- | --- |
| The span `evaluate {model}` and the seven metrics | `OpenTelemetryDecisionClient` | Once per call, over every attempt. |
| Events 1001, 1002 and 1006 | `LoggingDecisionClient` | Once per call, when the client has a logger factory. |
| Event 1003 | `RetryingDecisionClient` | For each attempt it retries, when it has a logger. |
| Events 1007 and 1008 | `CachingDecisionClient` | When its distributed cache throws, and it has a logger. |
| Events 1009 to 1013 | `DecisionRecorder` and `RecordingDecisionClient`, in `Minos.NET.Recording` | When the queue drops records, the sink throws, a redactor throws, a record cannot be made, or the dispose times out, and the recorder has a logger factory. |
| Events 1014 to 1016 | `EscalatingDecisionClient` | When it re-asks the unsure questions on its target, skips the target for lack of time, or the target fails, and it has a logger. |
| Events 1017 to 1020, and the metric `minos.fallbacks` | `FallbackDecisionClient` | When a step fails, is skipped for lack of time, or answers after the first step failed, or the chain finds no answer. The events need a logger; the metric is counted once per call that went past the first step. |
| The spans `evaluate {model}` and `list_models`, their metrics, and events 1001 to 1006 of the raw calls | `SystemOneDecisionClient` | For `EvaluateAsync(SystemOneRequest)` and `ListModelsAsync`. |

With `UseStandardPipeline` set to `false`, a `DecisionRequest` call emits none of these until you add the stages
yourself, as [Building your own pipeline](pipeline.md#building-your-own-pipeline) shows. The raw calls still emit
theirs. A stage reads the provider, the endpoint and the default model from the `DecisionClientMetadata` of the client
inside it. Over a client that offers none, such as a test fake, it reports the provider and the model as `unknown`
and leaves out the `server.*` attributes.

## Logging

Pass an `ILoggerFactory` when you create the client, as [the client page](client-and-errors.md#creating-a-client) shows.
Without one, or with `null`, the client logs nothing. A client that [dependency injection](dependency-injection.md)
registers logs through the container's `ILoggerFactory`, so there is nothing to pass.

The client logs in the category `Minos.DecisionClient`. This example makes one evaluation and returns what was
logged. `FakeLoggerProvider`, from `Microsoft.Extensions.Diagnostics.Testing`, keeps the records in memory. An
application would add a real provider, such as the console, instead.

```shell
dotnet add package Microsoft.Extensions.Diagnostics.Testing
```

<!-- snippet: Observability_Logging -->
```cs
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Minos;
using Minos.SystemOne;

// One question, so that the events are easy to read.
[Questions]
public partial record ObservedUrgency
{
    [Noul("Does this convey urgency?")]
    public partial Noul IsUrgent { get; }
}

public static class ObservedLogging
{
    // A client logs through the ILoggerFactory it is given. FakeLoggerProvider keeps every record in memory, which
    // is what a test wants. An application would add its own provider instead, such as the console or Serilog.
    public static async Task<IReadOnlyList<FakeLogRecord>> EvaluateAndCollectAsync(
        HttpClient http, SystemOneDecisionClientOptions options, CancellationToken cancellationToken)
    {
        using var provider = new FakeLoggerProvider();
        using var loggers = LoggerFactory.Create(builder => builder
            .AddProvider(provider)
            .SetMinimumLevel(LogLevel.Debug));
        using var client = new SystemOneDecisionClient(http, options, loggers);

        // The result is not inspected here: each outcome, a success or a failure, is one log event.
        await client.EvaluateAsync<ObservedUrgency>("Help! The server is down.", cancellationToken);

        return provider.Collector.GetSnapshot();
    }
}
```
<!-- endSnippet -->

Each record has an event id, a level, a message and the structured fields behind it. A provider that keeps structure,
such as a JSON console or Serilog, receives each `{Placeholder}` below as a field of that name.

### The events

| Id | Event | Level | Message template |
| --- | --- | --- | --- |
| 1001 | `EvaluationSucceeded` | Debug | `Minos {Operation} on {Model} via {Provider} succeeded: {QuestionCount} questions in {DurationMs} ms, cached {Cached}.` |
| 1002 | `EvaluationFailed` | Warning | `Minos {Operation} on {Model} failed with {ErrorKind}, status {StatusCode}, request id {RequestId}, in {DurationMs} ms: {ErrorMessage}` |
| 1003 | `AttemptRetrying` | Warning | `Minos attempt {Attempt} failed with {ErrorKind}, status {StatusCode}, retry-after {RetryAfter}; retrying.` |
| 1004 | `ModelsListed` | Debug | `Minos list-models via {Provider} succeeded: {ModelCount} models in {DurationMs} ms.` |
| 1005 | `ModelsListFailed` | Warning | `Minos list-models via {Provider} failed with {ErrorKind}, status {StatusCode}, in {DurationMs} ms: {ErrorMessage}` |
| 1006 | `UnexpectedException` | Error | `Minos {Operation} threw an unexpected exception.` The exception is attached to the record. |
| 1007 | `CacheReadFailed` | Warning | `Minos cache read via {Provider} failed; the call goes to the provider.` The exception is attached to the record. |
| 1008 | `CacheWriteFailed` | Warning | `Minos cache write via {Provider} failed; the answer is returned uncached.` The exception is attached to the record. |
| 1009 | `RecordsDropped` | Warning | `Minos recorder dropped {Count} records: its queue was full.` |
| 1010 | `SinkCallFailed` | Warning | `Minos recorder sink call {Operation} failed with {ExceptionType}; the item was skipped.` |
| 1011 | `RedactionFailed` | Warning | `Minos recording redaction failed with {ExceptionType}; no record was kept.` |
| 1012 | `FlushTimedOut` | Error | `Minos recorder flush timed out after {TimeoutMs} ms; lost {Records} records, {Outcomes} outcomes, {Erasures} erasures and {Flushes} flushes.` |
| 1013 | `RecordingFailed` | Warning | `Minos recording failed with {ExceptionType}; no record was kept, and the decision is unaffected.` |
| 1014 | `Escalated` | Information | `Minos escalated {QuestionCount} questions to {Target}.` |
| 1015 | `EscalationSkippedForTime` | Information | `Minos did not escalate {QuestionCount} questions to {Target}: too little time was left.` |
| 1016 | `EscalationTargetFailed` | Warning | `Minos escalation target {Target} failed with {ErrorKind}; the primary's answers stand.` |
| 1017 | `FallbackStepFailed` | Warning | `Minos fallback step {Step} failed with {ErrorKind}.` |
| 1018 | `FallbackStepSkippedForTime` | Information | `Minos skipped fallback step {Step}: too little time was left.` |
| 1019 | `FallbackExhausted` | Warning | `Minos fallback found no answer after {StepsTried} more steps; the last error was {ErrorKind}.` |
| 1020 | `FellBack` | Information | `Minos fell back to {Step} after {StepsTried} more steps.` |

A call logs once, when it completes, and logs again for each attempt it is about to retry.

- **`Operation`** names the call: `evaluate-set` for every `EvaluateAsync(DecisionRequest)` call, the typed overloads
  and a [built question set](question-sets-at-run-time.md) included, and, for the raw System One calls, `evaluate` for
  `EvaluateAsync(SystemOneRequest)` and `list-models` for model listing.
- **`Provider`**, in events 1001, 1004, 1005, 1007 and 1008, is the provider name of the client's
  `DecisionClientMetadata`, the same value as the span's `gen_ai.provider.name`: `typesafe`, `openrouter`, `vllm-sr` or
  `custom` for a `SystemOneDecisionClient`, and `openai` for an `OpenAIDecisionClient`.
- **Success** is a Debug event, 1001 for an evaluation and 1004 for a model listing. `QuestionCount` is the number of
  questions asked. `Cached` is `True` when a [cache stage](pipeline.md#caching-decisions) answered the call, and `False`
  otherwise. A hit is logged only when the logging stage sits outside the cache stage; with a client's standard
  pipeline on, the logging stage sits inside it, and a hit logs nothing.
- **Failure** is a Warning, 1002 or 1005. It covers every failure the call returns as a
  [`DecisionError`](client-and-errors.md#errors), after the retries are used up, including an `InvalidResponse` from reading
  typed answers. `ErrorKind` is the `DecisionErrorKind`. `StatusCode` is the HTTP status, or null when no response arrived.
  `RequestId`, in 1002 only, is the provider's [request id](client-and-errors.md#request-ids) from the error response, or
  null. A null field is null in the structured state either way; in the message, 1005 writes it as `status (null)`, and
  1002, which has seven fields, leaves it empty, as in `status , request id , in 12 ms`.
- **A retry** is a Warning, 1003, logged for each failed attempt that the client will retry. `Attempt` is 1 for the
  first attempt, and it equals the `X-TypeSafe-Retry-Count` header of the retry that follows. The last attempt is not
  logged here, because the operation's failure event reports it. If your `CancellationToken` is cancelled while the
  client waits to retry, the retry does not happen even though the event was logged. Nor does it when the client is
  disposed before the retry starts, in which case the call returns `Disposed`.
- **A failing distributed cache** is a Warning from the [cache stage](pipeline.md#caching-decisions), and never fails
  the call: 1007 when a read throws, which the stage treats as a miss, and 1008 when a write throws, which leaves the
  answer out of the distributed cache but still returns it.
- **The decision recorder**, in `Minos.NET.Recording`, never fails a decision either, and logs counts and exception type
  names only: never the state, a decision id or an erasure key. 1009 counts the records it dropped because its queue
  was full, 1010 names the sink call that threw and the exception's type, 1011 says that a redactor threw and no record
  was kept, 1012, an Error, counts by kind the items its dispose gave up on when the flush timed out, and 1013 says
  that the recording stage could not make a record after the call; the call's result is still returned. A logger that
  throws loses the event but never stops the recorder. On the `Minos` meter, `minos.recording.records` puts every record
  in exactly one `result`: `written`; `dropped`, when the queue was full, the recorder was disposed, the flush timed out
  or the redactor returned `Drop`; or `failed`, when the sink or the redactor threw or the stage could not make the
  record. A write that finishes after the flush timed out is not counted again. `minos.recording.outcomes` and
  `minos.recording.erasures` count `written` and `failed`, and `minos.recording.log_failures` counts the log events lost
  because the logger threw.
- **An escalation stage** logs once per call that had an unsure question, and never when every question was sure.
  1014, an Information event, says the target answered: `QuestionCount` is the number of questions re-asked and `Target`
  is the target's name from the [path](pipeline.md#escalating-unsure-questions). 1015, also Information, says the target
  was not called because less time was left than its `ExpectedLatency`; the first answers stand. 1016, a Warning, says
  the target failed, ran past the deadline or answered another question set; `ErrorKind` is the name of the
  `DecisionErrorKind`, `DeadlineExceeded` for a deadline that passed, or `DefinitionMismatch`. A target that throws logs
  nothing here: the exception continues up to you. The events carry counts and client names only, never a question, its
  state or a key.
- **A fallback stage** logs only for a call whose first step failed with an error the chain moves on from; a call the
  first step answers logs nothing. 1017, a Warning, says a step failed and the chain moved on to a later step, the first
  step included; the last step's failure logs no 1017, since 1019 says how it failed. `Step` is the step's name and
  `ErrorKind` is the name of the `DecisionErrorKind`, `DeadlineExceeded` for a step the stage cut at its time limit, or
  `DefinitionMismatch`, as for an escalation target. 1018, an Information event, says a step was not called because
  less time was left than its `ExpectedLatency`. 1020, also Information, says which step answered; `StepsTried` counts
  the steps after the first that were tried or skipped, the answering one included. 1019, a Warning, says no step
  answered: every step failed or was skipped, or a step failed with an error the chain does not move on from.
  `StepsTried` counts as for 1020, and `ErrorKind` is that of the error returned. A step that throws logs nothing here,
  and neither does a chain your cancellation stops: the call throws, with no 1019 and no count. The events carry step
  names, counts and error kinds only, never a question, its state or a key.
- **`UnexpectedException`** is an Error, 1006. It means a mistake in the calling code or a bug, because a failure of the
  call itself is a returned `DecisionError`. The exception continues up to you unchanged. A cancellation that you requested
  is not logged, and neither are the argument checks and the disposed-client check that throw before the call starts.

A model listing against OpenRouter fails with `Unsupported` before any request is sent. It logs 1005, like any other
failure.

The logging stage writes 1001, 1002 and 1006 for an `evaluate-set` call, the retry stage writes 1003, and the cache
stage writes 1007 and 1008. The raw calls log through the client itself: 1001, 1002 and 1006 for
`EvaluateAsync(SystemOneRequest)`, 1004 and 1005 for a model listing, and 1003 for each attempt they retry. A
[hand-written `IDecisionClient`](testing-your-code.md#way-one-a-fake-idecisionclient) logs nothing, because it has no
stages. To log a call to one, wrap it: `fake.AsBuilder().UseLogging(loggerFactory).Build()`.

### What is never logged

The library never logs these:

- the state, the instructions and the criteria, which is everything you sent;
- the answers;
- the API key and the value of any header, except the provider's request id in event 1002 and on the span;
- `DecisionError.Detail`, which holds the body of the server's error response.

An exception you can still see is the one in event 1006, which carries the exception as it was thrown. That includes an
exception from a `DelegatingHandler` of your own, whose message the library cannot vouch for. Events 1007 and 1008
carry the distributed cache's own exception in the same way.

`ErrorMessage` in events 1002 and 1005 is `DecisionError.Message`, with two exceptions. The message of an `InvalidResponse`
error can quote what the server answered, and the message of a `Network` error is the transport's exception text, which
can echo the request. So those two kinds log a fixed text instead:

| Kind | `ErrorMessage` in the log |
| --- | --- |
| `InvalidResponse` | `The response could not be read.` |
| `Network` | `The request could not be sent.` |

`DecisionError.Message` itself is unchanged. If you log `result.Error.Message` yourself, remember what those two kinds can
hold.

### The cost of logging

- With no logger, or with every level the call can use disabled, such as through `NullLoggerFactory` or a filter, the
  client takes the unlogged path. It allocates nothing extra and only asks `IsEnabled`. The check is made on each call,
  so a filter that changes while the program runs is followed.
- With a logger enabled, a call that completes synchronously still allocates nothing extra. A call that completes
  asynchronously, as every real network call does, allocates the logging stage's state machine. Phase 3.1 measured the
  logging wrappers of that time at about 480 B; the pipeline's logging stage has not been measured on its own yet.

[Phase 3.1](performance.md#phase-31--logging) in the performance page has the measurements. The AOT gates behind them
are `EvaluateRoundTripWithNullLoggerFactory` and `TypedEvaluateRoundTripWithEveryLevelFiltered`, which keep the budgets
of the calls without a logger, and `EvaluateRoundTripWithDiscardingLogger` and
`TypedEvaluateRoundTripWithDiscardingLogger`, which run every level. [Native AOT](native-aot.md) lists them with their
budgets.

## Traces

The client opens one span for each operation, of kind `Client`. For a `DecisionRequest` call the telemetry stage opens
it, and for a raw call the client does. Its name is `evaluate {gen_ai.request.model}`, for
example `evaluate jev-latest`, for an evaluation and `list_models` for a model listing. The span measures the whole
call, including the retries. A call that fails on every attempt is still one span.

To see the spans in an application, subscribe to the source named `Minos`, and nothing needs configuring on the
client. Add the source `ZeroAlloc.Rest` as well to see each HTTP attempt. The Minos span is the parent of every
attempt's span, so a call that was retried shows as one Minos span over several attempt spans.

### Subscribing with OpenTelemetry

The source and the meter share one name. Both also carry the package's informational version as their version, which
is the version of the `Minos.NET` package you installed.

<!-- snippet: Observability_OpenTelemetryNames -->
```cs
// The two names an OpenTelemetry setup needs. The source carries the spans and the meter carries the metrics.
public static class DecisionTelemetryNames
{
    public const string Source = "Minos";

    public const string Meter = "Minos";
}
```
<!-- endSnippet -->

No Minos package takes an OpenTelemetry dependency: not `Minos.NET`, `Minos.NET.SystemOne`, `Minos.NET.OpenAI` or
`Minos.NET.DependencyInjection`. Your application brings OpenTelemetry itself, usually the
`OpenTelemetry.Extensions.Hosting` package, whose `AddOpenTelemetry()` starts the setup. Pass the source to
`WithTracing` with `AddSource`, and the meter to `WithMetrics` with `AddMeter`:

<!-- snippet: Observability_OpenTelemetryWiring -->
```cs
// Needs the OpenTelemetry.Extensions.Hosting package. Add an exporter to each builder for where the data should go.
public static IServiceCollection AddDecisionTelemetry(this IServiceCollection services)
{
    services.AddOpenTelemetry()
        .WithTracing(tracing => tracing.AddSource(DecisionTelemetryNames.Source))
        .WithMetrics(metrics => metrics.AddMeter(DecisionTelemetryNames.Meter));

    return services;
}
```
<!-- endSnippet -->

Then add an exporter to each builder for where the data should go.

OpenTelemetry is one listener. Anything built on `ActivityListener` and `MeterListener` hears the same signals, and this
one is small enough to read. The tests behind this page use it.

<!-- snippet: Observability_Listening -->
```cs
using System.Diagnostics;
using System.Diagnostics.Metrics;

public sealed record DecisionMeasurement(string Name, string? Unit, double Value, KeyValuePair<string, object?>[] Tags);

// Listens to everything Minos emits. OpenTelemetry does the same once it is told to add the source and the meter
// named Minos, and then exports what it hears.
public sealed class DecisionTelemetryListener : IDisposable
{
    private const string Name = "Minos";

    private readonly Lock _gate = new();
    private readonly ActivityListener _activities;
    private readonly MeterListener _meters = new();

    public DecisionTelemetryListener()
    {
        _activities = new ActivityListener
        {
            ShouldListenTo = source => string.Equals(source.Name, Name, StringComparison.Ordinal),

            // The sampler runs when a span starts, and sees the tags the span was created with.
            Sample = (ref ActivityCreationOptions<ActivityContext> options) =>
            {
                lock (_gate)
                {
                    StartTags.Add(options.Tags is { } tags ? [.. tags] : []);
                }

                return ActivitySamplingResult.AllDataAndRecorded;
            },
            ActivityStopped = span =>
            {
                lock (_gate)
                {
                    Spans.Add(span);
                }
            },
        };
        ActivitySource.AddActivityListener(_activities);

        _meters.InstrumentPublished = (instrument, listener) =>
        {
            if (string.Equals(instrument.Meter.Name, Name, StringComparison.Ordinal))
            {
                lock (_gate)
                {
                    Instruments[instrument.Name] = instrument;
                }

                listener.EnableMeasurementEvents(instrument);
            }
        };
        _meters.SetMeasurementEventCallback<double>((instrument, value, tags, _) => Record(instrument, value, tags));
        _meters.SetMeasurementEventCallback<long>((instrument, value, tags, _) => Record(instrument, value, tags));
        _meters.Start();
    }

    public IList<Activity> Spans { get; } = [];

    public IList<KeyValuePair<string, object?>[]> StartTags { get; } = [];

    public IList<DecisionMeasurement> Measurements { get; } = [];

    public IDictionary<string, Instrument> Instruments { get; } = new Dictionary<string, Instrument>();

    public void Dispose()
    {
        _meters.Dispose();
        _activities.Dispose();
    }

    private void Record(Instrument instrument, double value, ReadOnlySpan<KeyValuePair<string, object?>> tags)
    {
        lock (_gate)
        {
            Measurements.Add(new DecisionMeasurement(instrument.Name, instrument.Unit, value, tags.ToArray()));
        }
    }
}
```
<!-- endSnippet -->

### The span's attributes

The attributes follow OpenTelemetry's semantic conventions for generative AI, where a convention fits. The rest are
named `minos.*`.

| Attribute | Set | Value |
| --- | --- | --- |
| `gen_ai.operation.name` | start | `evaluate` or `list_models` |
| `gen_ai.provider.name` | start | `typesafe`, `openrouter`, `vllm-sr`, `custom` or `openai` |
| `gen_ai.request.model` | start | The requested model. Evaluations only. |
| `server.address` | start | The host of the base address. |
| `server.port` | start | The port of the base address. |
| `minos.operation` | start | `evaluate`, `evaluate-set` or `list-models`, as in the logs. |
| `minos.request.question_count` | start | The number of questions. Evaluations only. |
| `gen_ai.response.model` | success | The model that answered. Evaluations only. |
| `gen_ai.usage.input_tokens` | success | The input tokens, when the provider reports them. Evaluations only. |
| `gen_ai.usage.output_tokens` | success | The output tokens, when the provider reports them. Evaluations only. |
| `gen_ai.response.id` | success | The provider's response id, such as OpenRouter's generation id, when it reports one. Evaluations only. |
| `minos.usage.cost` | success | The cost in US dollars, when the provider reports it, as OpenRouter does. Evaluations only. |
| `minos.escalation.escalated` | success | The number of questions an [escalation stage](pipeline.md#escalating-unsure-questions) re-asked on its target and the target answered. Absent when no question was escalated. Evaluations only. |
| `minos.escalation.skipped` | success | Why an escalation stage kept the first answers for its unsure questions: `no_time_left` or `target_failed`. Absent otherwise. Evaluations only. |
| `minos.fallback.steps` | success | The number of steps after the first that a fallback stage tried or skipped, the answering one included. Absent when the first step answered. Evaluations only. |
| `minos.fallback.answered_by` | success | The name of the fallback step that answered. Absent when the first step answered. Evaluations only. |
| `minos.cache.hit` | success | `true` when a cache stage answered the call; absent otherwise. The duration, token and confidence metrics carry it too, so a dashboard can leave cached calls out of spend. A cached call reports the usage and cost of the call that first produced the answer. Evaluations only. |
| `error.type` | failure | The name of the `DecisionErrorKind`, such as `RateLimited`, or the full type name of a thrown exception. |
| `minos.request_id` | failure | The provider's [request id](client-and-errors.md#request-ids), when the error response named one. Evaluations only. |

The start attributes are set when the span is created, so a sampler sees them and can decide on them. A failed result
marks the span `Error`, with no description. `error.type` says what went wrong, and the description stays empty because
`DecisionError.Message` can quote the request. A typed answer that the question set rejects is an `InvalidResponse` failure,
the same as the caller sees.

The GenAI conventions name no operation for evaluating or for listing models, and no provider called TypeSafe or
OpenRouter, and they ask instrumentations to document their own. Minos uses the values in the table: the operation is
`evaluate` or `list_models`, and the provider is `typesafe`, `openrouter`, `vllm-sr`, `custom` or `openai`.

### When an exception is thrown

A thrown exception is not a `DecisionError`, so it takes a different path, and cancellation is the usual example.

When your own `CancellationToken` cancels the call, the span keeps the `Unset` status and gets the attribute
`cancelled` set to `true`. A cancellation you asked for is not a failure, so neither the span nor the duration metric
carries `error.type`, and the call does not count toward an error rate built on either.

Any other exception marks the span `Error` with no description, the same as a failed result, and sets `error.type` to
the full name of the exception's type, such as `System.InvalidOperationException` from a custom client in the
pipeline. That includes an `OperationCanceledException` that your token did not cause. The message is left out because
it is the runtime's own text, and the library cannot vouch for it. The duration metric carries the same `error.type`,
once. A timeout is not on this path: the client returns it as a failed result with the error kind `Timeout`.

This is ZeroAlloc.Telemetry 2.0.1, the library that generates the instrumentation, with
`ExceptionDescription = false` on each Minos operation.

## Metrics

The meter named `Minos` has eight instruments from the client, and five more when you use the
[decision recorder](#the-recorders-metrics). To collect them with OpenTelemetry, pass the name to `AddMeter`, as
[the traces section](#subscribing-with-opentelemetry) shows. Every evaluation records its duration, and a successful
evaluation also records its tokens and one confidence point for each Choice or Score answer.

| Metric | Kind | Unit | Attributes | Recorded |
| --- | --- | --- | --- | --- |
| `gen_ai.client.operation.duration` | Histogram | `s` | `gen_ai.operation.name`, `gen_ai.provider.name`, `gen_ai.request.model`, `server.address`, `server.port`, `gen_ai.response.model`, `error.type`, `minos.cache.hit` | every call |
| `gen_ai.client.inference.operation.input_tokens` | Histogram | `{token}` | `gen_ai.operation.name`, `gen_ai.provider.name`, `gen_ai.request.model`, `gen_ai.response.model`, `minos.cache.hit` | evaluation success, when the provider reports the count |
| `gen_ai.client.inference.operation.output_tokens` | Histogram | `{token}` | `gen_ai.operation.name`, `gen_ai.provider.name`, `gen_ai.request.model`, `gen_ai.response.model`, `minos.cache.hit` | evaluation success, when the provider reports the count |
| `gen_ai.client.inference.usage.input_tokens` | Counter | `{token}` | `gen_ai.operation.name`, `gen_ai.provider.name`, `gen_ai.request.model`, `gen_ai.token.modality`, `minos.cache.hit` | evaluation success, when the provider reports the count |
| `gen_ai.client.inference.usage.output_tokens` | Counter | `{token}` | `gen_ai.operation.name`, `gen_ai.provider.name`, `gen_ai.request.model`, `gen_ai.token.modality`, `minos.cache.hit` | evaluation success, when the provider reports the count |
| `minos.answer.confidence` | Histogram | `1` | `gen_ai.operation.name`, `gen_ai.provider.name`, `gen_ai.request.model`, `minos.operation`, `minos.cache.hit` | each Choice or Score answer |
| `minos.escalations` | Counter | `{escalation}` | `gen_ai.operation.name`, `gen_ai.provider.name`, `gen_ai.request.model`, `minos.escalation.target`, `minos.escalation.reason` | each call whose first answer had an unsure question |
| `minos.fallbacks` | Counter | `{fallback}` | `minos.fallback.outcome`, `minos.fallback.client` | each call whose first fallback step failed and the chain moved on |

- **The duration** carries `gen_ai.response.model` on success and `error.type` on failure, never both. A model listing
  has no request or response model, so its duration carries only the operation, the provider, the server and, on
  failure, the error type.
- **The token histograms** record the tokens of each evaluation, and only a count the provider reported; a count it
  left out records nothing. **The counters** keep the running total, and their `gen_ai.token.modality` is always `text`.
- **`minos.cache.hit`** is `true` on the duration, token and confidence metrics of an evaluation that a
  [cache stage](pipeline.md#caching-decisions) answered, and absent otherwise. A hit is traced and measured only when
  the telemetry stage sits outside the cache stage; with a client's standard pipeline on, a hit records nothing.
- **`minos.escalations`** adds 1 for each call that went through an
  [escalation stage](pipeline.md#escalating-unsure-questions) and had at least one unsure question. `minos.escalation.target`
  is the target's name and `minos.escalation.reason` is `escalated`, `no_time_left` or `target_failed`, for the call as
  a whole. A call whose questions were all sure records nothing, so the counter's total is the number of calls that
  needed the second client. The span tags and the counter appear only when `UseOpenTelemetry` sits outside the
  escalation stage, as in [Stage order](pipeline.md#stage-order); with a client's standard pipeline on, each client has
  its own span and the escalation records none. On an escalated call the token and cost values are the sum over every
  call in `DecisionResponse.Path.Calls`, under the primary's model; price per call from `Path.Calls` or the recorder's
  `calls`. A target or fallback step whose own pipeline has `UseOpenTelemetry` reports its routing and tokens again on
  the outer stage, so put the telemetry stage on the outermost pipeline only.
- **`minos.fallbacks`** adds 1 for each call whose first step in a fallback stage failed with an error the chain moves
  on from. `minos.fallback.outcome` is `answered` when a later step answered, with `minos.fallback.client` set to that
  step's name, or `exhausted` when none did, with no client. The fallback stage counts it itself, so it needs no
  telemetry stage, and a call the first step answers records nothing. The span tags `minos.fallback.steps` and
  `minos.fallback.answered_by` appear when `UseOpenTelemetry` sits outside the fallback stage and a later step answered;
  an exhausted chain's span has `error.type` instead. With escalation outside fallback, the escalated call's span
  carries both stages' tags once. A response a cache stage returns carries none of the routing tags or counts, even
  when it first came from a fallback.
- **Confidence** is the `Confidence` of each Choice and Score answer, a number from 0 to 1.
  [Noul answers](question-types.md) have no confidence and record no point, so a set of Noul questions records none.
  A set with one Choice and one Score records two points for each call.

Each histogram carries bucket boundaries as advice, which an exporter uses unless you configure a view. The durations
run from `0.01` to `81.92` seconds, doubling each time. The token counts run from `1` to `67108864`, four times larger
at each step. The confidence boundaries are `0.1` to `0.9` in steps of `0.1`, then `0.95` and `0.99`.

The same values on a span and on a metric are the same strings, so you can filter a trace and a chart by the same
`gen_ai.request.model` or `error.type`.

### The recorder's metrics

The [decision recorder](recording.md), in `Minos.NET.Recording`, adds these to the meter named `Minos`, at the same
version. Every tag is a fixed value.

| Metric | Kind | Unit | Attributes | Recorded |
| --- | --- | --- | --- | --- |
| `minos.recording.records` | Observable counter | `{record}` | `result`: `written`, `dropped` or `failed` | once for every record, in exactly one result |
| `minos.recording.outcomes` | Observable counter | `{outcome}` | `result`: `written` or `failed` | each outcome the sink was given |
| `minos.recording.erasures` | Observable counter | `{erasure}` | `result`: `written` or `failed` | each erasure the sink was given |
| `minos.recording.shadows` | Observable counter | `{shadow}` | `result`: `written`, `failed`, `dropped`, `skipped_cap` or `skipped_busy` | each shadow candidate: its second write of the record, or the reason it never started |
| `minos.recording.log_failures` | Observable counter | `{event}` | none | the recorder's log events lost because the logger threw |

They are observable counters over totals kept in the process: counting never calls a listener, and a listener reads
the totals when it collects.

## What is never emitted

Minos puts none of these in a span attribute, a metric attribute or a span description: the state, the instructions, the
criteria, the answers or their probabilities, the API key, a header value, `DecisionError.Message`, `DecisionError.Detail` or an
exception message. The one thing a thrown exception adds to a span is the full name of its type, as described above.

Recording never writes the state, a decision id or an erasure key to a log, a trace or a metric, nor the message of a
provider's error. The recorder's log events carry counts and exception type names only, and its metric tags are the
fixed values above.

## The cost of listening

Telemetry is always compiled in. With nothing listening to the source or the meter, the telemetry stage and the raw
calls' instrumentation hand back each call's own task, so the numbers are these:

- **With nothing listening:** nothing extra, whether the call completes synchronously or not. Before the pipeline, a
  typed or built-set call that completed asynchronously paid one extra state machine of 211 B, measured under the JIT;
  the telemetry stage no longer needs it.
- **While listening,** a call pays for the span, its attributes and the measurements. Under Native AOT,
  a typed call pays 1368 B, which is 4616 B listening against 3248 B with nothing listening, and a
  `DecisionRequest` call pays the same 1368 B, 4440 B against 3072 B.
  [Phase 6.3](performance.md#phase-63--the-client-pipeline) in the performance page has the details.

[Phase 3.2](performance.md#phase-32--telemetry) in the performance page has the benchmarks from before the pipeline,
about 1.0 to 1.8 KB per call under the JIT, depending on the path. The AOT gates are
`EvaluateRoundTripWhileListening`, `TypedEvaluateRoundTripWhileListening`, `NeutralEvaluateRoundTripWhileListening` and
`EvaluateBuiltSetRoundTripWhileListening`, and [Native AOT](native-aot.md) lists their budgets. As with logging, a
[hand-written `IDecisionClient`](testing-your-code.md#way-one-a-fake-idecisionclient) emits nothing until you wrap it
with `UseOpenTelemetry()`.

The GenAI conventions are still in development, and the token metric names follow the main branch of the
`semantic-conventions-genai` repository, which has no release yet. Names may change before this package reaches 1.0.

## Next

- [Recording decisions](recording.md): a record of every decision, its outcomes and its erasure, and what the recorder
  emits.
- [Native AOT](native-aot.md): what the library needs to run as a native executable, and the allocation budgets that
  guard it.
- [Diagnostics](diagnostics.md): the compile-time rules for question sets.
- [Performance](performance.md): the measurements behind the costs on this page.
