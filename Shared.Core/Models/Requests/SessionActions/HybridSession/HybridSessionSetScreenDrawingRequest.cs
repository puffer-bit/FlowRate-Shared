using Shared.Models.Responses.SessionActions.HybridSession;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// Lets the viewers draw on the screen the sender shares, or stops them (protocol 4.9, where the server has
/// <see cref="Shared.Protocol.ServerFeatures.ScreenDrawing"/>). Always the whole state: it replaces what was sent
/// before. The server forgets it when the share stops, so it is sent after each start of a share.
/// </summary>
/// <param name="ForbiddenUserIds">Who may not draw even while the others may; null for nobody.</param>
public record HybridSessionSetScreenDrawingRequest(
    [property: EntityId] int SessionId,
    bool IsAllowed,
    [property: ItemCount(Limits.ScreenDrawingForbiddenMaxCount)] List<int>? ForbiddenUserIds = null) : HybridSessionRequest
{
    public HybridSessionSetScreenDrawingResponse ToResponse()
        => new(RequestId, IsAllowed);
}
