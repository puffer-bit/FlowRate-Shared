using Shared.Models.DataTransferObjects;
using Shared.Models.Responses.Coordinator;
using Shared.Validation;

namespace Shared.Models.Requests.Coordinator;

/// <summary>The contacts and the blocked users of the sender, all at once.</summary>
public record CoordinatorUserRelationsRequest : CoordinatorRequest
{
    public CoordinatorUserRelationsResponse ToResponse(List<UserRelationDTO> relations) => new(RequestId, relations);
}

/// <summary>
/// Adds a user to the contacts of the sender or takes them off. Setting what is set already succeeds.
/// </summary>
public record CoordinatorSetContactRequest([property: EntityId] int TargetUserId, bool IsContact) : CoordinatorRequest
{
    public CoordinatorUserRelationResponse ToResponse(UserRelationDTO relation) => new(RequestId, relation);
}

/// <summary>
/// Blocks a user for the sender or unblocks them. The other user is not told: what they may not do any more fails
/// with ErrorCode.InsufficientPermissions. Setting what is set already succeeds.
/// </summary>
public record CoordinatorSetBlockedRequest([property: EntityId] int TargetUserId, bool IsBlocked) : CoordinatorRequest
{
    public CoordinatorUserRelationResponse ToResponse(UserRelationDTO relation) => new(RequestId, relation);
}
