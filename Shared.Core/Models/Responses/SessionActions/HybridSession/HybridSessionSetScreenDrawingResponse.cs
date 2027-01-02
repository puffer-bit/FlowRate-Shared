namespace Shared.Models.Responses.SessionActions.HybridSession;

public record HybridSessionSetScreenDrawingResponse(
    Guid RequestId,
    bool IsAllowed) : HybridSessionResponse(RequestId);
