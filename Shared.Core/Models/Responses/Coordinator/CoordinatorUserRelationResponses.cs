using Shared.Models.DataTransferObjects;

namespace Shared.Models.Responses.Coordinator;

public record CoordinatorUserRelationsResponse(Guid RequestId, List<UserRelationDTO> Relations)
    : CoordinatorResponse(RequestId);

/// <summary>What the sender keeps about the user after the change.</summary>
public record CoordinatorUserRelationResponse(Guid RequestId, UserRelationDTO Relation)
    : CoordinatorResponse(RequestId);
