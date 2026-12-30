namespace Shared.Models.Responses.Coordinator.Security;

public record UserDeleteAccountResponse(Guid RequestId) : CoordinatorResponse(RequestId);
