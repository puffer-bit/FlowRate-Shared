using Shared.Enums;
using Shared.Enums.WebRTC;
using Shared.Models.Media;

namespace Shared.Models.DataTransferObjects;

public class PeerDTO
{
    public int UserId { get; init; }
    public bool IsConnected { get; set; }
    public bool IsApproved { get; set; }
    public bool IsRejected { get; set; }
    public bool IsScreenShareActive { get; set; }
    public bool IsScreenAudioActive { get; set; }
    /// <summary>The camera of the peer is on; everyone who sees the session is told, the track goes to its peers.</summary>
    public bool IsVideoShareActive { get; set; }

    /// <summary>The H.264 profile of the screen share, while there is one (protocol 4.1).</summary>
    public H264Profile ScreenShareProfile { get; set; }

    /// <summary>The H.264 profile of the camera, while it is on (protocol 4.1).</summary>
    public H264Profile VideoShareProfile { get; set; }

    /// <summary>How the screen share is sent, while there is one (protocol 4.2); null from older servers.</summary>
    public VideoStreamInfo? ScreenShareStream { get; set; }

    /// <summary>How the camera is sent, while it is on (protocol 4.2); null from older servers.</summary>
    public VideoStreamInfo? VideoShareStream { get; set; }

    /// <summary>
    /// The video codecs the device of the peer decodes (protocol 4.2), as it told on joining; null when not known.
    /// </summary>
    public List<WebRTCVideoCodecs>? DecodedCodecs { get; init; }

    /// <summary>
    /// The peer receives media of the session (a voice, a camera, a watched screen share or its sound), as the server
    /// sends it; clients show it on bots only.
    /// </summary>
    public bool IsListening { get; set; }
    public bool IsMicrophoneMuted { get; set; }
    public bool IsSoundMuted { get; set; }
    public bool IsAfk { get; set; }
    public HybridSessionPeerState State { get; set; }

    /// <summary>
    /// The user lost the connection to the server and the place is kept for them (protocol 4.4); their media may go on.
    /// </summary>
    public bool IsReconnecting { get; set; }
    public string? AfkMessage { get; set; }
    /// <summary>The users whose screen share this peer watches.</summary>
    public List<int> WatchedScreenShares { get; init; } = new();

    public Dictionary<string, Outbound> Outbounds { get; init; } = new();
    public Dictionary<string, Inbound> Inbounds { get; init; } = new();
}
