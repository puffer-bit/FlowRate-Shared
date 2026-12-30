using Shared.Models.DataTransferObjects;
using Shared.Models.Responses.Coordinator.Security;

namespace Shared.Models.Requests.Coordinator.Security;

/// <summary>
/// Deletes the account of the sender with its devices, logins, roles and avatar; the messages stay, from a deleted
/// user. The server answers and closes the connections of the user.
/// </summary>
public record UserDeleteAccountRequest(UserSecurityProofDTO? Proof) : CoordinatorRequest
{
    public UserDeleteAccountResponse ToResponse() => new(RequestId);
}
