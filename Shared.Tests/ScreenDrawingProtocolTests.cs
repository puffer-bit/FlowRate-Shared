using System.Text.Json;
using Shared.Enums;
using Shared.Models;
using Shared.Models.DataTransferObjects;
using Shared.Models.Notifications.SessionInfo;
using Shared.Models.Requests.SessionActions.HybridSession;
using Shared.Serialization;
using Xunit;

namespace Shared.Tests;

public sealed class ScreenDrawingProtocolTests
{
    private static string Write(BaseMessage message) =>
        JsonSerializer.Serialize(message, ProtocolJsonContext.Default.BaseMessage);

    private static T Read<T>(string json) where T : BaseMessage =>
        Assert.IsType<T>(JsonSerializer.Deserialize(json, ProtocolJsonContext.Default.BaseMessage));

    [Fact]
    public void AUsualLineIsSentWithoutAStyle()
    {
        var json = Write(new HybridSessionDrawRequest(5, 2, 17, [5000, 5000, 0, 5040, 4980, 16]));

        Assert.DoesNotContain("Style", json);
        var request = Read<HybridSessionDrawRequest>(json);
        Assert.Equal([5000, 5000, 0, 5040, 4980, 16], request.Points);
        Assert.Null(request.Style);
    }

    [Fact]
    public void AStyleKeepsAKindThisVersionDoesNotKnow()
    {
        var style = new StrokeStyleDTO { Color = "#4FC3F7", Width = 4, Kind = (StrokeKind)7 };

        var drawn = Read<HybridSessionDrawnNotification>(Write(new HybridSessionDrawnNotification(5, 2, 9, 17, [1, 2, 0], style)));

        Assert.Equal(style, drawn.Style);
    }

    [Fact]
    public void NobodyIsForbiddenUnlessSaid()
    {
        var request = Read<HybridSessionSetScreenDrawingRequest>(
            """{"$type":"HybridSessionSetScreenDrawingRequest","SessionId":5,"IsAllowed":true}""");

        Assert.True(request.IsAllowed);
        Assert.Null(request.ForbiddenUserIds);
    }
}
