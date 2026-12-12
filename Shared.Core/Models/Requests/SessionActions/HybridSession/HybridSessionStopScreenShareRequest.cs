using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <param name="IsRestarting">The share starts again at once, in another codec: the viewers keep its place (protocol 4.2).</param>
public record HybridSessionStopScreenShareRequest(
    [property: EntityId] int SessionId, bool IsRestarting = false) : HybridSessionRequest
{
    public HybridSessionStopScreenShareResponse ToResponse()
        => new (RequestId);
}
