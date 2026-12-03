using System.ComponentModel.DataAnnotations;
using Shared.Models.DataTransferObjects;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Models.Media;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// Starts the voice of the sender. The client offers the stream first, see <see cref="OutboundOffer"/>, and
/// applies the answer of the SFU once the response tells it what the SFU took.
/// </summary>
public record HybridSessionStartVoiceRequest(
    [property: EntityId] int SessionId,
    [property: Required] OutboundOffer Offer) : HybridSessionRequest
{
    public HybridSessionStartVoiceResponse ToResponse(Outbound outbound)
        => new (RequestId, outbound);
}
