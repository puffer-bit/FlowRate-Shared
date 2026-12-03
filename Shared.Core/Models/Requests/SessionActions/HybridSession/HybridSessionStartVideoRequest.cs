using System.ComponentModel.DataAnnotations;
using Shared.Models.DataTransferObjects;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Models.Media;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>Starts the camera of the sender, offered as <see cref="HybridSessionStartVoiceRequest"/> is.</summary>
public record HybridSessionStartVideoRequest(
    [property: EntityId] int SessionId,
    [property: Required] OutboundOffer Offer) : HybridSessionRequest
{
    public HybridSessionStartVideoResponse ToResponse(Outbound outbound)
        => new (RequestId, outbound);
}
