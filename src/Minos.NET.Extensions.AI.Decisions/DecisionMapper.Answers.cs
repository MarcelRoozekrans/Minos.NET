using System.Text.Json;
using Microsoft.Extensions.AI;
using ZeroAlloc.Results;
using MinosResponse = Minos.DecisionResponse;

namespace Minos.Extensions.AI.Decisions;

/// <content>
/// The answer conversion, per the answers table of docs/extensions-ai-decisions/mapping.md.
/// </content>
/// <remarks>
/// <para>
/// Minos to upstream, for the Over Minos adapter: every answer carries no raw representation and writes the Minos values
/// upstream has no slot for under <see cref="MinosPropertyKeys"/>: the probability source on every answer, the confidence
/// on a Choice or Score, and the chosen level on a Score. A Score's expected level is reported as its <c>Score</c>. A
/// Minos <see cref="DecisionErrorKind.Refused"/> error becomes one <see cref="UnansweredDecisionAnswer"/> per question;
/// see <see cref="ToUnansweredAnswers"/>.
/// </para>
/// <para>
/// Upstream to Minos, for the Over upstream adapter: answers are paired with questions by id, in any order, and
/// probabilities with options or levels by id, in any order; a distribution must cover every option or level, since a
/// Minos answer holds one probability for each, though upstream allows a partial one. The
/// <c>minos.</c> keys are read back when present, and otherwise the page's assumptions apply: the probability source is
/// <see cref="ProbabilitySource.Model"/>; the confidence is the probability of the selected candidate, or of the most
/// probable level for a Score; a Score's chosen level is the most probable level, the lower one on a tie; and the
/// expected level is <c>Score</c>, or the expected position under the distribution when the provider reported none. The
/// raw representation and every other property are dropped. An <see cref="UnansweredDecisionAnswer"/> makes the call a
/// <see cref="DecisionErrorKind.Refused"/> error, since a Minos response answers every question or none.
/// </para>
/// <para>
/// Distributions are never repaired. On the Over Minos side, a value an upstream answer constructor refuses, such as a
/// probability outside 0 to 1 or a negative score, and answers that do not match their questions, throw a
/// <see cref="MinosDecisionException"/> carrying a <see cref="DecisionError"/> of kind
/// <see cref="DecisionErrorKind.InvalidResponse"/>, with the constructor's exception as its
/// <see cref="DecisionError.Exception"/>. Its message is the mapper's own and names no value.
/// </para>
/// </remarks>
internal static partial class DecisionMapper
{
    private const string MismatchMessage = "The answers do not match the questions they belong to.";

    private const string ChosenLevelMessage =
        "The answer's " + MinosPropertyKeys.ChosenLevel + " property is not the position of one of its question's levels.";

    private const string ConfidenceMessage =
        "The answer's " + MinosPropertyKeys.Confidence + " property is not a probability.";

    private const string RefusedValueMessage = "A Minos answer holds a probability or a score that upstream refuses.";

    private const string NoExpectedLevelMessage = "A Score answer has no score and no probability on any of its question's levels.";

    private const string ProbabilitySourceMessage =
        "The answer's " + MinosPropertyKeys.ProbabilitySource + " property is not model, logprobs or verbalized.";

    /// <summary>Converts a Minos response's answers to upstream answers, one per question in order.</summary>
    /// <param name="response">The Minos response.</param>
    /// <param name="questions">The upstream questions the response answers, in the order they were asked.</param>
    /// <returns>The upstream answers.</returns>
    /// <exception cref="MinosDecisionException">
    /// <see cref="DecisionErrorKind.InvalidResponse"/>: the answers do not match the questions, or an upstream answer
    /// constructor refused a value; see <see cref="ToUpstreamAnswer"/>.
    /// </exception>
    internal static DecisionAnswer[] ToUpstreamAnswers(MinosResponse response, IReadOnlyList<DecisionQuestion> questions)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(questions);

        var answers = response.Answers;
        if (answers.Count != questions.Count)
        {
            throw InvalidAnswers(MismatchMessage);
        }

        var converted = new DecisionAnswer[answers.Count];
        for (var i = 0; i < converted.Length; i++)
        {
            converted[i] = ToUpstreamAnswer(answers[i], questions[i]);
        }

        return converted;
    }

    /// <summary>
    /// Converts a Minos answer to an upstream answer for <paramref name="question"/>, with the candidate or level ids of
    /// that question.
    /// </summary>
    /// <param name="answer">The Minos answer.</param>
    /// <param name="question">The upstream question it answers.</param>
    /// <returns>The upstream answer.</returns>
    /// <exception cref="MinosDecisionException">
    /// <see cref="DecisionErrorKind.InvalidResponse"/>: the answer's key is not the question's id, ordinally; the answer's
    /// kind, probability count or chosen position does not fit the question; or the upstream constructor refused a value,
    /// a probability outside 0 to 1 or a score that is negative or not finite. The message names no value; the
    /// constructor's exception is the error's <see cref="DecisionError.Exception"/>. Values are never repaired.
    /// </exception>
    internal static DecisionAnswer ToUpstreamAnswer(QuestionAnswer answer, DecisionQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);

        // Over Minos pairs answers with questions by position, so a Minos client that reorders them is caught here.
        if (!string.Equals(answer.Key, question.Id, StringComparison.Ordinal))
        {
            throw InvalidAnswers(MismatchMessage);
        }

        try
        {
            var converted = NewUpstreamAnswer(answer, question) ?? throw InvalidAnswers(MismatchMessage);
            converted.AdditionalProperties = Properties(answer);
            return converted;
        }
        catch (ArgumentException exception)
        {
            throw InvalidAnswers(RefusedValueMessage, exception);
        }
    }

    /// <summary>
    /// The upstream answers for a Minos <see cref="DecisionErrorKind.Refused"/> error: one
    /// <see cref="UnansweredDecisionAnswer"/> per question, in order. A question the error names in a failure with rule
    /// <c>refusal</c>, or every question when the error names none, has <see cref="DecisionUnansweredReason.Refusal"/>;
    /// any other question, whose answer the refusal discarded, has no reason.
    /// </summary>
    /// <param name="error">The Minos refusal.</param>
    /// <param name="questions">The upstream questions, in the order they were asked.</param>
    /// <returns>The unanswered answers.</returns>
    internal static DecisionAnswer[] ToUnansweredAnswers(DecisionError error, IReadOnlyList<DecisionQuestion> questions)
    {
        ArgumentNullException.ThrowIfNull(error);
        ArgumentNullException.ThrowIfNull(questions);

        HashSet<string>? refused = null;
        foreach (var failure in error.Failures)
        {
            if (failure is { Rule: RefusalRule, QuestionKey: { } key })
            {
                (refused ??= new HashSet<string>(StringComparer.Ordinal)).Add(key);
            }
        }

        var converted = new DecisionAnswer[questions.Count];
        for (var i = 0; i < converted.Length; i++)
        {
            var question = questions[i];
            converted[i] = new UnansweredDecisionAnswer(question.Id, question.Kind)
            {
                Reason = refused is null || refused.Contains(question.Id) ? DecisionUnansweredReason.Refusal : null,
            };
        }

        return converted;
    }

    // The QuestionFailure rule a Minos Refused error names each refused question with.
    internal const string RefusalRule = "refusal";

    // Null when the answer's kind or shape does not fit the question.
    private static DecisionAnswer? NewUpstreamAnswer(QuestionAnswer answer, DecisionQuestion question)
    {
        switch (question)
        {
            case BinaryDecisionQuestion when answer.Kind == QuestionKind.Noul:
                return new BinaryDecisionAnswer(question.Id, answer.Probability);
            case ChoiceDecisionQuestion choice when answer.Kind == QuestionKind.Choice && Fits(answer, choice.Candidates.Count):
                var candidates = choice.Candidates;
                var choiceProbabilities = new DecisionProbability[candidates.Count];
                for (var i = 0; i < choiceProbabilities.Length; i++)
                {
                    choiceProbabilities[i] = new DecisionProbability(candidates[i].Id, answer.Probabilities[i]);
                }

                return new ChoiceDecisionAnswer(question.Id, candidates[answer.ChosenIndex].Id, choiceProbabilities);
            case ScoreDecisionQuestion score when answer.Kind == QuestionKind.Score && Fits(answer, score.Levels.Count):
                var levels = score.Levels;
                var scoreProbabilities = new DecisionProbability[levels.Count];
                for (var i = 0; i < scoreProbabilities.Length; i++)
                {
                    scoreProbabilities[i] = new DecisionProbability(levels[i].Id, answer.Probabilities[i]);
                }

                return new ScoreDecisionAnswer(question.Id, answer.Expected, scoreProbabilities);
            default:
                return null;
        }
    }

    /// <summary>
    /// Converts upstream answers to Minos answers for <paramref name="definition"/>, one per question in question order.
    /// The answers are paired with the questions by id and may come in any order.
    /// </summary>
    /// <param name="answers">The upstream answers.</param>
    /// <param name="definition">The Minos questions they answer, whose keys are the upstream ids.</param>
    /// <returns>
    /// The Minos answers; <see cref="DecisionErrorKind.Refused"/> when any answer is an
    /// <see cref="UnansweredDecisionAnswer"/>, with one <see cref="QuestionFailure"/> of rule <c>refusal</c> per unanswered
    /// question in question order; or <see cref="DecisionErrorKind.InvalidResponse"/> when the answers are not exactly one
    /// per question, or see <see cref="ToMinosAnswer"/>.
    /// </returns>
    internal static Result<QuestionAnswer[], DecisionError> ToMinosAnswers(IList<DecisionAnswer> answers, QuestionSetDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(answers);
        ArgumentNullException.ThrowIfNull(definition);

        var questions = definition.Questions;
        if (answers.Count != questions.Count)
        {
            return Result<QuestionAnswer[], DecisionError>.Failure(Invalid(MismatchMessage));
        }

        var paired = new DecisionAnswer[questions.Count];
        List<QuestionFailure>? unanswered = null;
        for (var i = 0; i < paired.Length; i++)
        {
            if (Find(answers, questions[i].Key) is not { } found)
            {
                return Result<QuestionAnswer[], DecisionError>.Failure(Invalid(MismatchMessage));
            }

            paired[i] = found;
            if (found is UnansweredDecisionAnswer)
            {
                var key = questions[i].Key;
                (unanswered ??= []).Add(new QuestionFailure(RefusalRule, key, "The model did not answer '" + key + "'."));
            }
        }

        if (unanswered is not null)
        {
            return Result<QuestionAnswer[], DecisionError>.Failure(Refused(unanswered));
        }

        var converted = new QuestionAnswer[paired.Length];
        for (var i = 0; i < converted.Length; i++)
        {
            var answer = ToMinosAnswer(paired[i], questions[i]);
            if (answer.IsFailure)
            {
                return Result<QuestionAnswer[], DecisionError>.Failure(answer.Error);
            }

            converted[i] = answer.Value;
        }

        return Result<QuestionAnswer[], DecisionError>.Success(converted);
    }

    /// <summary>Converts an upstream answer to a Minos answer for <paramref name="question"/>.</summary>
    /// <param name="answer">The upstream answer, whose distribution upstream has already checked.</param>
    /// <param name="question">The Minos question it answers, whose option keys are the upstream candidate or level ids.</param>
    /// <returns>
    /// The Minos answer; or <see cref="DecisionErrorKind.InvalidResponse"/> when the answer's id or kind does not match the
    /// question, its probability ids are not each of the question's option keys once, in any order, or a <c>minos.</c> key holds a value that is not what the key defines. No message names
    /// a value.
    /// </returns>
    internal static Result<QuestionAnswer, DecisionError> ToMinosAnswer(DecisionAnswer answer, QuestionDefinition question)
    {
        ArgumentNullException.ThrowIfNull(answer);
        ArgumentNullException.ThrowIfNull(question);

        if (!string.Equals(answer.QuestionId, question.Key, StringComparison.Ordinal))
        {
            return Result<QuestionAnswer, DecisionError>.Failure(Invalid(MismatchMessage));
        }

        var properties = answer.AdditionalProperties;
        if (!TryReadSource(properties, out var source))
        {
            return Result<QuestionAnswer, DecisionError>.Failure(Invalid(ProbabilitySourceMessage));
        }

        switch (answer)
        {
            case BinaryDecisionAnswer binary when question.Kind == QuestionKind.Noul:
                return Result<QuestionAnswer, DecisionError>.Success(QuestionAnswer.Noul(binary.TrueProbability, source));

            case ChoiceDecisionAnswer choice when question.Kind == QuestionKind.Choice:
            {
                if (Probabilities(choice.Probabilities, question) is not { } p)
                {
                    break;
                }

                var selected = IndexOf(question, choice.SelectedCandidateId);
                if (selected < 0)
                {
                    break;
                }

                if (!TryReadConfidence(properties, p[selected], out var confidence))
                {
                    return Result<QuestionAnswer, DecisionError>.Failure(Invalid(ConfidenceMessage));
                }

                return Result<QuestionAnswer, DecisionError>.Success(QuestionAnswer.Choice(selected, confidence, p, source));
            }

            case ScoreDecisionAnswer score when question.Kind == QuestionKind.Score:
            {
                if (Probabilities(score.Probabilities, question) is not { } p)
                {
                    break;
                }

                var mostProbable = MostProbable(p);
                if (!TryReadChosenLevel(properties, p.Length, mostProbable, out var level))
                {
                    return Result<QuestionAnswer, DecisionError>.Failure(Invalid(ChosenLevelMessage));
                }

                if (!TryReadConfidence(properties, p[mostProbable], out var confidence))
                {
                    return Result<QuestionAnswer, DecisionError>.Failure(Invalid(ConfidenceMessage));
                }

                if ((score.Score ?? ExpectedPosition(p)) is not { } expected)
                {
                    return Result<QuestionAnswer, DecisionError>.Failure(Invalid(NoExpectedLevelMessage));
                }

                return Result<QuestionAnswer, DecisionError>.Success(QuestionAnswer.Score(level, expected, confidence, p, source));
            }
        }

        return Result<QuestionAnswer, DecisionError>.Failure(Invalid(MismatchMessage));
    }

    // The one answer for a question id, or null when there is none or more than one.
    private static DecisionAnswer? Find(IList<DecisionAnswer> answers, string key)
    {
        DecisionAnswer? found = null;
        foreach (var answer in answers)
        {
            if (answer is not null && string.Equals(answer.QuestionId, key, StringComparison.Ordinal))
            {
                if (found is not null)
                {
                    return null;
                }

                found = answer;
            }
        }

        return found;
    }

    // The probability-weighted level position, normalized by the total, as upstream's GetExpectedScore computes it;
    // null when every probability is 0.
    private static double? ExpectedPosition(double[] p)
    {
        double total = 0, weighted = 0;
        for (var i = 0; i < p.Length; i++)
        {
            total += p[i];
            weighted += p[i] * i;
        }

        return total > 0 ? weighted / total : null;
    }

    private static DecisionError Refused(List<QuestionFailure> failures)
    {
        var keys = new string[failures.Count];
        for (var i = 0; i < keys.Length; i++)
        {
            keys[i] = failures[i].QuestionKey!;
        }

        // Upstream may give a reason other than a refusal, so the wording does not say refused.
        return new DecisionError(DecisionErrorKind.Refused, "The model did not answer: " + string.Join(", ", keys) + ".", failures);
    }

    private static MinosDecisionException InvalidAnswers(string message, Exception? exception = null)
        => new(new DecisionError(DecisionErrorKind.InvalidResponse, message) { Exception = exception });

    private static bool Fits(QuestionAnswer answer, int count) => answer.Probabilities.Length == count && answer.ChosenIndex < count;

    private static AdditionalPropertiesDictionary Properties(QuestionAnswer answer)
    {
        var properties = new AdditionalPropertiesDictionary();
        if (answer.Kind == QuestionKind.Score)
        {
            properties.Add(MinosPropertyKeys.ChosenLevel, answer.ChosenIndex);
        }

        if (answer.Kind != QuestionKind.Noul)
        {
            properties.Add(MinosPropertyKeys.Confidence, answer.Confidence);
        }

        properties.Add(MinosPropertyKeys.ProbabilitySource, answer.ProbabilitySource switch
        {
            ProbabilitySource.Logprobs => MinosPropertyKeys.Logprobs,
            ProbabilitySource.Verbalized => MinosPropertyKeys.Verbalized,
            _ => MinosPropertyKeys.Model,
        });
        return properties;
    }

    // The values in option order, paired by id in any order, as upstream allows; null unless every option has one.
    // Upstream also allows a partial distribution, but a Minos answer holds one probability per option.
    private static double[]? Probabilities(IReadOnlyList<DecisionProbability> probabilities, QuestionDefinition question)
    {
        var options = question.Options;
        if (probabilities.Count != options.Count)
        {
            return null;
        }

        var values = new double[options.Count];
        foreach (var probability in probabilities)
        {
            // Upstream refuses duplicate ids, so with the counts equal every option is found exactly once.
            var index = IndexOf(question, probability.Id);
            if (index < 0)
            {
                return null;
            }

            values[index] = probability.Value;
        }

        return values;
    }

    // Upstream checks that the selected candidate is in the distribution, so -1 is only reached by an answer it did not build.
    private static int IndexOf(QuestionDefinition question, string id)
    {
        var options = question.Options;
        for (var i = 0; i < options.Count; i++)
        {
            if (string.Equals(options[i].Key, id, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }

    // The most probable position, the lower one on a tie, as the typed Score answer documents its level.
    private static int MostProbable(double[] p)
    {
        var picked = 0;
        for (var i = 1; i < p.Length; i++)
        {
            if (p[i] > p[picked])
            {
                picked = i;
            }
        }

        return picked;
    }

    private static bool TryReadSource(IReadOnlyDictionary<string, object?>? properties, out ProbabilitySource source)
    {
        source = ProbabilitySource.Model;
        if (properties is null || !properties.TryGetValue(MinosPropertyKeys.ProbabilitySource, out var value))
        {
            return true;
        }

        var text = value switch
        {
            string s => s,
            JsonElement { ValueKind: JsonValueKind.String } json => json.GetString(),
            _ => null,
        };

        switch (text)
        {
            case MinosPropertyKeys.Model:
                return true;
            case MinosPropertyKeys.Logprobs:
                source = ProbabilitySource.Logprobs;
                return true;
            case MinosPropertyKeys.Verbalized:
                source = ProbabilitySource.Verbalized;
                return true;
            default:
                return false;
        }
    }

    private static bool TryReadConfidence(IReadOnlyDictionary<string, object?>? properties, double assumed, out double confidence)
    {
        confidence = assumed;
        if (properties is null || !properties.TryGetValue(MinosPropertyKeys.Confidence, out var value))
        {
            return true;
        }

        double? number = value switch
        {
            double d => d,
            float f => f,
            decimal m => (double)m,
            int i => i,
            long l => l,
            JsonElement { ValueKind: JsonValueKind.Number } json when json.TryGetDouble(out var d) => d,
            _ => null,
        };

        if (number is not (>= 0 and <= 1))
        {
            return false;
        }

        confidence = number.Value;
        return true;
    }

    private static bool TryReadChosenLevel(IReadOnlyDictionary<string, object?>? properties, int count, int assumed, out int level)
    {
        level = assumed;
        if (properties is null || !properties.TryGetValue(MinosPropertyKeys.ChosenLevel, out var value))
        {
            return true;
        }

        long? position = value switch
        {
            int i => i,
            long l => l,
            JsonElement { ValueKind: JsonValueKind.Number } json when json.TryGetInt64(out var l) => l,
            _ => null,
        };

        if (position is not { } p || p < 0 || p >= count)
        {
            return false;
        }

        level = (int)p;
        return true;
    }

    private static DecisionError Invalid(string message) => new(DecisionErrorKind.InvalidResponse, message);
}
