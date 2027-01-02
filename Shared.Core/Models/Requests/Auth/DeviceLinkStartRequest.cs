using System.ComponentModel.DataAnnotations;
using Shared.Models.DataTransferObjects;
using Shared.Models.Responses.Auth;
using Shared.Validation;

namespace Shared.Models.Requests.Auth;

/// <summary>
/// A new device asks to be added to an account by one of its devices. The answer is a short code the new device shows,
/// as text and as a QR code; the connection then waits, logged out, for
/// <see cref="Notifications.CoordinatorInfo.DeviceLinkCompletedNotification"/> or
/// <see cref="Notifications.CoordinatorInfo.DeviceLinkDeclinedNotification"/>.
/// </summary>
/// <param name="InviteCode">
/// The code a device of the account showed, from <see cref="Coordinator.Devices.DeviceInviteRequest"/>. That device is asked at
/// once, so nobody has to enter the code of the answer. An unknown one is answered with
/// <see cref="Enums.ErrorCode.DeviceLinkNotFound"/>.
/// </param>
public record DeviceLinkStartRequest(
    [property: StringLength(Limits.PasswordMaxLength)] string? ServerPassword,
    [property: Required] NewDeviceDTO NewDevice,
    DeviceInfoDTO? Device = null,
    [property: StringLength(Limits.LinkCodeMaxLength), NoControlCharacters] string? InviteCode = null) : AuthRequest
{
    public DeviceLinkStartResponse ToResponse(string code, DateTimeOffset expiresAt) => new(RequestId, code, expiresAt);
}
