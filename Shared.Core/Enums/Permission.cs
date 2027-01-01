namespace Shared.Enums;

/// <summary>
/// What a coordinator role allows. A user has the permissions of all their roles together with those of
/// the everyone role; <see cref="Administrator"/> allows everything.
/// </summary>
[Flags]
public enum Permission : ulong
{
    None = 0,

    /// <summary>Allows everything. Role hierarchy still applies.</summary>
    Administrator = 1UL << 0,

    ViewCoordinatorSettings = 1UL << 1,
    ManageCoordinatorSettings = 1UL << 2,

    /// <summary>Create, change, reorder, delete, assign and unassign roles below one's own highest role.</summary>
    ManageRoles = 1UL << 3,

    CreateSessions = 1UL << 4,

    /// <summary>Change and delete any session, and arrange sessions and categories.</summary>
    ManageSessions = 1UL << 5,

    KickMembers = 1UL << 6,
    BanMembers = 1UL << 7,

    /// <summary>Approve or reject users waiting to enter a session.</summary>
    ApproveMembers = 1UL << 8,

    /// <summary>Delete messages of other users.</summary>
    ManageMessages = 1UL << 9,

    /// <summary>Change the name and avatar of other users.</summary>
    ManageUsers = 1UL << 10,

    /// <summary>See a session. The server does not send a session to a user who may not see it.</summary>
    ViewSessions = 1UL << 11,

    /// <summary>Write, edit and delete one's own messages in a chat.</summary>
    SendMessages = 1UL << 12,

    /// <summary>Attach files and images to messages.</summary>
    AttachFiles = 1UL << 13,

    /// <summary>Join a hybrid session.</summary>
    JoinSessions = 1UL << 14,

    /// <summary>Send voice in a hybrid session.</summary>
    Speak = 1UL << 15,

    /// <summary>Send video and share the screen in a hybrid session.</summary>
    ShareVideo = 1UL << 16,

    /// <summary>Poke other peers of a hybrid session.</summary>
    PokeMembers = 1UL << 17,

    /// <summary>
    /// Move a peer of a hybrid session to another hybrid session, past its capacity and approval. Only a user
    /// who already takes part in a session can be moved. Also lets one join a full hybrid session oneself;
    /// approval still holds then.
    /// </summary>
    MoveMembers = 1UL << 18,

    /// <summary>
    /// Make, list and delete bots, and give them new login codes. What a bot may do comes from its roles, as for
    /// anyone; the role hierarchy holds for deleting one.
    /// </summary>
    ManageBots = 1UL << 19,

    /// <summary>
    /// See the reports of users, close them and delete the reported messages of users below one's own highest role,
    /// in chats one does not see as well. Banning still needs <see cref="BanMembers"/>.
    /// </summary>
    ManageReports = 1UL << 20,

    All = Administrator | ViewCoordinatorSettings | ManageCoordinatorSettings | ManageRoles | CreateSessions
          | ManageSessions | KickMembers | BanMembers | ApproveMembers | ManageMessages | ManageUsers
          | ViewSessions | SendMessages | AttachFiles | JoinSessions | Speak | ShareVideo | PokeMembers | MoveMembers
          | ManageBots | ManageReports,

    /// <summary>What the everyone role has on a new coordinator, and what it gains on an older one.</summary>
    Default = ViewSessions | SendMessages | AttachFiles | JoinSessions | Speak | ShareVideo | PokeMembers,

    /// <summary>What the overrides of a session can allow or deny; the rest holds on the whole coordinator.</summary>
    SessionScoped = ViewSessions | SendMessages | AttachFiles | JoinSessions | Speak | ShareVideo
                    | PokeMembers | ManageMessages
}
