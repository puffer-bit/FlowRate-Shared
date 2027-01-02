using System.Globalization;

namespace Shared.Protocol;

/// <summary>
/// The version of the wire protocol. The client sends it in a header of the WebSocket upgrade request,
/// before any message, so the check does not depend on the message format it guards.
/// </summary>
public static class ProtocolVersion
{
    /// <summary>
    /// Raised by every change old clients or servers cannot understand: a removed or renamed field,
    /// a changed type or enum number. A new request does not raise it: older servers answer it with
    /// ErrorCode.UnsupportedRequest. Shared.Tests fails on any
    /// change of the message schema until it is looked at.
    /// </summary>
    // 2: a message carries files (NewChatMessageModel.Files is a list of NewChatFileModel);
    //    sessions carry permission overrides; ChangeSessionPermissionsRequest; STUN/TURN fields removed;
    //    coordinator settings carry upload and rate limits; HybridSessionSetAfkRequest, HybridSessionPokeRequest
    //    and the PokeMembers permission; the User* security requests (password, one-time codes and
    //    passkeys of the sender); Outbound.TransportCcExtensionId; the watching screen share notifications
    //    and PeerDTO.WatchedScreenShares
    // 3: device sessions: UserAuthRequest.SessionToken and Device, SessionToken in the auth responses;
    //    UserSessionsRequest, UserSessionRevokeRequest, UserIdentityResetRequest and
    //    CoordinatorUserSessionEndedNotification; a failed request is answered with ErrorResponse and one
    //    ErrorCode instead of a Result in every response (RequestRejectedResponse and the *Result enums
    //    removed, AuthResult keeps Success and SecondStageRequired);
    //    the paired peer notifications (mute/unmute, afk/not afk, pause/resume, start/stop watching,
    //    SFU node connected/disconnected) are one *Changed notification each, with a flag;
    //    WebRtcConnectRequest, UserAuthRequest.IsFIDO2AuthRequested, HybridSessionDTO.IsHostConnected and
    //    the unused media fields of HybridSessionCreateData removed; acronyms upper case (SFU, DTO, DTLS,
    //    FIDO2, MOTD); fields named for what they hold (User, Coordinator, Sessions, Users, TargetUserId,
    //    SharerUserId, TransportData, Candidates, Message) and Send/Edit/DeleteMessage*,
    //    ChangeHybridSessionSettingsResponse; UserAuthResponse.SecondStages instead of ServerMessage, the
    //    second-stage responses carry the user and the token only;
    //    chat: ChatTypingRequest and ChatSessionUserTypingNotification.IsTyping, ChatViewersRequest and
    //    ChatViewersChangedNotification, SetMessageReactionRequest, SetMessagePinnedRequest,
    //    ChatPinnedMessagesRequest, ChatHistoryWindowRequest, ChatTextContentDTO.CommandResult,
    //    ChatMessageDTO.SystemContent; read receipts: ChatReadStateDTO.PeerReadMessageId,
    //    ChatPeerReadNotification, ChatMessageReadersRequest, ChatReactionDTO.ReactedAt; personal chats: ChatSessionDTO.Kind, MemberIds and LastMessage,
    //    ChangeGroupRequest; ChatCallRequest and ChatCallChangedNotification; global bans:
    //    CoordinatorBansRequest, CoordinatorRevokeBanRequest and the ban fields of CoordinatorSetUserStateRequest
    //    (BanInSessionRequest and HybridSessionPeerBannedNotification removed); AV1 in hybrid media settings.
    //    CoordinatorSettingsResponse.DatabaseProvider (read-only, optional); reactions accept Unicode emoji
    //    beyond the default quick choices, without changing their message format.
    //    Moving peers: HybridSessionMovePeerRequest and the MoveMembers permission; HybridSessionPeerMovedOutNotification
    //    carries TargetSessionId, HybridSessionPeerMovedInNotification the Peer and SourceSessionId.
    //    Release preparation: ErrorCode.UnsupportedRequest for requests the server does not know;
    //    LeaveGroupRequest instead of ChangeGroupRequest.Leave; CallNotFound, CallBusy and
    //    CallAnsweredElsewhere for direct calls (TargetIsHost removed); empty GUIDs refused.
    //    Bans: CoordinatorBanRequest instead of the ban fields of CoordinatorSetUserStateRequest, which only
    //    freezes and reinstates; BanNotFound; the BannedIps settings field removed (IP bans are bans).
    //    SenderId is no longer written: the server stamps it on what it receives.
    //    Message discriminators are fixed strings instead of nameof (same values), so a class rename keeps them.
    //    Times are Unix milliseconds (DateTimeOffset in C#) and durations milliseconds instead of ISO strings;
    //    moments are named *At: SentAt, ScheduledAt, ExpiresAt, EditedAt, CreatedAt, FirstLaunchedAt,
    //    LaunchedAt, FirstConnectedAt, LastConnectedAt, LastUsedAt, LastPingAt (no Utc suffixes).
    //    Sessions have no host: HybridSessionDTO.HostId removed, IsHostMustApprove -> IsApprovalRequired;
    //    ChatSessionDTO.AdminUserId and ChangeGroupRequest.OwnerId -> OwnerUserId.
    //    Attachments are one list of ChatFileDTO with derived ChatImageFileDTO/ChatVideoFileDTO (unknown kinds read as
    //    plain files), NewChatFileModel/NewChatImageModel likewise; ChatMessageDTO.Images/Video, ChatContentType and
    //    the legacy video content removed. Removed as unused or duplicated: UsersIds, IsReposted, IsDelivered,
    //    IsDelayed, IsEdited, IsDisposable (the times say it), ChatSessionCreateData.IsEncrypted,
    //    PeerDTO/HybridSessionDTO.IsAudioRequested, PeerDTO.IsNegotiated, ChatSessionHistoryRequest, JoinSessionRequest,
    //    HybridSessionLeaveRequest and SessionType of Leave/Kick/Approve/Reject.
    //    HybridSessionPeerMediaChangedNotification instead of the Started/Stopped share notifications; the unused
    //    Updated/PauseChanged/ScreenShareSoundMuteChanged ones removed.
    //    ServerRestartNotification and ServerRestartCancelledNotification instead of HeartbeatServerClosing/Restarting.
    //    Calls in direct chats and groups: ChatCallRequest/Response/ChangedNotification with per-member
    //    ChatCallParticipantDTO instead of DirectCall*; actions Start, Join, Decline, Leave, Ring; the call lives
    //    while anyone is in it; video and screen sharing allowed in calls.
    //    Pre-releases that announce 3 with an earlier schema, or 4-6, are not supported and will be withdrawn;
    //    the next breaking change after the release of 3 is 4.
    //    ChangeChatSessionSettingsRequest/Response update server chat channel names and descriptions.
    //    DeviceInfoDTO.OsVersion and Architecture (optional); UserDTO.Device (UserDeviceDTO), null for older servers.
    //    Group pictures: SetGroupAvatarRequest/Response and ChatSessionDTO.AvatarUrl instead of the unused
    //    IconPath (also removed from ChatSessionCreateData).
    //    Logging in by device keys: LoginChallengeRequest, LoginRequest with LoginMethodDTO (Device, Register,
    //    Recovery, Username, LoginCode, Legacy), LoginProofRequest, LoginPasskeyRequest and LoginResponse instead of
    //    UserAuthRequest, TwoFactorUserAuthRequest, FIDO2UserAuthRequest and their responses; SecondStageAuthType is
    //    LoginFactor. DeviceLinkStartRequest, DeviceLinkInfoRequest, DeviceLinkApproveRequest and the
    //    DeviceLinkCompleted/Declined notifications; AccountDevicesRequest, AccountDeviceRevokeRequest,
    //    LogoutRequest, AccountDeviceDTO and AccountDeviceEnded/AddedNotification instead of UserSessionsRequest,
    //    UserSessionRevokeRequest, UserSessionDTO and CoordinatorUserSessionEndedNotification;
    //    UserRecoveryKeyResetRequest instead of UserIdentityResetRequest; ErrorCode.DeviceNotFound,
    //    LoginFactorsMissing and DeviceLinkNotFound.
    //    Idle presence: UserStatus.Idle and Sleeping (shown only, refused by CoordinatorSetUserStatusRequest),
    //    IdleLevel and CoordinatorSetIdleRequest/Response.
    //    Bot accounts, added without a new version (older clients see a bot as a user, older servers answer the
    //    requests with UnsupportedRequest): UserKind (User, Bot, DebugBot), UserDTO.Kind and OwnerUserId,
    //    Permission.ManageBots, ErrorCode.BotLimitReached, CoordinatorSettingsDTO.MaxBots
    //    (CoordinatorSettingsUpdateDTO.MaxBots, null keeps it), BotLoginCodeDTO and
    //    CoordinatorBots/CreateBot/BotLoginCode/DeleteBotRequest with their responses.
    //    Sending without waiting, added without a new version (older readers ignore the fields):
    //    NewChatMessageModel.ClientMessageId, ChatMessageDTO.ClientMessageId and SendMessageResponse.Message.
    // 4: the client offers what it sends. HybridSessionStartVoiceRequest, HybridSessionStartVideoRequest and
    //    HybridSessionStartScreenShareRequest carry an OutboundOffer (mid, SSRC, RTX SSRC, the offered codecs
    //    with their payload types, header extensions, and Rids reserved for simulcast) read from the offer of
    //    the client; HybridSessionStartScreenShareRequest.WithAudio is AudioOffer. The SFU creates its
    //    producers with the SSRCs of the client instead of its own, and Outbound echoes the offered payload
    //    types and extension ids. The client answers its offer itself, so no SSRC is rewritten in an SDP.
    //    Freezing for a while, without a new version (one server, its clients updated with it):
    //    CoordinatorFreezeRequest(IsFrozen, ExpiresAt) and CoordinatorFreezeResponse instead of
    //    CoordinatorSetUserStateRequest/Response; UserDTO.FrozenUntil.
    //    Media of bots on request, without a new version (older servers answer the request with
    //    UnsupportedRequest, older clients ignore the field): HybridSessionSetMediaSubscriptionRequest/Response,
    //    PeerDTO.IsListening and HybridSessionPeerListeningChangedNotification.
    // 4.1: H.264 High next to Constrained Baseline: H264Profile, OutboundOffer.H264Profile (what the client
    //    encodes), Outbound.Profile and Inbound.Profile,
    //    HybridSessionPeerMediaChangedNotification.Profile, PeerDTO.ScreenShareProfile and VideoShareProfile, the server
    //    feature h264-high. Older clients read every stream as Constrained Baseline.
    // 4.2: media settings of a stream instead of the session: OutboundOffer.Settings, VideoStreamInfo in
    //    HybridSessionPeerMediaChangedNotification.Stream and PeerDTO.ScreenShareStream and VideoShareStream, the
    //    server feature stream-settings. Cameras on request: HybridSessionJoinRequest.IsCameraOnDemand,
    //    HybridSessionSetScreenShareWatchRequest.Source, the server feature camera-on-demand. Older clients get the
    //    settings of the session and every camera. What the devices decode: HybridSessionJoinRequest.DecodedCodecs and
    //    PeerDTO.DecodedCodecs. How a client receives: HybridSessionJoinRequest.ReceiveSettings. A screen share that only starts again: IsRestarting of
    //    HybridSessionStopScreenShareRequest and HybridSessionPeerMediaChangedNotification.
    // 4.3: the login of protocol 3 is gone: LoginMethodDTO "Legacy" (LegacyLoginDTO) is removed with
    //    Limits.UserIdentityMaxLength and SessionTokenMaxLength; a server answers it with UnsupportedRequest. A login
    //    by a username without an account or without factors asks for a password like any other and fails, so
    //    ErrorCode.LoginFactorsMissing is no longer sent there.
    // 4.5: users delete their own account: UserDeleteAccountRequest/Response, the server feature account-deletion.
    // 4.6: contacts and blocked users, kept by the server: CoordinatorUserRelationsRequest, CoordinatorSetContactRequest,
    //    CoordinatorSetBlockedRequest, CoordinatorUserRelationChangedNotification, ErrorCode.TooManyUserRelations, the
    //    server feature user-relations. A block refuses requests that existed before with InsufficientPermissions.
    // 4.7: forwarding of messages: ForwardMessageRequest/Response, ChatMessageDTO.ForwardedFromUserId,
    //    ErrorCode.StorageFull, the server feature message-forwarding. Older clients see the copy as a message of who
    //    forwarded it; an edit of it is refused with InsufficientPermissions.
    // 4.8: reports to the moderators: Permission.ManageReports, CoordinatorReportMessageRequest, CoordinatorReportUserRequest,
    //    CoordinatorReportsRequest, CoordinatorSetReportClosedRequest, CoordinatorDeleteReportedMessageRequest,
    //    CoordinatorReportChangedNotification, MediaEndpoints.Reports, ErrorCode.ReportNotFound and TooManyReports,
    //    the server feature reports.
    // 4.9: viewers draw on a shared screen: HybridSessionSetScreenDrawingRequest/Response, HybridSessionDrawRequest (not
    //    answered), HybridSessionScreenDrawingChangedNotification, HybridSessionScreenDrawingForbiddenNotification,
    //    HybridSessionDrawnNotification, PeerDTO.IsScreenDrawingAllowed, the server feature screen-drawing. StrokeStyleDTO
    //    is checked and passed on, but clients neither fill nor read it yet.
    // 4.10: a device of the account shows a code for a new one: DeviceInviteRequest/Response, DeviceLinkStartRequest.InviteCode,
    //    DeviceLinkRequestedNotification, the server feature device-invite.
    //
    // Protocol 4 is frozen. What follows keeps it readable both ways, so a change needs no new version:
    // - A new field is optional: no `required`, and a default that means what older senders meant.
    // - A field is never removed, renamed or given another type or meaning; it may stop being filled.
    // - A new enum value is safe only where readers have a default branch, so every switch over a protocol
    //   enum has one; an enum value is never renumbered or reused.
    // - A new polymorphic type reads unknown subtypes (IgnoreUnrecognizedTypeDiscriminators or a fallback);
    //   an unknown subtype inside a known request is answered with ErrorCode.UnsupportedRequest.
    // - A new request is answered by older servers with ErrorCode.UnsupportedRequest; a client that needs to
    //   know beforehand checks CoordinatorSessionDTO.Features.
    // - Permission bits a client does not know are kept, never cleared, when it writes permissions back.
    // - Ids are numbers: Int32 may widen to Int64, as JSON numbers are the same, but never become strings.
    // Each such change raises Minor and is listed above under its 4.x, so the history reads by version.
    public const int Current = 4;

    /// <summary>
    /// The minor version of <see cref="Current"/>: raised by changes older readers still understand. Only for
    /// people and logs; it is not sent and never decides whether a client is served.
    /// </summary>
    public const int Minor = 10;

    /// <summary>The version as people read it, like 4.1.</summary>
    public static string Display => $"{Current}.{Minor}";

    /// <summary>The oldest client version the server still serves.</summary>
    public const int MinSupported = 4;

    /// <summary>
    /// Request header with the client version. The server answers a version it does not serve with
    /// 426 Upgrade Required and both its headers.
    /// </summary>
    public const string Header = "FlowRate-Protocol";

    /// <summary>Response header with <see cref="MinSupported"/> of the server.</summary>
    public const string MinHeader = "FlowRate-Protocol-Min";

    public static string Format(int version) => version.ToString(CultureInfo.InvariantCulture);

    public static bool TryParse(string? value, out int version) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out version) && version > 0;

    /// <summary>Whether the server serves a client that sent this header value; no header is never served.</summary>
    public static bool IsSupported(string? clientHeader) =>
        TryParse(clientHeader, out var version) && version is >= MinSupported and <= Current;
}
