using System.ComponentModel.DataAnnotations;
using Shared.Enums;
using Shared.Models.DataTransferObjects;
using Shared.Models.Responses.Coordinator;
using Shared.Validation;

namespace Shared.Models.Requests.Coordinator;

/// <summary>
/// Reports a message of someone else to the moderators. The sender must see the chat. Reporting it again while the
/// report is open replaces what the sender said before.
/// </summary>
/// <param name="Comment">Needed with <see cref="ReportReason.Other"/>.</param>
public record CoordinatorReportMessageRequest(
    [property: EntityId] int ChatId,
    [property: EntityId] int MessageId,
    [property: DefinedEnum] ReportReason Reason,
    [property: StringLength(Limits.ReportCommentMaxLength), NoControlCharacters(allowLineBreaks: true)] string? Comment = null)
    : CoordinatorRequest
{
    public CoordinatorReportSentResponse ToResponse() => new(RequestId);
}

/// <summary>Reports a user to the moderators, like <see cref="CoordinatorReportMessageRequest"/> does a message.</summary>
public record CoordinatorReportUserRequest(
    [property: EntityId] int TargetUserId,
    [property: DefinedEnum] ReportReason Reason,
    [property: StringLength(Limits.ReportCommentMaxLength), NoControlCharacters(allowLineBreaks: true)] string? Comment = null)
    : CoordinatorRequest
{
    public CoordinatorReportSentResponse ToResponse() => new(RequestId);
}

/// <summary>
/// The open reports and the last closed ones, for users with <see cref="Permission.ManageReports"/>. Reports about the
/// sender are left out.
/// </summary>
public record CoordinatorReportsRequest : CoordinatorRequest
{
    public CoordinatorReportsResponse ToResponse(List<ReportDTO> reports) => new(RequestId, reports);
}

/// <summary>Closes a report or opens it again. Setting what is set already succeeds.</summary>
public record CoordinatorSetReportClosedRequest([property: EntityId] int ReportId, bool IsClosed) : CoordinatorRequest
{
    public CoordinatorReportResponse ToResponse(ReportDTO report) => new(RequestId, report);
}

/// <summary>
/// Deletes the reported message, in a chat the sender does not see as well. Needs a role above those of its author.
/// The report stays open. A message deleted already succeeds.
/// </summary>
public record CoordinatorDeleteReportedMessageRequest([property: EntityId] int ReportId) : CoordinatorRequest
{
    public CoordinatorReportResponse ToResponse(ReportDTO report) => new(RequestId, report);
}
