using System.ComponentModel.DataAnnotations;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Models.Media;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// Starts the screen share of the sender, offered as <see cref="HybridSessionStartVoiceRequest"/> is, with
/// its sound when <paramref name="AudioOffer"/> is there. Sent again for a running share, it answers with
/// what the share runs with: the picture as it is (its <paramref name="Offer"/> is not read again), and the
/// sound, which is added to a share started without it when <paramref name="AudioOffer"/> is there. Those who
/// watch the share already get its track then, as a <see cref="Notifications.SessionInfo.HybridSessionPeerMediaChangedNotification"/>
/// of the screen with the inbound.
/// </summary>
public record HybridSessionStartScreenShareRequest(
    [property: EntityId] int SessionId,
    [property: Required] OutboundOffer Offer,
    OutboundOffer? AudioOffer = null) : HybridSessionRequest
{
    public HybridSessionStartScreenShareResponse ToResponse(Outbound outbound,
        Outbound? audioOutbound = null)
        => new (RequestId, outbound, audioOutbound);
}
