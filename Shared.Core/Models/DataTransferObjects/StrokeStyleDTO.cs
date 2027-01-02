using System.ComponentModel.DataAnnotations;
using Shared.Enums;
using Shared.Validation;

namespace Shared.Models.DataTransferObjects;

/// <summary>
/// How a line drawn on a shared screen looks (protocol 4.9). What is not given is as usual: the color of the author and
/// the common width. Clients do not fill it yet; the server already passes it on.
/// </summary>
public record StrokeStyleDTO
{
    /// <summary>#RRGGBB.</summary>
    [StringLength(Limits.StrokeColorLength), HexColor]
    public string? Color { get; init; }

    /// <summary>In thousandths of the height of the picture, so the line is as thick on every screen.</summary>
    [Range(1, Limits.StrokeWidthMax)]
    public int? Width { get; init; }

    /// <summary>Not checked: the server passes on a kind newer than itself, and a client draws one as a line.</summary>
    public StrokeKind Kind { get; init; }
}
