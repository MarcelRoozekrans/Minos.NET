using System.Text.Json;
using Minos.Extensions.AI.Decisions;
using ZeroAlloc.Results;
using UpstreamBinaryAnswer = Microsoft.Extensions.AI.BinaryDecisionAnswer;
using UpstreamBinaryQuestion = Microsoft.Extensions.AI.BinaryDecisionQuestion;
using UpstreamClient = Microsoft.Extensions.AI.IDecisionClient;
using UpstreamMetadata = Microsoft.Extensions.AI.DecisionClientMetadata;
using UpstreamRequest = Microsoft.Extensions.AI.DecisionRequest;

namespace Minos.AotSmoke;

/// <summary>
/// The adapters to the Microsoft.Extensions.AI decision abstractions under Native AOT: a Minos client taken to upstream
/// and back answers what it answered, an upstream call over a Minos client reads its answers, the services both answer,
/// and a Minos failure thrown upstream as a <see cref="MinosDecisionException"/> comes back as the same error.
/// </summary>
#pragma warning disable MEAI001 // The upstream decision abstractions are experimental; exercising them is the point.
internal static class ExtensionsAIDecisionsChecks
{
    [Covers("static Minos.Extensions.AI.Decisions.DecisionClientAdapterExtensions.AsUpstreamDecisionClient(this Minos.IDecisionClient! client) -> Minos.Extensions.AI.Decisions.MinosDecisionClient!")]
    [Covers("static Minos.Extensions.AI.Decisions.DecisionClientAdapterExtensions.AsMinosDecisionClient(this Microsoft.Extensions.AI.IDecisionClient! client) -> Minos.Extensions.AI.Decisions.UpstreamDecisionClient!")]
    [Covers("Minos.Extensions.AI.Decisions.UpstreamDecisionClient.EvaluateAsync(Minos.DecisionRequest! request, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) -> System.Threading.Tasks.ValueTask<ZeroAlloc.Results.Result<Minos.DecisionResponse!, Minos.DecisionError!>>")]
    [Covers("Minos.Extensions.AI.Decisions.UpstreamDecisionClient.GetService(System.Type! serviceType, object? serviceKey = null) -> object?")]
    [Covers("Minos.Extensions.AI.Decisions.UpstreamDecisionClient.Dispose() -> void")]
    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionClient.GetService(System.Type! serviceType, object? serviceKey = null) -> object?")]
    public static async Task AMinosAnswerTakenToUpstreamAndBackIsTheSame()
    {
        var inner = new FixedResponseClient(PipelineChecks.TriageResponse());
        var upstream = inner.AsUpstreamDecisionClient();
        var client = upstream.AsMinosDecisionClient();

        var result = await client.EvaluateAsync(new DecisionRequest(SmokeTriage.Definition, SmokeAnswers.State)).ConfigureAwait(false);
        var services = ReferenceEquals(client.GetService(typeof(UpstreamDecisionClient)), client)
            && ReferenceEquals(upstream.GetService(typeof(MinosDecisionClient)), upstream)
            && upstream.GetService(typeof(UpstreamMetadata)) is UpstreamMetadata;
        client.Dispose();

        Program.Check(
            result.IsSuccess
                && result.Value.Answers.Count == 3
                && result.Value.Answers[0].Probability == 0.1
                && services
                && inner.Calls == 1
                && inner.Disposed,
            "a Minos client taken to upstream with AsUpstreamDecisionClient and back with AsMinosDecisionClient answers the same, answers its services, and disposes the client it wraps, under Native AOT");
    }

    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionClient.MinosDecisionClient(Minos.IDecisionClient! innerClient) -> void")]
    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionClient.GetDecisionAsync(Microsoft.Extensions.AI.DecisionRequest! request, Microsoft.Extensions.AI.DecisionOptions? options = null, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken)) -> System.Threading.Tasks.Task<Microsoft.Extensions.AI.DecisionResponse!>!")]
    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionClient.Dispose() -> void")]
    public static async Task AnUpstreamCallOverAMinosClientReadsItsAnswersAndThrowsItsErrors()
    {
        var inner = new FixedResponseClient(new DecisionResponse(
            new QuestionSetDefinition(QuestionDefinition.Noul("urgent", "Is it urgent?")), [QuestionAnswer.Noul(0.8)]));
        var answering = new MinosDecisionClient(inner);
        var response = await answering.GetDecisionAsync(Request()).ConfigureAwait(false);
        answering.Dispose();

        using var failing = new MinosDecisionClient(new FailingClient());
        DecisionError? thrown = null;
        try
        {
            await failing.GetDecisionAsync(Request()).ConfigureAwait(false);
        }
        catch (MinosDecisionException exception)
        {
            thrown = exception.Error;
        }

        Program.Check(
            response.Answers is [UpstreamBinaryAnswer { QuestionId: "urgent", TrueProbability: 0.8 }]
                && thrown is { Kind: DecisionErrorKind.Timeout }
                && inner.Disposed,
            "an upstream GetDecisionAsync over a Minos client reads its answers, throws a MinosDecisionException carrying its error, and disposes the client it wraps, under Native AOT");
    }

    [Covers("Minos.Extensions.AI.Decisions.UpstreamDecisionClient.UpstreamDecisionClient(Microsoft.Extensions.AI.IDecisionClient! innerClient) -> void")]
    public static async Task AnUpstreamFailureComesBackAsTheMinosError()
    {
        using var client = new UpstreamDecisionClient((UpstreamClient)new MinosDecisionClient(new FailingClient()));

        var result = await client.EvaluateAsync(new DecisionRequest(SmokeTriage.Definition, SmokeAnswers.State), CancellationToken.None).ConfigureAwait(false);

        Program.Check(
            result.IsFailure && result.Error.Kind == DecisionErrorKind.Timeout,
            "a MinosDecisionException from an upstream client comes back from UpstreamDecisionClient as the Minos error it carries, under Native AOT");
    }

    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionException.MinosDecisionException() -> void")]
    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionException.MinosDecisionException(Minos.DecisionError! error) -> void")]
    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionException.MinosDecisionException(string! message) -> void")]
    [Covers("Minos.Extensions.AI.Decisions.MinosDecisionException.MinosDecisionException(string! message, System.Exception? innerException) -> void")]
    public static void TheExceptionConstructorsKeepWhatTheyAreGiven()
    {
        var error = new DecisionError(DecisionErrorKind.Timeout, "The call took too long.");
        var inner = new InvalidOperationException("inner");

        var empty = new MinosDecisionException();
        var fromError = new MinosDecisionException(error);
        var fromMessage = new MinosDecisionException("message");
        var withInner = new MinosDecisionException("message", inner);

        Program.Check(
            empty.Error is null
                && ReferenceEquals(fromError.Error, error)
                && fromMessage is { Message: "message", Error: null }
                && withInner is { Message: "message", Error: null }
                && ReferenceEquals(withInner.InnerException, inner),
            "MinosDecisionException's four constructors keep the error, message and inner exception they are given, under Native AOT");
    }

    // A JSON string state, parsed rather than serialized: reflection-based serialization is off under Native AOT.
    private static UpstreamRequest Request()
    {
        using var state = JsonDocument.Parse("\"ticket text\"");
        return new UpstreamRequest([new UpstreamBinaryQuestion("urgent", "Is it urgent?")]) { State = state.RootElement.Clone() };
    }

    /// <summary>A Minos client whose every call fails with a timeout.</summary>
    private sealed class FailingClient : IDecisionClient
    {
        public ValueTask<Result<DecisionResponse, DecisionError>> EvaluateAsync(DecisionRequest request, CancellationToken cancellationToken = default)
            => new(Result<DecisionResponse, DecisionError>.Failure(new DecisionError(DecisionErrorKind.Timeout, "The call took too long.")));

        public object? GetService(Type serviceType, object? serviceKey = null)
            => serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

        public void Dispose()
        {
        }
    }
}
#pragma warning restore MEAI001
