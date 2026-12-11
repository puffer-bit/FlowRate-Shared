namespace Shared.Models.Media;

/// <summary>
/// The H.264 profile of a video stream. Added in protocol 4.1: older senders fill nothing, which reads as
/// <see cref="ConstrainedBaseline"/>, the only profile they send. A viewer that cannot decode the profile
/// of a stream does not watch it.
/// </summary>
public enum H264Profile
{
    /// <summary>Constrained Baseline (profile-level-id 42e0xx), what every H.264 decoder takes.</summary>
    ConstrainedBaseline = 0,

    /// <summary>High (profile-level-id 6400xx): CABAC and 8x8 transforms; openh264 cannot decode it.</summary>
    High = 1
}
