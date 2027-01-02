namespace Shared.Protocol;

/// <summary>
/// Names of what a server can do beyond protocol 4, sent in CoordinatorSessionDTO.Features. A feature added
/// without a new protocol version gets a name here; a name is never reused or removed.
/// </summary>
public static class ServerFeatures
{
    /// <summary>Every feature this build of Shared knows of; the server sends those it serves.</summary>
    public static IReadOnlyList<string> All { get; } = [H264High, StreamSettings, CameraOnDemand, AccountDeletion,
        UserRelations, MessageForwarding, Reports, ScreenDrawing, DeviceInvite];

    /// <summary>
    /// The SFU takes H.264 High streams next to Constrained Baseline and fills Outbound/Inbound.Profile
    /// (protocol 4.1). Without it a client offers Constrained Baseline only.
    /// </summary>
    public const string H264High = "h264-high";

    /// <summary>
    /// The server sends a stream by OutboundOffer.Settings rather than by the settings of the session, and tells
    /// of each picture how it is sent (protocol 4.2).
    /// </summary>
    public const string StreamSettings = "stream-settings";

    /// <summary>
    /// A client that joins with IsCameraOnDemand receives only the cameras it asks for (protocol 4.2).
    /// </summary>
    public const string CameraOnDemand = "camera-on-demand";

    /// <summary>Users delete their own account with UserDeleteAccountRequest (protocol 4.5).</summary>
    public const string AccountDeletion = "account-deletion";

    /// <summary>The server keeps the contacts and the blocked users of each user (protocol 4.6).</summary>
    public const string UserRelations = "user-relations";

    /// <summary>Messages are forwarded to other chats with ForwardMessageRequest (protocol 4.7).</summary>
    public const string MessageForwarding = "message-forwarding";

    /// <summary>Users report messages and each other to the moderators of the server (protocol 4.8).</summary>
    public const string Reports = "reports";

    /// <summary>
    /// The viewers of a shared screen draw on it when who shares lets them: HybridSessionSetScreenDrawingRequest and
    /// HybridSessionDrawRequest (protocol 4.9).
    /// </summary>
    public const string ScreenDrawing = "screen-drawing";

    /// <summary>A device of an account shows a code that a new device scans: DeviceInviteRequest (protocol 4.10).</summary>
    public const string DeviceInvite = "device-invite";
}
