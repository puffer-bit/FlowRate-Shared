using Shared.Models.DataTransferObjects.ChatSession.Messages;
using Shared.Models.Responses.SessionActions.ChatSession;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.ChatSession;

/// <summary>
/// Sends a copy of a message, with its files, to <see cref="ChatId"/>. The sender must see the message and be able
/// to write to the chat. Servers with the feature <c>message-forwarding</c> take it.
/// </summary>
/// <param name="ChatId">The chat the copy goes to.</param>
/// <param name="SourceChatId">The chat of the message; the same one is fine.</param>
public record ForwardMessageRequest(
    [property: EntityId] int ChatId,
    [property: EntityId] int SourceChatId,
    [property: EntityId] int MessageId
) : ChatSessionRequest
{
    /// <summary>As in <c>NewChatMessageModel.ClientMessageId</c>: a repeat of it stores nothing.</summary>
    [NotEmptyGuid]
    public Guid? ClientMessageId { get; init; }

    public ForwardMessageResponse ToResponse(ChatMessageDTO? message = null)
        => new(RequestId) { Message = message };
}
