using Shared.Models.DataTransferObjects;

namespace Shared.Models.Responses.Coordinator;

public record CoordinatorReportSentResponse(Guid RequestId) : CoordinatorResponse(RequestId);

public record CoordinatorReportsResponse(Guid RequestId, List<ReportDTO> Reports) : CoordinatorResponse(RequestId);

/// <summary>The report after the change.</summary>
public record CoordinatorReportResponse(Guid RequestId, ReportDTO Report) : CoordinatorResponse(RequestId);
