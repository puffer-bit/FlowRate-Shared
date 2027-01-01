using Shared.Models.DataTransferObjects.ChatSession.Messages;

namespace Shared.Models.Responses.SessionActions.ChatSession;

/// <param name="RequestId">The request answered.</param>
public record ForwardMessageResponse(Guid RequestId) : ChatSessionResponse(RequestId)
{
    /// <summary>The stored copy, as the members of the chat get it.</summary>
    public ChatMessageDTO? Message { get; init; }
}
