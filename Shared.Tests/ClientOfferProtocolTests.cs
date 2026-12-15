using System.Text.Json;
using Shared.Enums.WebRTC;
using Shared.Models;
using Shared.Models.Media;
using Shared.Models.Requests.SessionActions.HybridSession;
using Shared.Serialization;
using Shared.Validation;
using Xunit;

namespace Shared.Tests;

public sealed class ClientOfferProtocolTests
{
    private static OutboundOffer Offer(string mid = "1") => new()
    {
        Mid = mid,
        SSRC = 1234,
        RtxSSRC = 5678,
        Codecs =
        [
            new OfferedCodec { MimeType = "video/VP8", PayloadType = 96, ClockRate = 90000, RtxPayloadType = 97 },
            new OfferedCodec
            {
                MimeType = "video/H264", PayloadType = 109, ClockRate = 90000,
                FormatParameters = "level-asymmetry-allowed=1;packetization-mode=1;profile-level-id=42e01f"
            }
        ],
        HeaderExtensions = [new RtpHeaderExtension { Uri = "http://www.ietf.org/id/draft-holmer-rmcat-transport-wide-cc-extensions-01", Id = 3 }]
    };

    [Fact]
    public void ScreenShareRequestRoundTripsWithBothOffers()
    {
        BaseMessage request = new HybridSessionStartScreenShareRequest(7, Offer(), Offer("2") with
        {
            RtxSSRC = 0,
            Codecs = [new OfferedCodec { MimeType = "audio/opus", PayloadType = 111, ClockRate = 48000, Channels = 2 }]
        });

        var json = JsonSerializer.Serialize(request, ProtocolJsonContext.Default.BaseMessage);
        var decoded = Assert.IsType<HybridSessionStartScreenShareRequest>(
            JsonSerializer.Deserialize(json, ProtocolJsonContext.Default.BaseMessage));

        Assert.Equal("1", decoded.Offer.Mid);
        Assert.Equal(2, decoded.Offer.Codecs.Count);
        Assert.Equal(3, decoded.Offer.HeaderExtensions[0].Id);
        Assert.Equal("audio/opus", decoded.AudioOffer!.Codecs[0].MimeType);
        Assert.Empty(decoded.Offer.Rids);
    }

    [Fact]
    public void StreamSettingsRoundTripAndAreValidated()
    {
        var offer = Offer() with { Settings = new OutboundStreamSettings { VideoCodec = WebRTCVideoCodecs.AV1, IsRtxEnabled = false } };
        BaseMessage request = new HybridSessionStartVideoRequest(7, offer);

        var json = JsonSerializer.Serialize(request, ProtocolJsonContext.Default.BaseMessage);
        var decoded = Assert.IsType<HybridSessionStartVideoRequest>(
            JsonSerializer.Deserialize(json, ProtocolJsonContext.Default.BaseMessage));

        Assert.Equal(offer.Settings, decoded.Offer.Settings);
        Assert.True(MessageValidator.TryValidate(request, out _));
        Assert.False(MessageValidator.TryValidate(new HybridSessionStartVideoRequest(7,
            offer with { Settings = new OutboundStreamSettings { VideoCodec = WebRTCVideoCodecs.H265 } }), out _));
        Assert.False(MessageValidator.TryValidate(new HybridSessionStartVideoRequest(7,
            offer with { Settings = new OutboundStreamSettings { KeyFrameRequestDelayMs = 10_001 } }), out _));
    }

    [Fact]
    public void AWatchRequestOfAnOlderClientIsOfTheScreen()
    {
        const string json = """{"$type":"HybridSessionSetScreenShareWatchRequest","SessionId":7,"SharerUserId":2,"IsWatching":true}""";
        var decoded = Assert.IsType<HybridSessionSetScreenShareWatchRequest>(
            JsonSerializer.Deserialize(json, ProtocolJsonContext.Default.BaseMessage));

        Assert.Equal(MediaSourceType.Screen, decoded.Source);
    }

    [Fact]
    public void OfferIsValidated()
    {
        Assert.True(MessageValidator.TryValidate(new HybridSessionStartVoiceRequest(7, Offer()), out _));
        Assert.False(MessageValidator.TryValidate(new HybridSessionStartVoiceRequest(7, Offer() with { Codecs = [] }), out _));
        Assert.False(MessageValidator.TryValidate(new HybridSessionStartVoiceRequest(7, Offer() with { Mid = "" }), out _));
        Assert.False(MessageValidator.TryValidate(new HybridSessionStartVoiceRequest(7, Offer() with
        {
            Codecs = [new OfferedCodec { MimeType = "audio/opus", PayloadType = 200, ClockRate = 48000 }]
        }), out _));
        Assert.False(MessageValidator.TryValidate(new HybridSessionStartVideoRequest(7, Offer() with
        {
            HeaderExtensions = [new RtpHeaderExtension { Uri = "urn:x", Id = 0 }]
        }), out _));
    }
}
