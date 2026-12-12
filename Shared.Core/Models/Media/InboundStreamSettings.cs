namespace Shared.Models.Media;

/// <summary>
/// How a client wants the streams of the others sent to it (protocol 4.2): given when it joins, it takes the place of
/// the media settings of the session for what it receives.
/// </summary>
public record InboundStreamSettings
{
    /// <summary>The client asks for lost packets of a picture again, so the SFU keeps them to resend.</summary>
    public bool IsVideoNackEnabled { get; init; } = true;

    /// <summary>The same for voices and the sound of screen shares.</summary>
    public bool IsAudioNackEnabled { get; init; }
}
