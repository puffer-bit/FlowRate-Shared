using Shared.Models.Media;
using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// Starts or stops receiving a picture of <paramref name="SharerUserId"/>: the screen share with its sound, or the
/// camera (protocol 4.2, where the server has <see cref="Shared.Protocol.ServerFeatures.CameraOnDemand"/>).
/// One no longer watched is paused, so it comes back in the same inbound.
/// </summary>
/// <param name="Source">The screen, which is all older servers know of, or the camera.</param>
public record HybridSessionSetScreenShareWatchRequest(
    [property: EntityId] int SessionId,
    [property: EntityId] int SharerUserId,
    bool IsWatching,
    [property: DefinedEnum] MediaSourceType Source = MediaSourceType.Screen) : HybridSessionRequest
{
    public HybridSessionSetScreenShareWatchResponse ToResponse(Inbound? inbound = null,
        Inbound? audioInbound = null)
        => new (RequestId, SharerUserId, IsWatching, inbound, audioInbound);
}
