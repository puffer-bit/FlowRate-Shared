namespace Shared.Enums;

/// <summary>What is wrong with the message or the user someone reports.</summary>
public enum ReportReason
{
    Spam = 0,
    Abuse = 1,
    Violence = 2,
    SexualContent = 3,
    ChildHarm = 4,

    /// <summary>None of the others; the comment of the report says what.</summary>
    Other = 5
}
