using System.ComponentModel.DataAnnotations;
using Shared.Enums.WebRTC;
using Shared.Models.DataTransferObjects;
using Shared.Validation;

namespace Shared.Models.Media;

/// <summary>
/// How a client wants its own stream sent (protocol 4.2): given with the <see cref="OutboundOffer"/>, it takes the
/// place of the media settings of the session for this stream.
/// </summary>
public record OutboundStreamSettings : IValidatableObject
{
    /// <summary>The codec of a video stream, one of the offered; Undefined leaves the one of the session.</summary>
    [DefinedEnum] public WebRTCVideoCodecs VideoCodec { get; init; }

    /// <summary>The client resends lost packets of a video stream, so the SFU asks for them.</summary>
    public bool IsRtxEnabled { get; init; } = true;

    /// <summary>How long the SFU waits before passing on another keyframe request of a video stream.</summary>
    [Range(Limits.KeyFrameRequestDelayMinMs, Limits.KeyFrameRequestDelayMaxMs)]
    public int KeyFrameRequestDelayMs { get; init; } = 1000;

    /// <summary>An Opus stream carries a copy of the previous packet in each one (in-band FEC).</summary>
    public bool IsFecEnabled { get; init; } = true;

    /// <summary>An Opus stream sends next to nothing while silent.</summary>
    public bool IsDtxEnabled { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (VideoCodec != WebRTCVideoCodecs.Undefined && !HybridMediaSettingsDTO.SupportedVideoCodecs.Contains(VideoCodec))
            yield return new ValidationResult($"{nameof(VideoCodec)} {VideoCodec} is not supported.");
    }
}
