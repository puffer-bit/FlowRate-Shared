using System.ComponentModel.DataAnnotations;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Models.Media.Transport;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

public record HybridSessionJoinRequest(
    [property: EntityId] int SessionId
) : HybridSessionRequest
{
    /// <summary>
    /// Identifies the DTLS context of the client. The SFU reuses an existing transport while
    /// this value stays the same and recreates it once the client has rebuilt its own side.
    /// </summary>
    [StringLength(Limits.ClientEpochMaxLength), GuidString]
    public string? ClientEpoch { get; init; }

    /// <summary>
    /// The client asks for each camera it wants (protocol 4.2), with
    /// <see cref="HybridSessionSetScreenShareWatchRequest"/>; without it, as from older clients, every camera is sent
    /// to it at once. Lasts until the next join.
    /// </summary>
    public bool IsCameraOnDemand { get; init; }

    public HybridSessionJoinResponse ToResponse(TransportData? transportData = null)
        => new(RequestId, transportData);
}
