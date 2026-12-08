using System.Text.Json;
using Microsoft.Extensions.AI;
using MinosResponse = Minos.DecisionResponse;

namespace Minos.Extensions.AI.Decisions.Tests;

/// <summary>
/// The answer conversion of <see cref="DecisionMapper"/>, both ways, with a case for each row of the mapping page's
/// answers table that is a loss or has no counterpart.
/// </summary>
public sealed class DecisionMapperAnswerTests
{
    private const string Provider = "Upstream";

    private static readonly QuestionSetDefinition Definition = new(
        QuestionDefinition.Noul("urgent", "Is it urgent?"),
        QuestionDefinition.Choice("team", "Which team?", new OptionDefinition("billing", "Payments"), new OptionDefinition("tech", "Bugs"), new OptionDefinition("sales", "Deals")),
        QuestionDefinition.Score("priority", "How soon?", "Never", "Later", "This week", "Today"));

    // The upstream questions an upstream caller sends Over Minos: level ids of its own, not Minos's position keys.
    private static readonly DecisionQuestion[] UpstreamQuestions =
    [
        new BinaryDecisionQuestion("urgent", "Is it urgent?"),
        new ChoiceDecisionQuestion("team", [new("billing", "Payments"), new("tech", "Bugs"), new("sales", "Deals")], "Which team?"),
        new ScoreDecisionQuestion("priority", [new("never", "Never"), new("later", "Later"), new("week", "This week"), new("today", "Today")], "How soon?"),
    ];

    // ---- Minos to upstream: Over Minos ----

    [Fact]
    public void AnAnswerForAnotherQuestion_ThrowsAnInvalidResponse_ThatNamesNoKey()
    {
        // The right kind and option count, but the key of another question: Over Minos pairs by position, so the key is checked.
        var error = AssertInvalid(() => DecisionMapper.ToUpstreamAnswer(Keyed(QuestionAnswer.Noul(0.9), "other"), UpstreamQuestions[0]));

        Assert.Equal("The answers do not match the questions they belong to.", error.Message);
        AssertInvalid(() => DecisionMapper.ToUpstreamAnswer(QuestionAnswer.Noul(0.9), UpstreamQuestions[0]));
    }

    [Fact]
    public void ANoulAnswer_BecomesABinaryAnswer_WithItsProbabilityAndSource()
    {
        var answer = Assert.IsType<BinaryDecisionAnswer>(
            DecisionMapper.ToUpstreamAnswer(Keyed(QuestionAnswer.Noul(0.83, ProbabilitySource.Logprobs), UpstreamQuestions[0].Id), UpstreamQuestions[0]));

        Assert.Equal(("urgent", DecisionKind.Binary, 0.83), (answer.QuestionId, answer.Kind, answer.TrueProbability));
        Assert.Null(answer.RawRepresentation);

        // A Noul has no confidence and no chosen level, so only the source is written.
        var properties = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(answer.AdditionalProperties);
        Assert.Equal(["minos.probabilitySource"], properties.Keys);
        Assert.Equal("logprobs", properties["minos.probabilitySource"]);
    }

    [Fact]
    public void AChoiceAnswer_BecomesAChoiceAnswer_WithTheSelectedIdProbabilitiesConfidenceAndSource()
    {
        // The chosen option is not the most probable one; the adapter keeps it as it is.
        var minos = QuestionAnswer.Choice(1, 0.4, [0.5, 0.3, 0.2], ProbabilitySource.Verbalized);

        var answer = Assert.IsType<ChoiceDecisionAnswer>(DecisionMapper.ToUpstreamAnswer(Keyed(minos, UpstreamQuestions[1].Id), UpstreamQuestions[1]));

        Assert.Equal(("team", DecisionKind.Choice, "tech"), (answer.QuestionId, answer.Kind, answer.SelectedCandidateId));
        Assert.Equal([("billing", 0.5), ("tech", 0.3), ("sales", 0.2)], answer.Probabilities.Select(p => (p.Id, p.Value)));

        var properties = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(answer.AdditionalProperties);
        Assert.Equal(["minos.confidence", "minos.probabilitySource"], properties.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(0.4, properties["minos.confidence"]);
        Assert.Equal("verbalized", properties["minos.probabilitySource"]);
    }

    [Fact]
    public void AScoreAnswer_BecomesAScoreAnswer_WithTheExpectedLevelAsScore_AndTheLevelIdsOfTheUpstreamQuestion()
    {
        var minos = QuestionAnswer.Score(1, 1.4, 0.55, [0.1, 0.55, 0.2, 0.15]);

        var answer = Assert.IsType<ScoreDecisionAnswer>(DecisionMapper.ToUpstreamAnswer(Keyed(minos, UpstreamQuestions[2].Id), UpstreamQuestions[2]));

        Assert.Equal(("priority", DecisionKind.Score, 1.4), (answer.QuestionId, answer.Kind, answer.Score));
        Assert.Equal([("never", 0.1), ("later", 0.55), ("week", 0.2), ("today", 0.15)], answer.Probabilities.Select(p => (p.Id, p.Value)));

        var properties = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(answer.AdditionalProperties);
        Assert.Equal(["minos.chosenLevel", "minos.confidence", "minos.probabilitySource"], properties.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(1, properties["minos.chosenLevel"]);
        Assert.Equal(0.55, properties["minos.confidence"]);
        Assert.Equal("model", properties["minos.probabilitySource"]);
    }

    [Fact]
    public void AScoreFromTheGuardrailsRecordings_IsKeptAsReported()
    {
        // A recorded answer: the provider's expected level is 2.97, the rounded distribution's is 2.98.
        double[] probabilities = [0, 0, 0.02, 0.98];
        var question = new ScoreDecisionQuestion("severity", [new("0", "None"), new("1", "Low"), new("2", "High"), new("3", "Severe")]);

        var answer = Assert.IsType<ScoreDecisionAnswer>(
            DecisionMapper.ToUpstreamAnswer(Keyed(QuestionAnswer.Score(3, 2.97, 0.98, probabilities), question.Id), question));

        Assert.Equal(2.97, answer.Score);
        Assert.Equal(probabilities, answer.Probabilities.Select(p => p.Value));
    }

    [Fact]
    public void ARoundedDistribution_IsKeptAsReported()
    {
        // Sums to 0.99 and is not repaired.
        var answer = Assert.IsType<ChoiceDecisionAnswer>(
            DecisionMapper.ToUpstreamAnswer(Keyed(QuestionAnswer.Choice(0, 0.33, [0.33, 0.33, 0.33]), UpstreamQuestions[1].Id), UpstreamQuestions[1]));

        Assert.Equal([0.33, 0.33, 0.33], answer.Probabilities.Select(p => p.Value));
    }

    [Theory]
    [InlineData(-0.5)]
    [InlineData(-3)]
    public void AScoreUpstreamRefuses_ThrowsAnInvalidResponse_ThatNamesNoValue(double expected)
    {
        var score = QuestionAnswer.Score(0, expected, 0.25, [0.25, 0.25, 0.25, 0.25]);

        var error = AssertInvalid(() => DecisionMapper.ToUpstreamAnswer(Keyed(score, UpstreamQuestions[2].Id), UpstreamQuestions[2]));

        Assert.Equal("A Minos answer holds a probability or a score that upstream refuses.", error.Message);
        Assert.IsType<ArgumentOutOfRangeException>(error.Error?.Exception);
        Assert.DoesNotContain(expected.ToString(System.Globalization.CultureInfo.InvariantCulture), error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnAnswerOfAnotherKind_ThanItsQuestion_ThrowsAnInvalidResponse()
    {
        var error = AssertInvalid(
            () => DecisionMapper.ToUpstreamAnswer(Keyed(QuestionAnswer.Noul(0.9), UpstreamQuestions[1].Id), UpstreamQuestions[1]));
        Assert.DoesNotContain("0.9", error.Message, StringComparison.Ordinal);

        AssertInvalid(
            () => DecisionMapper.ToUpstreamAnswer(Keyed(QuestionAnswer.Choice(0, 1, [1, 0]), UpstreamQuestions[1].Id), UpstreamQuestions[1]));
    }

    [Fact]
    public void ARefusal_BecomesOneUnansweredAnswerPerQuestion_WithTheRefusalReasonOnTheRefusedOnes()
    {
        var error = new DecisionError(
            DecisionErrorKind.Refused, "The model refused to answer: team.", [new QuestionFailure("refusal", "team", "The model refused to answer 'team'.")]);

        var answers = DecisionMapper.ToUnansweredAnswers(error, UpstreamQuestions);

        Assert.Equal(
            [("urgent", DecisionKind.Binary, (DecisionUnansweredReason?)null), ("team", DecisionKind.Choice, DecisionUnansweredReason.Refusal), ("priority", DecisionKind.Score, null)],
            answers.Select(a => Assert.IsType<UnansweredDecisionAnswer>(a)).Select(a => (a.QuestionId, a.Kind, a.Reason)));
    }

    [Fact]
    public void ARefusalThatNamesNoQuestion_RefusesEveryQuestion()
    {
        var answers = DecisionMapper.ToUnansweredAnswers(new DecisionError(DecisionErrorKind.Refused, "Refused."), UpstreamQuestions);

        Assert.All(answers, a => Assert.Equal(DecisionUnansweredReason.Refusal, Assert.IsType<UnansweredDecisionAnswer>(a).Reason));
    }

    [Fact]
    public void AMinosResponse_ConvertsToOneUpstreamAnswerPerQuestion_InOrder()
    {
        var definition = DecisionMapper.ToMinosDefinition(UpstreamQuestions);
        var response = new MinosResponse(definition, [
            QuestionAnswer.Noul(0.2),
            QuestionAnswer.Choice(2, 0.7, [0.1, 0.2, 0.7]),
            QuestionAnswer.Score(3, 2.88, 0.9, [0, 0.02, 0.08, 0.9]),
        ]);

        var answers = DecisionMapper.ToUpstreamAnswers(response, UpstreamQuestions);

        Assert.Equal(["urgent", "team", "priority"], answers.Select(a => a.QuestionId));
        Assert.Equal([DecisionKind.Binary, DecisionKind.Choice, DecisionKind.Score], answers.Select(a => a.Kind));
    }

    // A factory answer has no key; a response gives it the key of its question. This builds a one-question response
    // whose question has the answer's kind and option count and the given key, so the answer carries that key.
    private static QuestionAnswer Keyed(QuestionAnswer answer, string key)
    {
        var count = answer.Probabilities.Length;
        var question = answer.Kind switch
        {
            QuestionKind.Noul => QuestionDefinition.Noul(key, "Question?"),
            QuestionKind.Choice => QuestionDefinition.Choice(
                key, "Question?", [.. Enumerable.Range(0, count).Select(i => new OptionDefinition("o" + i.ToString(System.Globalization.CultureInfo.InvariantCulture), "Option"))]),
            _ => QuestionDefinition.Score(key, "Question?", [.. Enumerable.Range(0, count).Select(_ => (Criterion)"Level")]),
        };

        return new MinosResponse(new QuestionSetDefinition(question), [answer]).Answers[0];
    }

    // ---- Upstream to Minos: Over upstream ----

    [Fact]
    public void ABinaryAnswer_BecomesANoulAnswer_WithModelAsTheAssumedSource()
    {
        var answer = Success(DecisionMapper.ToMinosAnswer(new BinaryDecisionAnswer("urgent", 0.71), Definition.Questions[0]));

        Assert.Equal((QuestionKind.Noul, 0.71, -1, 0.0), (answer.Kind, answer.Probability, answer.ChosenIndex, answer.Confidence));
        Assert.Equal(ProbabilitySource.Model, answer.ProbabilitySource);
    }

    [Fact]
    public void AChoiceAnswer_BecomesAChoiceAnswer_AtTheSelectedPosition_WithItsProbabilityAsTheAssumedConfidence()
    {
        // The selected candidate is not the most probable one: it is kept, and its own probability is the confidence.
        var upstream = new ChoiceDecisionAnswer("team", "tech", [new("billing", 0.6), new("tech", 0.3), new("sales", 0.1)]);

        var answer = Success(DecisionMapper.ToMinosAnswer(upstream, Definition.Questions[1]));

        Assert.Equal((QuestionKind.Choice, 1, 0.3), (answer.Kind, answer.ChosenIndex, answer.Confidence));
        Assert.Equal([0.6, 0.3, 0.1], answer.Probabilities.ToArray());
        Assert.Equal(ProbabilitySource.Model, answer.ProbabilitySource);
    }

    [Fact]
    public void AScoreAnswer_WithoutKeys_TakesTheMostProbableLevel_TheLowerOnATie_AndItsProbabilityAsConfidence()
    {
        var upstream = new ScoreDecisionAnswer("priority", 1.65, [new("0", 0.1), new("1", 0.35), new("2", 0.35), new("3", 0.2)]);

        var answer = Success(DecisionMapper.ToMinosAnswer(upstream, Definition.Questions[2]));

        Assert.Equal((QuestionKind.Score, 1, 0.35), (answer.Kind, answer.ChosenIndex, answer.Confidence));
        Assert.Equal(1.65, answer.Expected);
        Assert.Equal([0.1, 0.35, 0.35, 0.2], answer.Probabilities.ToArray());
        Assert.Equal(ProbabilitySource.Model, answer.ProbabilitySource);
    }

    [Fact]
    public void AScoreAnswer_WithoutAScore_TakesTheExpectedPositionAsTheExpectedLevel()
    {
        var upstream = new ScoreDecisionAnswer("priority", null, [new("0", 0), new("1", 0.5), new("2", 0.25), new("3", 0.25)]);
        var question = new ScoreDecisionQuestion("priority", [new("0", "a"), new("1", "b"), new("2", "c"), new("3", "d")]);

        var answer = Success(DecisionMapper.ToMinosAnswer(upstream, Definition.Questions[2]));

        Assert.Equal(upstream.GetExpectedScore(question), answer.Expected);
        Assert.Equal(1.75, answer.Expected, 9);
    }

    [Fact]
    public void AScoreAnswer_WithoutAScoreOrAnyProbability_IsAnInvalidResponse()
    {
        var upstream = new ScoreDecisionAnswer("priority", null, [new("0", 0), new("1", 0), new("2", 0), new("3", 0)]);

        var result = DecisionMapper.ToMinosAnswer(upstream, Definition.Questions[2]);

        Assert.True(result.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, result.Error.Kind);
    }

    [Fact]
    public void TheProbabilitySource_IsModel_WithoutTheKey()
    {
        DecisionAnswer[] upstream =
        [
            new BinaryDecisionAnswer("urgent", 0.5),
            new ChoiceDecisionAnswer("team", "billing", [new("billing", 0.5), new("tech", 0.25), new("sales", 0.25)]),
            new ScoreDecisionAnswer("priority", null, [new("0", 0.25), new("1", 0.25), new("2", 0.25), new("3", 0.25)]),
        ];

        var answers = Success(DecisionMapper.ToMinosAnswers(upstream, Definition));

        Assert.All(answers, a => Assert.Equal(ProbabilitySource.Model, a.ProbabilitySource));
    }

    [Fact]
    public void TheMinosKeys_AreReadBack_OverTheAssumptions()
    {
        var properties = Properties(("minos.chosenLevel", 3), ("minos.confidence", 0.42), ("minos.probabilitySource", "logprobs"));
        var score = new ScoreDecisionAnswer("priority", 1.65, [new("0", 0.1), new("1", 0.35), new("2", 0.35), new("3", 0.2)]) { AdditionalProperties = properties };
        var choice = new ChoiceDecisionAnswer("team", "tech", [new("billing", 0.6), new("tech", 0.3), new("sales", 0.1)]) { AdditionalProperties = Properties(("minos.confidence", 0.9), ("minos.probabilitySource", "verbalized")) };
        var noul = new BinaryDecisionAnswer("urgent", 0.5) { AdditionalProperties = Properties(("minos.probabilitySource", "verbalized")) };

        var answers = Success(DecisionMapper.ToMinosAnswers([noul, choice, score], Definition));

        Assert.Equal(ProbabilitySource.Verbalized, answers[0].ProbabilitySource);
        Assert.Equal((1, 0.9, ProbabilitySource.Verbalized), (answers[1].ChosenIndex, answers[1].Confidence, answers[1].ProbabilitySource));
        Assert.Equal((3, 0.42, ProbabilitySource.Logprobs), (answers[2].ChosenIndex, answers[2].Confidence, answers[2].ProbabilitySource));
    }

    [Fact]
    public void TheMinosKeys_AreReadBack_AsJsonValues_AfterUpstreamSerialization()
    {
        // Level 2 and confidence 0.61 differ from the assumptions, level 1 and 0.35, so only the keys can produce them.
        var minos = QuestionAnswer.Score(2, 1.65, 0.61, [0.1, 0.35, 0.35, 0.2], ProbabilitySource.Logprobs);
        var questions = Success(DecisionMapper.ToUpstreamQuestions(Definition, Provider));
        var sent = DecisionMapper.ToUpstreamAnswer(Keyed(minos, questions[2].Id), questions[2]);

        var typeInfo = TypeInfoHelper.GetTypeInfo<DecisionAnswer>(AIJsonUtilities.DefaultOptions);
        var json = JsonSerializer.Serialize(sent, typeInfo);
        var received = Assert.IsType<ScoreDecisionAnswer>(JsonSerializer.Deserialize(json, typeInfo));

        var properties = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(received.AdditionalProperties);
        Assert.All(properties.Values, value => Assert.IsType<JsonElement>(value));

        var answer = Success(DecisionMapper.ToMinosAnswer(received, Definition.Questions[2]));

        Assert.Equal((2, 0.61, ProbabilitySource.Logprobs), (answer.ChosenIndex, answer.Confidence, answer.ProbabilitySource));
    }

    [Fact]
    public void OtherProperties_AndTheRawRepresentation_AreDropped()
    {
        var upstream = new BinaryDecisionAnswer("urgent", 0.5) { RawRepresentation = new object(), AdditionalProperties = Properties(("vendor.trace", "x")) };

        var answer = Success(DecisionMapper.ToMinosAnswer(upstream, Definition.Questions[0]));

        Assert.Equal((0.5, ProbabilitySource.Model), (answer.Probability, answer.ProbabilitySource));
    }

    [Theory]
    [InlineData("minos.chosenLevel", "4")]
    [InlineData("minos.chosenLevel", "-1")]
    [InlineData("minos.chosenLevel", "1.5")]
    [InlineData("minos.chosenLevel", "\"two\"")]
    [InlineData("minos.confidence", "1.01")]
    [InlineData("minos.confidence", "1e400")]
    [InlineData("minos.confidence", "\"high\"")]
    [InlineData("minos.probabilitySource", "\"guessed\"")]
    [InlineData("minos.probabilitySource", "1")]
    public void AMalformedMinosKey_IsAnInvalidResponse_WithoutItsValueInTheMessage(string key, string json)
    {
        var properties = Properties((key, JsonSerializer.Deserialize<JsonElement>(json)));
        var score = new ScoreDecisionAnswer("priority", 1.65, [new("0", 0.1), new("1", 0.35), new("2", 0.35), new("3", 0.2)]) { AdditionalProperties = properties };

        var result = DecisionMapper.ToMinosAnswer(score, Definition.Questions[2]);

        Assert.True(result.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, result.Error.Kind);
        Assert.Contains(key, result.Error.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(json.Trim('"'), result.Error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("minos.chosenLevel")]
    [InlineData("minos.confidence")]
    [InlineData("minos.probabilitySource")]
    public void APresentButNullMinosKey_IsAnInvalidResponse(string key)
    {
        var score = new ScoreDecisionAnswer("priority", 1.65, [new("0", 0.1), new("1", 0.35), new("2", 0.35), new("3", 0.2)]) { AdditionalProperties = Properties((key, null)) };

        var result = DecisionMapper.ToMinosAnswer(score, Definition.Questions[2]);

        Assert.True(result.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, result.Error.Kind);
        Assert.Contains(key, result.Error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnAnswerThatDoesNotMatchItsQuestion_IsAnInvalidResponse()
    {
        var wrongKind = DecisionMapper.ToMinosAnswer(new BinaryDecisionAnswer("team", 0.5), Definition.Questions[1]);
        var wrongId = DecisionMapper.ToMinosAnswer(new BinaryDecisionAnswer("other", 0.5), Definition.Questions[0]);
        var unknownOption = DecisionMapper.ToMinosAnswer(
            new ChoiceDecisionAnswer("team", "tech", [new("tech", 0.6), new("billing", 0.3), new("support", 0.1)]), Definition.Questions[1]);
        var partial = DecisionMapper.ToMinosAnswer(
            new ChoiceDecisionAnswer("team", "tech", [new("tech", 0.6), new("billing", 0.3)]), Definition.Questions[1]);
        var wrongCount = DecisionMapper.ToMinosAnswers([new BinaryDecisionAnswer("urgent", 0.5)], Definition);
        var notSelectable = DecisionMapper.ToMinosAnswer(
            new ChoiceDecisionAnswer("team", "nobody", [new("billing", 0.6), new("tech", 0.3), new("sales", 0.1)]), Definition.Questions[1]);
        var duplicate = DecisionMapper.ToMinosAnswers(
            [new BinaryDecisionAnswer("urgent", 0.5), new BinaryDecisionAnswer("urgent", 0.5), new BinaryDecisionAnswer("team", 0.5)], Definition);

        Assert.True(wrongKind.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, wrongKind.Error.Kind);
        Assert.True(wrongId.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, wrongId.Error.Kind);
        Assert.True(unknownOption.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, unknownOption.Error.Kind);
        Assert.True(partial.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, partial.Error.Kind);
        Assert.True(wrongCount.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, wrongCount.Error.Kind);
        Assert.True(notSelectable.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, notSelectable.Error.Kind);
        Assert.True(duplicate.IsFailure);
        Assert.Equal(DecisionErrorKind.InvalidResponse, duplicate.Error.Kind);
    }

    [Fact]
    public void Probabilities_ArePairedWithOptionsAndLevelsById_InAnyOrder()
    {
        var choice = Success(DecisionMapper.ToMinosAnswer(
            new ChoiceDecisionAnswer("team", "tech", [new("tech", 0.6), new("sales", 0.1), new("billing", 0.3)]), Definition.Questions[1]));
        var score = Success(DecisionMapper.ToMinosAnswer(
            new ScoreDecisionAnswer("priority", 2.5, [new("3", 0.6), new("1", 0.1), new("0", 0), new("2", 0.3)]), Definition.Questions[2]));

        Assert.Equal([0.3, 0.6, 0.1], choice.Probabilities.ToArray());
        Assert.Equal(1, choice.ChosenIndex);
        Assert.Equal([0, 0.1, 0.3, 0.6], score.Probabilities.ToArray());
        Assert.Equal(3, score.ChosenIndex);
    }

    [Fact]
    public void Answers_ArePairedWithQuestionsById_InAnyOrder()
    {
        DecisionAnswer[] upstream =
        [
            new ScoreDecisionAnswer("priority", 2.5, [new("0", 0), new("1", 0.1), new("2", 0.3), new("3", 0.6)]),
            new BinaryDecisionAnswer("urgent", 0.8),
            new ChoiceDecisionAnswer("team", "sales", [new("billing", 0.1), new("tech", 0.1), new("sales", 0.8)]),
        ];

        var answers = Success(DecisionMapper.ToMinosAnswers(upstream, Definition));

        Assert.Equal([QuestionKind.Noul, QuestionKind.Choice, QuestionKind.Score], answers.Select(a => a.Kind));
        Assert.Equal(0.8, answers[0].Probability);
    }

    [Fact]
    public void UnansweredAnswers_AreARefusal_NamingEachUnansweredQuestionInQuestionOrder()
    {
        DecisionAnswer[] upstream =
        [
            new UnansweredDecisionAnswer("priority", DecisionKind.Score) { Reason = DecisionUnansweredReason.Refusal },
            new BinaryDecisionAnswer("urgent", 0.8),
            new UnansweredDecisionAnswer("team", DecisionKind.Choice),
        ];

        var result = DecisionMapper.ToMinosAnswers(upstream, Definition);

        Assert.True(result.IsFailure);
        Assert.Equal(DecisionErrorKind.Refused, result.Error.Kind);
        Assert.Equal("The model did not answer: team, priority.", result.Error.Message);
        Assert.Equal([("refusal", "team"), ("refusal", "priority")], result.Error.Failures.Select(f => (f.Rule, f.QuestionKey)));
    }

    [Fact]
    public void ToMinosAnswers_BuildAMinosResponse_OnTheGivenDefinition()
    {
        DecisionAnswer[] upstream =
        [
            new BinaryDecisionAnswer("urgent", 0.8),
            new ChoiceDecisionAnswer("team", "sales", [new("billing", 0.1), new("tech", 0.1), new("sales", 0.8)]),
            new ScoreDecisionAnswer("priority", 2.5, [new("0", 0), new("1", 0.1), new("2", 0.3), new("3", 0.6)]),
        ];

        var response = new MinosResponse(Definition, Success(DecisionMapper.ToMinosAnswers(upstream, Definition)));

        Assert.Equal(3, response.Answers.Count);
        Assert.Equal(2, response.Answers[1].ChosenIndex);
        Assert.Equal(3, response.Answers[2].ChosenIndex);
    }

    // ---- Both ways ----

    [Fact]
    public void MinosAnswers_ComeBackTheSame_AfterARoundTripThroughUpstream()
    {
        var questions = Success(DecisionMapper.ToUpstreamQuestions(Definition, Provider));
        QuestionAnswer[] minos =
        [
            QuestionAnswer.Noul(0.37, ProbabilitySource.Verbalized),
            QuestionAnswer.Choice(1, 0.4, [0.5, 0.3, 0.2], ProbabilitySource.Logprobs),

            // Chosen level 2 is not the most probable, and the confidence is not its probability: both survive.
            QuestionAnswer.Score(2, 2.97, 0.8, [0, 0, 0.02, 0.98], ProbabilitySource.Model),
        ];

        var upstream = new DecisionAnswer[minos.Length];
        for (var i = 0; i < minos.Length; i++)
        {
            upstream[i] = DecisionMapper.ToUpstreamAnswer(Keyed(minos[i], questions[i].Id), questions[i]);
        }

        var back = Success(DecisionMapper.ToMinosAnswers(upstream, Definition));

        for (var i = 0; i < minos.Length; i++)
        {
            Assert.Equal(
                (minos[i].Kind, minos[i].ChosenIndex, minos[i].Probability, minos[i].Expected, minos[i].Confidence, minos[i].ProbabilitySource),
                (back[i].Kind, back[i].ChosenIndex, back[i].Probability, back[i].Expected, back[i].Confidence, back[i].ProbabilitySource));
            Assert.Equal(minos[i].Probabilities.ToArray(), back[i].Probabilities.ToArray());
        }
    }

    [Fact]
    public void TheKeys_AreTheOnesThePageDefines()
    {
        Assert.Equal(
            ("minos.chosenLevel", "minos.confidence", "minos.probabilitySource"),
            (MinosPropertyKeys.ChosenLevel, MinosPropertyKeys.Confidence, MinosPropertyKeys.ProbabilitySource));
        Assert.Equal(
            ("minos.responseId", "minos.upstreamProvider", "minos.path", "minos.cost", "minos.isCached"),
            (MinosPropertyKeys.ResponseId, MinosPropertyKeys.UpstreamProvider, MinosPropertyKeys.Path, MinosPropertyKeys.Cost, MinosPropertyKeys.IsCached));
    }

    private static AdditionalPropertiesDictionary Properties(params (string Key, object? Value)[] entries)
        => new(entries.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal));

    private static MinosDecisionException AssertInvalid(Func<object> act)
    {
        var exception = Assert.Throws<MinosDecisionException>(act);
        Assert.Equal(DecisionErrorKind.InvalidResponse, exception.Error?.Kind);
        return exception;
    }

    private static T Success<T>(ZeroAlloc.Results.Result<T, DecisionError> result)
    {
        Assert.True(result.IsSuccess, result.IsFailure ? result.Error.ToString() : null);
        return result.Value;
    }
}
