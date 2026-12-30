using System.ComponentModel.DataAnnotations;
using Shared.Enums.WebRTC;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Models.Media;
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

    /// <summary>
    /// The video codecs the device of the client decodes (protocol 4.2), for those who choose what to send; null, as
    /// from older clients, when it does not tell. Lasts until the next join.
    /// </summary>
    [ItemCount(0, Limits.DecodedCodecsMaxCount)]
    public List<WebRTCVideoCodecs>? DecodedCodecs { get; init; }

    /// <summary>
    /// How the streams of the others are sent to the client (protocol 4.2); null, as from older clients, leaves the
    /// usual. Lasts until the next join.
    /// </summary>
    public InboundStreamSettings? ReceiveSettings { get; init; }

    /// <summary>
    /// The client keeps its media when the connection to the server is lost and returns with
    /// <see cref="HybridSessionResumeRequest"/> (protocol 4.4), so its place is kept for a while; needs
    /// <see cref="ClientEpoch"/>. Lasts until the next join.
    /// </summary>
    public bool IsResumable { get; init; }

    public HybridSessionJoinResponse ToResponse(TransportData? transportData = null)
        => new(RequestId, transportData);
}
