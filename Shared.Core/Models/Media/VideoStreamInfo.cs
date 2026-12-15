using Shared.Enums.WebRTC;

namespace Shared.Models.Media;

/// <summary>
/// How a screen share or a camera is sent (protocol 4.2), told with its announcement, so that a viewer knows
/// whether it can decode the stream before it asks to watch. The codec is of the stream, not of the session.
/// </summary>
public record VideoStreamInfo
{
    /// <summary>The codec of the stream; Undefined when not known, then it is the one of the session.</summary>
    public WebRTCVideoCodecs Codec { get; init; }

    /// <summary>The H.264 profile; <see cref="H264Profile.ConstrainedBaseline"/> for other codecs.</summary>
    public H264Profile Profile { get; init; }

    /// <summary>The sender resends lost packets of the stream to the SFU.</summary>
    public bool IsRtxEnabled { get; init; }
}
