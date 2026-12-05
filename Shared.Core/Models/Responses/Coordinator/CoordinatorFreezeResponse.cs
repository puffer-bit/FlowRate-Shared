using Shared.Models.DataTransferObjects;

namespace Shared.Models.Responses.Coordinator;

/// <param name="User">The user as they are now, frozen or reinstated.</param>
public record CoordinatorFreezeResponse(
    Guid RequestId,
    int TargetUserId,
    UserDTO User) : CoordinatorResponse(RequestId);
