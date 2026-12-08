using System.Diagnostics.CodeAnalysis;

namespace Minos.Extensions.AI.Decisions;

/// <summary>
/// The exception <see cref="MinosDecisionClient"/> throws for a Minos <see cref="DecisionError"/>, so an upstream caller
/// can read the error's kind, status code, retry delay and request id. <see cref="UpstreamDecisionClient"/> turns it back
/// into the same error, so a Minos client wrapped both ways keeps its errors.
/// </summary>
/// <remarks>
/// Upstream defines no decision exception type: a provider's exceptions propagate as they are. The message is the
/// error's message, and the inner exception is the error's own <see cref="DecisionError.Exception"/>.
/// </remarks>
[Experimental("MEAI001")]
public sealed class MinosDecisionException : Exception
{
    /// <summary>Creates the exception with a default message and no error.</summary>
    public MinosDecisionException()
    {
    }

    /// <summary>Creates the exception with a message and no error.</summary>
    /// <param name="message">The message.</param>
    public MinosDecisionException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with a message, the exception that caused it, and no error.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The exception that caused it, or <see langword="null"/>.</param>
    public MinosDecisionException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Creates the exception for a Minos error, with the error's message and its exception as the inner exception.</summary>
    /// <param name="error">The Minos error.</param>
    /// <exception cref="ArgumentNullException"><paramref name="error"/> is <see langword="null"/>.</exception>
    public MinosDecisionException(DecisionError error)
        : base(MessageOf(error), error.Exception)
    {
        Error = error;
    }

    /// <summary>
    /// Gets the Minos error. It is never <see langword="null"/> when <see cref="MinosDecisionClient"/> throws the
    /// exception; it is <see langword="null"/> only when other code makes the exception with a constructor that takes no
    /// error.
    /// </summary>
    public DecisionError? Error { get; }

    // Runs before the base constructor reads error.Exception, so a null error throws ArgumentNullException.
    private static string MessageOf(DecisionError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return error.Message;
    }
}
