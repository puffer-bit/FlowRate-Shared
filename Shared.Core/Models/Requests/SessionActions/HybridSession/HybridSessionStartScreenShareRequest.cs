using System.ComponentModel.DataAnnotations;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Models.Media;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// Starts the screen share of the sender, offered as <see cref="HybridSessionStartVoiceRequest"/> is, with
/// its sound when <paramref name="AudioOffer"/> is there. Sent again for a running share, it answers with
/// what the share runs with.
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
