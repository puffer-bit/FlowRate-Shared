namespace Shared.Models.Responses.SessionActions.HybridSession;

public record HybridSessionSetMediaSubscriptionResponse(
    Guid RequestId,
    bool Voices,
    bool Cameras) : HybridSessionResponse(RequestId);
