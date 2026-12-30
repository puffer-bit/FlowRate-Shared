using System.ComponentModel.DataAnnotations;
using Shared.Models.DataTransferObjects;
using Shared.Models.Media;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// The client is back after losing the connection to the server and takes its place in the session again, with the
/// media that went on meanwhile (protocol 4.4). Any error, such as ErrorCode.Conflict when the place is gone, means an
/// ordinary <see cref="HybridSessionJoinRequest"/>. Asking again is harmless.
/// </summary>
public record HybridSessionResumeRequest(
    [property: EntityId] int SessionId
) : HybridSessionRequest
{
    /// <summary>The value of the join the client returns to.</summary>
    [Required, StringLength(Limits.ClientEpochMaxLength), GuidString]
    public string? ClientEpoch { get; init; }

    public HybridSessionResumeResponse ToResponse(Dictionary<int, PeerDTO> peers, List<Inbound> inbounds,
        List<Outbound> outbounds) => new(RequestId, peers, inbounds, outbounds);
}
