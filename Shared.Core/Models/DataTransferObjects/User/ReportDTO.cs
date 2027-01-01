using Shared.Enums;

namespace Shared.Models.DataTransferObjects;

/// <summary>
/// Everything reported about one message, or about one user, until a moderator closes it. What is reported after
/// that is a new report.
/// </summary>
/// <param name="Target">The reported user, the author of the message; null when they are deleted.</param>
/// <param name="Message">The reported message; null when the user is reported.</param>
/// <param name="Complaints">One for each user who reported, the oldest first.</param>
/// <param name="ClosedAt">When a moderator closed the report; null while it is open.</param>
/// <param name="ClosedBy">Null while the report is open, and when who closed it is deleted.</param>
public record ReportDTO(
    int Id,
    int TargetUserId,
    UserDTO? Target,
    ReportedMessageDTO? Message,
    List<ReportComplaintDTO> Complaints,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ClosedAt,
    UserDTO? ClosedBy);

/// <summary>A message as it was when it was first reported, kept whatever happens to it later.</summary>
/// <param name="ChatName">The name the chat had; null for a direct chat.</param>
/// <param name="IsDeleted">The message is no longer in the chat.</param>
public record ReportedMessageDTO(
    int ChatId,
    int MessageId,
    ChatKind ChatKind,
    string? ChatName,
    string? Text,
    DateTimeOffset SentAt,
    bool IsDeleted,
    List<ReportedFileDTO> Files);

/// <param name="PreviewUrl">
/// A path under <see cref="Media.MediaEndpoints.Reports"/> with the reduced image, or the frame of a video; null for
/// other files. The file itself is not kept.
/// </param>
public record ReportedFileDTO(string FileName, string MimeType, long Size, string? PreviewUrl);

/// <param name="User">Who reported; null when they are deleted.</param>
public record ReportComplaintDTO(int UserId, UserDTO? User, ReportReason Reason, string? Comment, DateTimeOffset CreatedAt);
