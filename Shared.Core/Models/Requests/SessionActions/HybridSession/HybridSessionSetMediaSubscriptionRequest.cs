using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// Whether the sender receives the voices and the cameras of the others in the session. A person receives them
/// from joining on, a bot only after asking: the tracks it asks for come as
/// <see cref="Notifications.SessionInfo.HybridSessionPeerMediaChangedNotification"/> with their inbound, and those
/// it gives up stop at once, without a notification (the client drops them itself). Screen shares are watched
/// apart, with <see cref="HybridSessionSetScreenShareWatchRequest"/>.
/// </summary>
public record HybridSessionSetMediaSubscriptionRequest(
    [property: EntityId] int SessionId,
    bool Voices,
    bool Cameras) : HybridSessionRequest
{
    public HybridSessionSetMediaSubscriptionResponse ToResponse()
        => new(RequestId, Voices, Cameras);
}
