namespace Minos.Docs.Tests;

#region ChatClients_NameClash
using Microsoft.Extensions.AI;
using Minos;
using Minos.Extensions.AI;
// Microsoft.Extensions.AI has decision types with the same names as these Minos ones. The aliases pick the Minos types
// for this file; alias only the names the file uses.
using DecisionRequest = Minos.DecisionRequest;
using IDecisionClient = Minos.IDecisionClient;

public static class ChatNameClash
{
    public static IDecisionClient Create(IChatClient chat) => chat.AsDecisionClient();

    public static DecisionRequest Request(QuestionSetDefinition definition, string ticket)
        => new(definition, DecisionContent.FromString(ticket));
}
#endregion
