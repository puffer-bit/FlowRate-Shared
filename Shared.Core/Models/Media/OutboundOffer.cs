using System.ComponentModel.DataAnnotations;
using Shared.Validation;

namespace Shared.Models.Media;

/// <summary>
/// A stream a client offers to send, read from its own offer: the client sends first, so the SSRCs, the
/// payload types and the ids of the header extensions are those of its WebRTC engine, and the SFU takes
/// them as they are. The server picks the codec out of <see cref="Codecs"/> by its <see cref="Settings"/>
/// or the media settings of the session, and answers with the <see cref="Outbound"/> it created.
/// </summary>
public record OutboundOffer
{
    /// <summary>The mid of the section the stream goes out in.</summary>
    [Required, StringLength(Limits.MidMaxLength), NoControlCharacters]
    public required string Mid { get; init; }

    /// <summary>The SSRC of the stream; 0 only when it is sent in <see cref="Rids"/> layers.</summary>
    public required uint SSRC { get; init; }

    /// <summary>The SSRC lost packets are resent on (RFC 4588), 0 when the client offers none.</summary>
    public uint RtxSSRC { get; init; }

    /// <summary>The codecs the client can send the stream with, as many as it offers.</summary>
    [Required, ItemCount(1, Limits.OfferedCodecsMaxCount)]
    public required List<OfferedCodec> Codecs { get; init; }

    /// <summary>The header extensions the client offers in the section, by the id it sends them under.</summary>
    [ItemCount(0, Limits.OfferedHeaderExtensionsMaxCount)]
    public List<RtpHeaderExtension> HeaderExtensions { get; init; } = [];

    /// <summary>
    /// The names of the simulcast layers the stream is sent in, from the best; empty for a single stream
    /// known by <see cref="SSRC"/>. Reserved: servers of protocol 4 take a single stream only and refuse
    /// layers with <c>ErrorCode.UnsupportedMedia</c>.
    /// </summary>
    [ItemCount(0, Limits.RidsMaxCount)]
    public List<string> Rids { get; init; } = [];

    /// <summary>
    /// The H.264 profile the client encodes the stream in (protocol 4.1). Its WebRTC engine offers every
    /// common profile whatever it encodes, so the server takes High only when this asks for it; older
    /// clients leave it at <see cref="H264Profile.ConstrainedBaseline"/>.
    /// </summary>
    [DefinedEnum]
    public H264Profile H264Profile { get; init; }

    /// <summary>
    /// The scalability mode the client can encode the stream in (W3C webrtc-svc), like L1T3 for three
    /// temporal layers, so a viewer can take a lower frame rate; empty for a single layer. A server that
    /// does not forward layers answers with an empty <see cref="Outbound.ScalabilityMode"/>, and the client
    /// then sends a single layer.
    /// </summary>
    [StringLength(Limits.ScalabilityModeMaxLength), NoControlCharacters]
    public string ScalabilityMode { get; init; } = "";

    /// <summary>
    /// How the client wants the stream sent (protocol 4.2); null, as from older clients, for the media settings of
    /// the session.
    /// </summary>
    public OutboundStreamSettings? Settings { get; init; }
}

/// <summary>A codec of an offered stream, as its rtpmap and fmtp lines say.</summary>
public record OfferedCodec
{
    /// <summary>audio/opus, video/VP8, video/H264, video/AV1, as type/encoding name.</summary>
    [Required, StringLength(Limits.MimeTypeMaxLength), NoControlCharacters]
    public required string MimeType { get; init; }

    [Range(0, 127)]
    public required int PayloadType { get; init; }

    [Range(1, int.MaxValue)]
    public required int ClockRate { get; init; }

    /// <summary>The channels of an audio codec, 0 for video.</summary>
    [Range(0, 8)]
    public int Channels { get; init; }

    /// <summary>The format parameters as the fmtp line has them, empty for none.</summary>
    [StringLength(Limits.FormatParametersMaxLength), NoControlCharacters]
    public string FormatParameters { get; init; } = "";

    /// <summary>The payload type lost packets of this codec are resent with, 0 for none.</summary>
    [Range(0, 127)]
    public int RtxPayloadType { get; init; }
}

/// <summary>An RTP header extension, by the id it is sent under (RFC 8285).</summary>
public record RtpHeaderExtension
{
    [Required, StringLength(Limits.UrlMaxLength), NoControlCharacters]
    public required string Uri { get; init; }

    [Range(1, 255)]
    public required int Id { get; init; }
}
