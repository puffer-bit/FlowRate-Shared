using System.ComponentModel.DataAnnotations;
using Shared.Enums.User;
using Shared.Models.DataTransferObjects;
using Shared.Models.Responses.Coordinator;
using Shared.Validation;

namespace Shared.Models.Requests.Coordinator;

/// <summary>
/// Freezes another user (<see cref="UserState.Suspended"/>) or reinstates them: a frozen user can log in and read,
/// but not write, join voice or change anything. Bans have their own requests, <see cref="CoordinatorBanRequest"/>
/// and <see cref="CoordinatorRevokeBanRequest"/>.
/// </summary>
/// <param name="IsFrozen">Freeze, or reinstate.</param>
/// <param name="ExpiresAt">When a freeze ends by itself; null freezes until reinstated. Must be in the future, and
/// null when reinstating.</param>
public record CoordinatorFreezeRequest(
    [property: EntityId] int TargetUserId,
    bool IsFrozen,
    DateTimeOffset? ExpiresAt = null) : CoordinatorRequest, IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsFrozen && ExpiresAt != null)
            yield return new ValidationResult("Reinstating takes no end.", [nameof(ExpiresAt)]);
    }

    public CoordinatorFreezeResponse ToResponse(UserDTO user)
        => new(RequestId, TargetUserId, user);
}
