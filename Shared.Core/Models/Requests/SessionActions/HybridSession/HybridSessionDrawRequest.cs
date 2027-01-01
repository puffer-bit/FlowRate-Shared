using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Shared.Models.DataTransferObjects;
using Shared.Validation;

namespace Shared.Models.Requests.SessionActions.HybridSession;

/// <summary>
/// The next points of a line the sender draws on a screen it watches (protocol 4.9). Not answered: the server drops
/// without a word what may not be drawn and what comes too often.
/// </summary>
/// <param name="StrokeId">The number of the line, the same in all its parts; the sender counts its lines itself.</param>
/// <param name="Points">
/// Triples x, y, t one after another: the place in the picture from 0 to <see cref="Limits.StrokeCoordinateMax"/>,
/// whatever its size, and the milliseconds since the line was begun. A line of one point is a mark.
/// </param>
/// <param name="Style">How the line looks; null for the usual. Sent with each part, as any of them can be lost.</param>
public record HybridSessionDrawRequest(
    [property: EntityId] int SessionId,
    [property: EntityId] int SharerUserId,
    [property: Range(1, int.MaxValue)] int StrokeId,
    [property: Required, ItemCount(Limits.StrokePointSize, Limits.StrokePointsMaxCount * Limits.StrokePointSize)] List<int> Points,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] StrokeStyleDTO? Style = null)
    : HybridSessionRequest, IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!ArePointsValid())
            yield return new ValidationResult($"{nameof(Points)} must be triples x, y, t within the limits.");
    }

    private bool ArePointsValid()
    {
        if (Points.Count % Limits.StrokePointSize != 0)
            return false;

        for (var i = 0; i < Points.Count; i += Limits.StrokePointSize)
        {
            if (Points[i] is < 0 or > Limits.StrokeCoordinateMax
                || Points[i + 1] is < 0 or > Limits.StrokeCoordinateMax
                || Points[i + 2] is < 0 or > Limits.StrokeTimeMaxMs)
                return false;
        }

        return true;
    }
}
