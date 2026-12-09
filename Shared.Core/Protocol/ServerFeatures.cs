namespace Shared.Protocol;

/// <summary>
/// Names of what a server can do beyond protocol 4, sent in CoordinatorSessionDTO.Features. A feature added
/// without a new protocol version gets a name here; a name is never reused or removed.
/// </summary>
public static class ServerFeatures
{
    /// <summary>Every feature this build of Shared knows of; the server sends those it serves.</summary>
    public static IReadOnlyList<string> All { get; } = [];
}
