using Shared.Enums.Auth;
using Shared.Models.DataTransferObjects;

namespace Shared.Models.Notifications.CoordinatorInfo;

public record CoordinatorUserListUpdatedNotification(IList<UserDTO> Users)
    : CoordinatorUpdatedNotification;

public record CoordinatorUserConnectedNotification(UserDTO User)
    : CoordinatorUpdatedNotification;

public record CoordinatorUserUpdatedNotification(UserDTO User)
    : CoordinatorUpdatedNotification;

public record CoordinatorUserDisconnectedNotification(int UserId, string? Reason = null)
    : CoordinatorUpdatedNotification;

public record CoordinatorUserKickedNotification(int UserId, string? Reason = null)
    : CoordinatorUpdatedNotification;

/// <summary>
/// Sent to a connected device that has just been removed from the account, right before it is closed. The client drops
/// the device key and does not reconnect on its own.
/// </summary>
public record AccountDeviceEndedNotification(DeviceEndReason Reason)
    : CoordinatorUpdatedNotification;

/// <summary>
/// Sent to the other connected devices of a user when a device was added to the account, so the user notices a login
/// that was not theirs.
/// </summary>
public record AccountDeviceAddedNotification(AccountDeviceDTO Device)
    : CoordinatorUpdatedNotification;

/// <summary>
/// Sent to every connected device of a user, the one that asked too, when a contact or a blocked user of theirs
/// changed.
/// </summary>
public record CoordinatorUserRelationChangedNotification(UserRelationDTO Relation)
    : CoordinatorUpdatedNotification;

/// <summary>
/// Sent to the connected users with the permission ManageReports, except the reported one, when there is a new report or one changed: a
/// complaint was added, the message was deleted, or it was closed or opened again.
/// </summary>
public record CoordinatorReportChangedNotification(ReportDTO Report)
    : CoordinatorUpdatedNotification;

/// <summary>A device of the account approved the new device waiting on this connection; it is logged in now.</summary>
public record DeviceLinkCompletedNotification(UserDTO User, Guid DeviceId)
    : CoordinatorUpdatedNotification;

/// <summary>A device of the account turned away the new device waiting on this connection.</summary>
public record DeviceLinkDeclinedNotification
    : CoordinatorUpdatedNotification;

/// <summary>
/// A new device came with the code of <see cref="Requests.Coordinator.Devices.DeviceInviteRequest"/>, which only the connection that
/// asked for the code is told. It waits for <see cref="Requests.Coordinator.Devices.DeviceLinkApproveRequest"/> with <paramref name="Code"/>.
/// </summary>
/// <param name="Code">The code of the link, not of the invite.</param>
/// <param name="Device">What the new device told about itself; null when it did not.</param>
/// <param name="Address">The IP address it connected from.</param>
public record DeviceLinkRequestedNotification(string Code, DeviceInfoDTO? Device, string? Address)
    : CoordinatorUpdatedNotification;

public record CoordinatorUserBannedNotification(int UserId, string? Reason = null)
    : CoordinatorUpdatedNotification;

/// <summary>The user was deleted; a client drops them from its lists.</summary>
public record CoordinatorUserDeletedNotification(int UserId)
    : CoordinatorUpdatedNotification;

/// <summary>How many users are connected now; sent whenever one connects or disconnects.</summary>
public record CoordinatorOnlineUsersChangedNotification(int ConnectedUsersCount)
    : CoordinatorUpdatedNotification;
