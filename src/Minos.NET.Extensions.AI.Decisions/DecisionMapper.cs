using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;
using Minos.Generator;
using ZeroAlloc.Results;
using MinosRequest = Minos.DecisionRequest;
using UpstreamRequest = Microsoft.Extensions.AI.DecisionRequest;

namespace Minos.Extensions.AI.Decisions;

/// <summary>
/// Converts questions, state, requests and answers between Minos and the upstream decision abstractions, as
/// docs/extensions-ai-decisions/mapping.md describes row by row.
/// </summary>
/// <remarks>
/// <para>
/// Minos to upstream returns <see cref="DecisionErrorKind.Validation"/> before anything is sent for a set with no
/// questions, as the chat client adapter does, with no <see cref="QuestionFailure"/>. Otherwise it returns
/// <see cref="DecisionErrorKind.Unsupported"/> before anything is sent for each rule the page refuses, in the order a
/// native Minos client uses, generic capability rules before provider-specific ones: MIN201 for each question of a kind
/// the provider does not support in wire order, then each question's page refusals in wire order, one per rule in
/// rule-id order (MIN205, MIN207 to MIN210). Images travel as upstream request contents.
/// </para>
/// <para>
/// Upstream to Minos throws <see cref="MinosDecisionException"/> for a request Minos cannot hold, before anything is
/// sent: <see cref="DecisionErrorKind.Validation"/> for no state or a state that is a number, <c>true</c>, <c>false</c>
/// or <c>null</c>, and <see cref="DecisionErrorKind.Unsupported"/> for instructions or descriptions that are not text
/// and for request contents that are not inline images of a type Minos accepts.
/// </para>
/// <para>Every other loss converts as the page says. No message carries question text or state.</para>
/// </remarks>
[Experimental("MEAI001")]
internal static partial class DecisionMapper
{
    /// <summary>Converts a Minos request to an upstream request and its options.</summary>
    /// <param name="request">The Minos request.</param>
    /// <param name="providerName">The provider, named at the start of each failure message.</param>
    /// <param name="kinds">The question kinds the provider supports; a question of another kind fails with MIN201.</param>
    /// <returns>
    /// The upstream call, <see cref="DecisionErrorKind.Validation"/> for a set with no questions, or
    /// <see cref="DecisionErrorKind.Unsupported"/> with every failure.
    /// </returns>
    /// <remarks>The retry attempt and the deadline are dropped; upstream requests have neither.</remarks>
    internal static Result<UpstreamCall, DecisionError> ToUpstream(MinosRequest request, string providerName, QuestionKinds kinds = QuestionKinds.All)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Definition.Questions.Count == 0)
        {
            return Result<UpstreamCall, DecisionError>.Failure(NoQuestions());
        }

        if (CollectUnsupported(request.Definition, kinds, providerName) is { } failures)
        {
            return Result<UpstreamCall, DecisionError>.Failure(Unsupported(failures));
        }

        var upstream = new UpstreamRequest(Convert(request.Definition))
        {
            State = ToUpstreamState(request.State),
            Contents = ToUpstreamContents(request.Images),
        };
        return Result<UpstreamCall, DecisionError>.Success(new UpstreamCall(upstream, new DecisionOptions { ModelId = request.Model }));
    }

    /// <summary>Converts a Minos question set to upstream questions, in wire order.</summary>
    /// <param name="definition">The question set.</param>
    /// <param name="providerName">The provider, named at the start of each failure message.</param>
    /// <returns>
    /// The questions, <see cref="DecisionErrorKind.Validation"/> for a set with no questions, or
    /// <see cref="DecisionErrorKind.Unsupported"/> with every failure.
    /// </returns>
    internal static Result<IReadOnlyList<DecisionQuestion>, DecisionError> ToUpstreamQuestions(QuestionSetDefinition definition, string providerName)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (definition.Questions.Count == 0)
        {
            return Result<IReadOnlyList<DecisionQuestion>, DecisionError>.Failure(NoQuestions());
        }

        return CollectUnsupported(definition, QuestionKinds.All, providerName) is { } failures
            ? Result<IReadOnlyList<DecisionQuestion>, DecisionError>.Failure(Unsupported(failures))
            : Result<IReadOnlyList<DecisionQuestion>, DecisionError>.Success(Convert(definition));
    }

    /// <summary>Every rule of the mapping page that <paramref name="definition"/> breaks.</summary>
    /// <param name="definition">The question set about to be sent.</param>
    /// <param name="kinds">The question kinds the provider supports.</param>
    /// <param name="providerName">The provider, named at the start of each message.</param>
    /// <returns><see langword="null"/> when the set can be sent; otherwise every failure, in the order the class describes.</returns>
    internal static List<QuestionFailure>? CollectUnsupported(QuestionSetDefinition definition, QuestionKinds kinds, string providerName)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(providerName);

        List<QuestionFailure>? failures = null;
        var questions = definition.Questions;
        if (kinds != QuestionKinds.All)
        {
            foreach (var question in questions)
            {
                if ((kinds & FlagOf(question.Kind)) == QuestionKinds.None)
                {
                    Add(ref failures, DiagnosticIds.UnsupportedQuestionKind, question.Key,
                        providerName + " does not support " + NameOf(question.Kind) + " questions.");
                }
            }
        }

        foreach (var question in questions)
        {
            CollectQuestion(question, providerName, ref failures);
        }

        return failures;
    }

    // The message is copied from Minos.Extensions.AI.ChatDecisionClient, which refuses an empty set the same way before
    // sending; keep the wording the same as there.
    private static DecisionError NoQuestions() => new(DecisionErrorKind.Validation, "The request has no questions.");

    // FlagOf, NameOf and the MIN201 message above are copied from Minos.Transport.CapabilitySet in Minos.NET, which this
    // project cannot see; keep the wording the same as there.
    private static QuestionKinds FlagOf(QuestionKind kind) => kind switch
    {
        QuestionKind.Noul => QuestionKinds.Noul,
        QuestionKind.Choice => QuestionKinds.Choice,
        _ => QuestionKinds.Score,
    };

    private static string NameOf(QuestionKind kind) => kind switch
    {
        QuestionKind.Noul => nameof(QuestionKind.Noul),
        QuestionKind.Choice => nameof(QuestionKind.Choice),
        _ => nameof(QuestionKind.Score),
    };

    /// <summary>Converts Minos state to upstream state: text as a JSON string, JSON as it is.</summary>
    /// <param name="state">The Minos state.</param>
    /// <returns>The JSON value.</returns>
    internal static JsonElement ToUpstreamState(DecisionContent state)
    {
        if (state.TryGetJson(out var json))
        {
            return json;
        }

        if (!state.TryGetString(out var text))
        {
            // DecisionRequest checks its state is initialized, so this is only reached by a caller's own default.
            throw new ArgumentException("The state is uninitialized.", nameof(state));
        }

        // The writer behind it replaces a lone surrogate with U+FFFD, as every Minos writer of text does.
        return JsonSerializer.SerializeToElement(text, DecisionJsonContext.Default.String);
    }

    /// <summary>Converts Minos images to upstream request contents: one <see cref="DataContent"/> per image, in order.</summary>
    /// <param name="images">The Minos images.</param>
    /// <returns>The contents; empty when there are no images.</returns>
    internal static AIContent[] ToUpstreamContents(IReadOnlyList<DecisionImage> images)
    {
        ArgumentNullException.ThrowIfNull(images);

        var contents = images.Count == 0 ? [] : new AIContent[images.Count];
        for (var i = 0; i < contents.Length; i++)
        {
            contents[i] = new DataContent(images[i].Data, images[i].MediaType);
        }

        return contents;
    }

    /// <summary>Converts an upstream request to a Minos request, with a new question set on each call.</summary>
    /// <param name="request">The upstream request.</param>
    /// <param name="options">The upstream options, for the model; may be <see langword="null"/>.</param>
    /// <returns>The Minos request, with the contents as its images, retry attempt 0 and no deadline.</returns>
    /// <exception cref="MinosDecisionException">The request is one Minos cannot hold; see the class remarks.</exception>
    /// <remarks>The options' additional properties and raw representation factory have no Minos slot and are ignored.</remarks>
    internal static MinosRequest ToMinos(UpstreamRequest request, DecisionOptions? options)
    {
        ArgumentNullException.ThrowIfNull(request);

        var state = ToMinosState(request.State);
        var images = ToMinosImages(request.Contents);
        return new MinosRequest(ToMinosDefinition(request.Questions), state) { Model = options?.ModelId, Images = images };
    }

    /// <summary>Converts upstream state to Minos state: a JSON string to text, an object or array to JSON.</summary>
    /// <param name="state">The upstream state.</param>
    /// <returns>The Minos content.</returns>
    /// <exception cref="MinosDecisionException">
    /// <see cref="DecisionErrorKind.Validation"/>: there is no state, or it is a number, <c>true</c>, <c>false</c> or <c>null</c>.
    /// </exception>
    internal static DecisionContent ToMinosState(JsonElement? state)
        => state is { ValueKind: JsonValueKind.String or JsonValueKind.Object or JsonValueKind.Array } json
            ? DecisionContent.FromJson(json)
            : throw Refuse(DecisionErrorKind.Validation, StateMessage);

    /// <summary>Converts upstream request contents to Minos images, in order.</summary>
    /// <param name="contents">The upstream contents.</param>
    /// <returns>The images; empty when there are no contents.</returns>
    /// <exception cref="MinosDecisionException">
    /// <see cref="DecisionErrorKind.Unsupported"/>: a content is not a <see cref="DataContent"/> with inline
    /// <c>image/png</c>, <c>image/jpeg</c>, <c>image/webp</c> or <c>image/gif</c> data.
    /// </exception>
    internal static DecisionImage[] ToMinosImages(IList<AIContent> contents)
    {
        ArgumentNullException.ThrowIfNull(contents);

        var images = contents.Count == 0 ? [] : new DecisionImage[contents.Count];
        for (var i = 0; i < images.Length; i++)
        {
            if (contents[i] is not DataContent { Data.IsEmpty: false } data)
            {
                throw Refuse(DecisionErrorKind.Unsupported, ContentsMessage);
            }

            try
            {
                images[i] = DecisionImage.FromBytes(data.Data, data.MediaType);
            }
            catch (ArgumentException exception)
            {
                throw Refuse(DecisionErrorKind.Unsupported, ContentsMessage, exception);
            }
        }

        return images;
    }

    /// <summary>
    /// Converts upstream questions to a Minos question set, in order. Instructions and descriptions become text: the
    /// text of their <see cref="TextContent"/> items joined with nothing between, as upstream joins a message's text.
    /// Score levels are keyed by position, as Minos keys them; their upstream ids stay on the upstream question.
    /// </summary>
    /// <param name="questions">The upstream questions, which upstream has already checked.</param>
    /// <returns>A new question set.</returns>
    /// <exception cref="MinosDecisionException">
    /// <see cref="DecisionErrorKind.Unsupported"/>: an instruction or description holds a content that is not text.
    /// </exception>
    internal static QuestionSetDefinition ToMinosDefinition(IReadOnlyList<DecisionQuestion> questions)
    {
        ArgumentNullException.ThrowIfNull(questions);

        var converted = new QuestionDefinition[questions.Count];
        for (var i = 0; i < converted.Length; i++)
        {
            converted[i] = ToMinos(questions[i]);
        }

        return new QuestionSetDefinition(converted);
    }

    private static QuestionDefinition ToMinos(DecisionQuestion question) => question switch
    {
        BinaryDecisionQuestion binary => QuestionDefinition.Noul(
            binary.Id, TextOf(binary.Instructions), TextOrNull(binary.TrueDescription), TextOrNull(binary.FalseDescription)),
        ChoiceDecisionQuestion choice => QuestionDefinition.Choice(choice.Id, TextOf(choice.Instructions), Options(choice.Candidates)),
        ScoreDecisionQuestion score => QuestionDefinition.Score(score.Id, TextOf(score.Instructions), Levels(score.Levels)),

        // The base constructor is private protected, so upstream's three question types are the only ones.
        _ => throw new UnreachableException(),
    };

    private static OptionDefinition[] Options(IReadOnlyList<DecisionCandidate> candidates)
    {
        var options = new OptionDefinition[candidates.Count];
        for (var i = 0; i < options.Length; i++)
        {
            options[i] = new OptionDefinition(candidates[i].Id, Criterion.Text(TextOf(candidates[i].Description)));
        }

        return options;
    }

    private static Criterion[] Levels(IReadOnlyList<DecisionScoreLevel> levels)
    {
        var criteria = new Criterion[levels.Count];
        for (var i = 0; i < criteria.Length; i++)
        {
            criteria[i] = Criterion.Text(TextOf(levels[i].Description));
        }

        return criteria;
    }

    private static DecisionContent? TextOrNull(IList<AIContent>? contents)
        => contents is null ? (DecisionContent?)null : DecisionContent.FromString(TextOf(contents));

    // The text items joined with nothing between, as ChatMessage.Text joins them; any other content is refused.
    private static string TextOf(IList<AIContent> contents)
    {
        if (contents.Count == 1 && contents[0] is TextContent single)
        {
            return single.Text;
        }

        var builder = new System.Text.StringBuilder();
        foreach (var content in contents)
        {
            if (content is not TextContent text)
            {
                throw Refuse(DecisionErrorKind.Unsupported, NonTextMessage);
            }

            builder.Append(text.Text);
        }

        return builder.ToString();
    }

    private const string StateMessage = "A Minos decision client takes state that is a JSON string, object or array only.";

    private const string ContentsMessage =
        "A Minos decision client takes request contents that are inline image/png, image/jpeg, image/webp or image/gif data only.";

    private const string NonTextMessage = "A Minos decision client takes instructions and descriptions that are text only.";

    private static MinosDecisionException Refuse(DecisionErrorKind kind, string message, Exception? exception = null)
        => new(new DecisionError(kind, message) { Exception = exception });

    // Called only once CollectUnsupported found nothing, so every upstream constructor check passes.
    private static DecisionQuestion[] Convert(QuestionSetDefinition definition)
    {
        var questions = definition.Questions;
        var converted = new DecisionQuestion[questions.Count];
        for (var i = 0; i < converted.Length; i++)
        {
            converted[i] = Convert(questions[i]);
        }

        return converted;
    }

    private static DecisionQuestion Convert(QuestionDefinition question)
    {
        // Text as it is, JSON as its JSON text: the provider no longer knows the instructions were JSON.
        var instructions = question.Instructions.ToString();
        switch (question.Kind)
        {
            case QuestionKind.Noul:
                return new BinaryDecisionQuestion(question.Key, instructions, StringOrNull(question.WhenTrue), StringOrNull(question.WhenFalse));
            case QuestionKind.Choice:
                var candidates = new DecisionCandidate[question.Options.Count];
                for (var i = 0; i < candidates.Length; i++)
                {
                    var option = question.Options[i];
                    candidates[i] = new DecisionCandidate(option.Key, Description(option));
                }

                return new ChoiceDecisionQuestion(question.Key, candidates, instructions);
            default:
                var levels = new DecisionScoreLevel[question.Options.Count];
                for (var i = 0; i < levels.Length; i++)
                {
                    // The level ids are Minos's position keys, "0", "1" and so on.
                    var level = question.Options[i];
                    levels[i] = new DecisionScoreLevel(level.Key, Description(level));
                }

                return new ScoreDecisionQuestion(question.Key, levels, instructions);
        }
    }

    // An undescribed option is sent with its key, since the key is all a Minos provider sees for it; a JSON criterion
    // as its JSON text.
    private static string Description(OptionDefinition option) => option.Criterion switch
    {
        null => option.Key,
        { Description: { } text } => text,
        { JsonContent: { } json } => json.ToString(),
        _ => throw new UnreachableException(),
    };

    private static string? StringOrNull(DecisionContent? content) => content?.ToString();

    private static void CollectQuestion(QuestionDefinition question, string providerName, ref List<QuestionFailure>? failures)
    {
        var key = question.Key;
        var options = question.Options;

        var detail = false;
        var blankId = string.IsNullOrWhiteSpace(key);
        var blankDescription = false;
        foreach (var option in options)
        {
            blankId |= string.IsNullOrWhiteSpace(option.Key);
            if (option.Criterion is { Description: { } text } criterion)
            {
                blankDescription |= string.IsNullOrWhiteSpace(text);
                detail |= criterion.Examples.Count > 0 || criterion.NotFor.Count > 0;
            }
        }

        var missingInstructions = false;
        if (question.Kind == QuestionKind.Noul)
        {
            blankDescription |= IsBlankText(question.WhenTrue) || IsBlankText(question.WhenFalse);
            missingInstructions = IsBlankText(question.Instructions)
                && (IsBlankOrMissing(question.WhenTrue) || IsBlankOrMissing(question.WhenFalse));
        }

        if (detail)
        {
            Add(ref failures, DiagnosticIds.CriterionDetailUnsupported, key,
                providerName + " does not support Examples or NotFor on a criterion; describe them in its text.");
        }

        if (blankId)
        {
            Add(ref failures, DiagnosticIds.BlankId, key,
                providerName + " does not accept a question or option key that is white space only.");
        }

        if (blankDescription)
        {
            Add(ref failures, DiagnosticIds.BlankDescription, key,
                providerName + " does not accept a description that is empty or white space only.");
        }

        if (missingInstructions)
        {
            Add(ref failures, DiagnosticIds.NoulWithoutInstructions, key,
                providerName + " needs a Noul's instructions, or both WhenTrue and WhenFalse, to be more than white space.");
        }

        if (question.Kind == QuestionKind.Score && options.Count < 2)
        {
            Add(ref failures, DiagnosticIds.SingleLevelScore, key,
                providerName + " needs at least two levels on a Score question.");
        }
    }

    private static void Add(ref List<QuestionFailure>? failures, string rule, string key, string message)
        => (failures ??= []).Add(new QuestionFailure(rule, key, message));

    // JSON content is an object or array, never blank.
    private static bool IsBlankText(DecisionContent? content)
        => content is { } value && value.TryGetString(out var text) && string.IsNullOrWhiteSpace(text);

    private static bool IsBlankOrMissing(DecisionContent? content) => content is null || IsBlankText(content);

    private static DecisionError Unsupported(List<QuestionFailure> failures)
        => new(DecisionErrorKind.Unsupported, failures[0].Message, failures);
}

/// <summary>An upstream request and the options it is sent with.</summary>
/// <param name="Request">The upstream request.</param>
/// <param name="Options">The options, with the model id.</param>
[Experimental("MEAI001")]
internal readonly record struct UpstreamCall(UpstreamRequest Request, DecisionOptions Options);

/// <summary>The source-generated JSON contract for the text the mapper writes, so it stays AOT and trim safe.</summary>
[JsonSerializable(typeof(string))]
internal sealed partial class DecisionJsonContext : JsonSerializerContext;
