namespace Shared.Models.Media;

/// <summary>
/// A stream the SFU receives from a client, as it took it from the <see cref="OutboundOffer"/>: the SSRCs,
/// payload types and extension ids are the ones the client offered, the codec and its settings are what the
/// SFU picked. The client answers its offer by it.
/// </summary>
public record Outbound
{
    public required string Id { get; init; }
    public required int UserId { get; init; }
    public required uint SSRC { get; init; }
    public required MediaSourceType SourceType { get; init; }
    public required MediaType MediaType { get; init; }
    public required string MimeType { get; init; }
    public required int PayloadType { get; init; }
    public required int ClockRate { get; init; }
    public int Channels { get; init; }

    /// <summary>
    /// The H.264 profile of the stream (protocol 4.1); <see cref="H264Profile.ConstrainedBaseline"/> for
    /// other codecs and from older servers.
    /// </summary>
    public H264Profile Profile { get; init; }

    /// <summary>
    /// Payload type of the stream the client retransmits lost packets of the track on (RFC 4588), one it
    /// offered, or 0 when the track has none and lost packets are not resent.
    /// </summary>
    public int RtxPayloadType { get; init; }

    /// <summary>SSRC of the retransmission stream, or 0 when the track has none.</summary>
    public uint RtxSSRC { get; init; }

    /// <summary>
    /// The scalability mode the SFU takes the stream in, one the client offered in
    /// <see cref="OutboundOffer.ScalabilityMode"/>; empty for a single layer, which the client then sends.
    /// </summary>
    public string ScalabilityMode { get; init; } = "";

    /// <summary>
    /// Id the SFU reads the transport-wide sequence number of the packets under, and answers with
    /// transport-cc feedback on, as the client offered it; 0 when it gives none.
    /// </summary>
    public int TransportCcExtensionId { get; init; }

    /// <summary>
    /// An Opus track carries a copy of the previous packet in each one, to restore single losses.
    /// </summary>
    public bool IsFecEnabled { get; init; } = true;

    /// <summary>The loss, in percent, the Opus encoder prepares its FEC for.</summary>
    public int FecLossPercent { get; init; } = 10;

    /// <summary>A voice sends next to nothing while silent.</summary>
    public bool IsDtxEnabled { get; init; } = true;
}
