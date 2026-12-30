using Shared.Models.DataTransferObjects;
using Shared.Models.Media;

namespace Shared.Models.Responses.SessionActions.HybridSession;

/// <summary>The session as it is now, sent before any later change of it (protocol 4.4).</summary>
/// <param name="Peers">Everyone in the session.</param>
/// <param name="Inbounds">The streams the SFU has for the client; one it does not know yet waits to be resumed.</param>
/// <param name="Outbounds">The streams of the client the SFU takes.</param>
public record HybridSessionResumeResponse(
    Guid RequestId,
    Dictionary<int, PeerDTO> Peers,
    List<Inbound> Inbounds,
    List<Outbound> Outbounds)
    : HybridSessionResponse(RequestId);
