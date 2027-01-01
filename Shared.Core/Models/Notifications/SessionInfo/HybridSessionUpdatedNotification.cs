using System.Text.Json.Serialization;
using Shared.Enums;
using Shared.Models.DataTransferObjects;
using Shared.Models.Media;

namespace Shared.Models.Notifications.SessionInfo;

public abstract record HybridSessionUpdatedNotification : Notification;

public record HybridSessionStateChangedNotification(int SessionId, HybridSessionNodeState State)
    : HybridSessionUpdatedNotification;

public record HybridSessionSFUNodeChangedNotification(int SessionId)
    : HybridSessionUpdatedNotification;

public record HybridSessionSFUNodeConnectionChangedNotification(int SessionId, bool IsConnected)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerStateChangedNotification(int SessionId, int UserId, HybridSessionPeerState State)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerJoinedNotification(int SessionId, PeerDTO Peer)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerLeftNotification(int SessionId, int UserId)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerKickedNotification(int SessionId, int UserId, int? InitiatorUserId = null, string? Reason = null)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerIdleKickedNotification(int SessionId, int UserId)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerApprovedNotification(int SessionId, int UserId, int InitiatorUserId)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerRejectedNotification(int SessionId, int UserId, int? InitiatorUserId = null, string? Reason = null)
    : HybridSessionUpdatedNotification;

/// <summary>
/// The peer <paramref name="UserId"/> was moved out of <paramref name="SessionId"/> to
/// <paramref name="TargetSessionId"/>. Its media in <paramref name="SessionId"/> is gone; the client of the moved
/// user joins <paramref name="TargetSessionId"/>, where a place is kept for it for a while.
/// </summary>
public record HybridSessionPeerMovedOutNotification(int SessionId, int UserId, int TargetSessionId,
    int? InitiatorUserId = null)
    : HybridSessionUpdatedNotification;

/// <summary>
/// The peer was moved into <paramref name="SessionId"/> from <paramref name="SourceSessionId"/>. It waits for its
/// client to join (<see cref="Enums.HybridSessionPeerState.WaitingForServer"/>) and leaves if it does not in time.
/// </summary>
public record HybridSessionPeerMovedInNotification(int SessionId, PeerDTO Peer, int SourceSessionId,
    int? InitiatorUserId = null)
    : HybridSessionUpdatedNotification;


/// <summary>
/// The peer <paramref name="UserId"/> started or stopped watching the screen share of <paramref name="SharerUserId"/>.
/// It stops watching when it asks to, when the share stops or when the sharer loses its media; not sent for a peer
/// that left the session.
/// </summary>
public record HybridSessionPeerScreenShareWatchChangedNotification(int SessionId, int UserId, int SharerUserId,
    bool IsWatching)
    : HybridSessionUpdatedNotification;



public record HybridSessionPeerMicrophoneMuteChangedNotification(int SessionId, int UserId, bool IsMuted,
    int? InitiatorUserId = null)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerSoundMuteChangedNotification(int SessionId, int UserId, bool IsMuted,
    int? InitiatorUserId = null)
    : HybridSessionUpdatedNotification;


/// <param name="Reason">Why the peer went away; only with <paramref name="IsAfk"/>.</param>
public record HybridSessionPeerAfkChangedNotification(int SessionId, int UserId, bool IsAfk, string? Reason = null)
    : HybridSessionUpdatedNotification;

/// <summary>
/// The peer started or stopped receiving media of the session: a voice, a camera, a watched screen share or its sound.
/// Set by the server from what the SFU sends the peer; clients show it on bots only.
/// </summary>
public record HybridSessionPeerListeningChangedNotification(int SessionId, int UserId, bool IsListening)
    : HybridSessionUpdatedNotification;

/// <summary>
/// The viewers of the screen of <paramref name="SharerUserId"/> may draw on it, or no more (protocol 4.9). A share that
/// stops without IsRestarting ends it too, without this notification.
/// </summary>
public record HybridSessionScreenDrawingChangedNotification(int SessionId, int SharerUserId, bool IsAllowed)
    : HybridSessionUpdatedNotification;

/// <summary>
/// Sent only to whom it is about: the one who shares forbade them to draw on the screen, or allowed it again. Whoever
/// is forbidden is told again each time they start watching (protocol 4.9).
/// </summary>
public record HybridSessionScreenDrawingForbiddenNotification(int SessionId, int SharerUserId, bool IsForbidden)
    : HybridSessionUpdatedNotification;

/// <summary>
/// <paramref name="UserId"/> drew on the screen of <paramref name="SharerUserId"/>: to the one who shares and the other
/// viewers, with the fields of HybridSessionDrawRequest (protocol 4.9).
/// </summary>
public record HybridSessionDrawnNotification(int SessionId, int SharerUserId, int UserId, int StrokeId, List<int> Points,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] StrokeStyleDTO? Style = null)
    : HybridSessionUpdatedNotification;

public record HybridSessionPeerPokedNotification(int SessionId, int UserId, int InitiatorUserId, string? Message = null)
    : HybridSessionUpdatedNotification;

/// <summary>
/// A peer started or stopped sending one of its media. A started track goes to each listener with the
/// <see cref="Inbound"/> to consume; a started screen share or camera is announced to everyone first without one, a
/// screen share with <see cref="HasAudio"/>. A stop goes to everyone, with who stopped it when it was not the peer itself.
/// A started picture says its <see cref="Profile"/> (protocol 4.1) and the whole of how it is sent in
/// <see cref="Stream"/> (protocol 4.2), so a viewer that cannot decode it knows before it asks to watch.
/// A stopped screen share that starts again at once is <see cref="IsRestarting"/> (protocol 4.2).
/// </summary>
public record HybridSessionPeerMediaChangedNotification(int SessionId, int UserId, MediaSourceType Source, bool IsActive,
    Inbound? Inbound = null, bool HasAudio = false, int? InitiatorUserId = null,
    H264Profile Profile = H264Profile.ConstrainedBaseline, VideoStreamInfo? Stream = null, bool IsRestarting = false)
    : HybridSessionUpdatedNotification;
