namespace Shared.Models.DataTransferObjects;

/// <summary>
/// What a user keeps about another one. One-way: the other user is not asked and not told. Neither flag set means
/// there is nothing kept any more.
/// </summary>
/// <param name="IsContact">Stays set while the user is blocked, so unblocking brings the contact back.</param>
/// <param name="IsBlocked">Neither of the two may write to or call the other in their direct chat.</param>
public record UserRelationDTO(UserDTO User, bool IsContact, bool IsBlocked);
