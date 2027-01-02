# Coordinator protocol

The client and the coordinator talk over one WebSocket, with JSON text messages. Every message is
a C# record in `Shared.Core`. This document describes how those records go over the wire, which
rules they follow, and what to check when you change them.

## Where it lives

| File | Role |
|------|------|
| `Shared.Core/Models/BaseMessage.cs` | Root of all messages; registers every concrete message with its `$type` |
| `Shared.Core/Models/Requests/Request.cs` | Base of requests; carries `RequestId` |
| `Shared.Core/Models/Responses/Response.cs` | Base of responses; echoes the `RequestId` |
| `Shared.Core/Models/Notifications/Notification.cs` | Base of messages the server sends on its own |
| `Shared.Core/Models/Responses/ErrorResponse.cs` | The answer to a request that failed |
| `Shared.Core/Enums/ErrorCode.cs` | Why a request failed |
| `Shared.Core/Serialization/ProtocolJsonContext.cs` | Source-generated JSON metadata, the only serializer either side uses |
| `Shared.Core/Validation/Limits.cs` | Size limits of all fields |
| `Shared.Core/Validation/ValidationAttributes.cs` | The protocol's own validation attributes |
| `Shared.Core/Validation/MessageValidator.cs` | Runs the attributes over a whole message |
| `Shared.Core/Protocol/ProtocolVersion.cs` | The version and its handshake headers |
| `Shared.Core/Models/Media/MediaEndpoints.cs` | The HTTP media endpoints of the coordinator |
| `Shared.Core/Models/Push/PushEndpoints.cs` | The HTTP push endpoints of the coordinator |
| `Shared.Tests/protocol-schema.txt` | Snapshot of the schema of the current version |

## Connection

```
client                                          coordinator
  │  GET wss://host:port/                            │
  │  FlowRate-Protocol: 3                            │
  │ ───────────────────────────────────────────────► │
  │                                                  │  version served?
  │ ◄─── 101 Switching Protocols ─────────────────── │  yes
  │ ◄─── 426 Upgrade Required ────────────────────── │  no:
  │        FlowRate-Protocol: <server Current>       │    both headers, no socket
  │        FlowRate-Protocol-Min: <server MinSupported>
  │                                                  │
  │  LoginChallengeRequest ────────────────────────► │
  │ ◄─────────────────────── LoginChallengeResponse  │
  │  LoginRequest ─────────────────────────────────► │
  │ ◄─────────────────────────────── LoginResponse   │
  │  ... requests, responses, notifications ...      │
```

- The version travels in a header of the upgrade request, before any message. A change of the
  message format therefore cannot break the version check itself.
- `ProtocolVersion.IsSupported` accepts only a positive integer between `MinSupported` and
  `Current`. A missing header is never served.
- With a 426 the client can tell who is outdated: if its `Current` is below the server's
  `MinSupported`, the client needs an update; otherwise the server does
  (`Client.Application/Ports/ProtocolMismatch.cs`).
- Authentication is the first exchange on the socket: `LoginChallengeRequest` and `LoginRequest`,
  then `LoginProofRequest` or `LoginPasskeyRequest` when a login by username is answered
  `SecondStageRequired`, or `DeviceLinkStartRequest` for a new device another device approves (see
  [Logging in and devices](#logging-in-and-devices)).
- While connected, the client sends a `HeartbeatPingRequest` every 5 seconds
  (`Client.Api/Protocol/HeartbeatHandler.cs`). Before a planned shutdown the server sends
  `ServerRestartNotification` with the reason, see [Server restarts](#server-restarts).

## Message format

Each WebSocket text message is one JSON object, a `BaseMessage`:

```json
{"$type":"KickFromSessionRequest","SessionId":1,"TargetUserId":2,"Reason":"spam","RequestId":"bc52bace-965d-4ee8-afa6-0b7164708bb6"}
```

| Rule | Detail |
|------|--------|
| `$type` comes first | It names the concrete record with a fixed string written in its `JsonDerivedType` registration (for now equal to the C# type name). Renaming the class does not change it; changing the string is a breaking change, and the schema snapshot catches it. A reader rejects an object whose `$type` is not the first property |
| Unknown `$type` | Deserialization fails with a `JsonException`. The server answers such a message with `ErrorResponse` and `UnsupportedRequest` when it can read its `RequestId`, and a request it reads but does not serve the same way; a client drops a notification it cannot read. See [Versioning](#versioning) |
| Property names | PascalCase, as in C#. Reading ignores case |
| Unknown properties | Ignored when reading |
| Enums | Written as numbers, not names. Renumbering a member is a breaking change |
| Times | A moment is a whole number of milliseconds since the Unix epoch (UTC), `DateTimeOffset` in C# (`UnixMillisecondsConverter`); a length of time is whole milliseconds, `TimeSpan` in C# (`MillisecondsConverter`). Fields holding a moment are named `*At`. A string or fraction is refused |
| Nesting | At most 16 levels (`MaxDepth` of the context) |
| `SenderId` | Not on the wire (`[JsonIgnore]`). The server gateway sets it on incoming messages to the authenticated user; a client never needs it |

Why the in-memory property is `SenderId` and not `UserId`: a derived record with a positional `UserId` parameter would bind
to the base property instead of declaring its own, and its value would be lost without a warning.
Do not add a property named like one of the base properties.

Serialization always goes through `ProtocolJsonContext.Default.BaseMessage`. The context is
source-generated: no reflection at run time, so it works under NativeAOT. The test
`SourceGeneratedJson_MatchesReflectionJson` makes sure it writes the same JSON as the reflection
serializer did before.

## Requests, responses and notifications

There are three kinds of message:

| Kind | Sent by | Correlation |
|------|---------|-------------|
| `Request` | client | `RequestId`, a new GUID for every request |
| `Response` | server, once per request | the `RequestId` of the request it answers |
| `Notification` | server, at any time | none |

Each request has exactly one response type. In most cases it is named the same with `Response`
instead of `Request`, and the request has a `ToResponse(...)` method that builds it. The server
uses that method, and `ToError(...)` for a failure, so the `RequestId` is always copied. Exceptions
to the naming: requests that change one role are answered with `CoordinatorRoleResponse`, assigning
and unassigning a role with `CoordinatorUserRolesResponse`, the second stage of a login with
`LoginResponse`, and `LoginRequest` also with `ToSecondStageResponse(...)`.

A response is sent on success only and carries what the request asked for, without a result
code. A request that fails is answered with an `ErrorResponse` instead, with the same `RequestId`:

| Field | Meaning |
|-------|---------|
| `Code` | Why it failed, an `ErrorCode` |
| `Details` | What went wrong, for logs; not meant for end users |
| `Fields` | Why values were refused, by field (`"Heartbeat.TimeoutSeconds"`; `""` for the request as a whole), with `InvalidRequest` and `InvalidValue` |

`ErrorCode` is one list for the whole protocol, grouped by hundreds; the request it answers tells what
a code is about (`SessionNotFound` of a join is the session to join):

| Codes | Group |
|-------|-------|
| 1–99 | The request as a whole: `Internal`, `TimedOut` (the server did not get the work done in time), `RateLimited`, `InvalidRequest` (fails `MessageValidator`), `InsufficientPermissions` (see `Enums/Permission.cs`), `UserFrozen`, `NotConnected`, `FeatureDisabled`, `UnsupportedRequest` (the server does not know the request: the client is newer) |
| 100–199 | Logging in: `AuthFailed`, `Banned`, `OnlineLimitReached`, `UserLimitReached`, `DeviceNotFound`, `LoginFactorsMissing`, `BotLimitReached` (making a bot past the limit) |
| 200–299 | What the request is about does not exist: `UserNotFound`, `SessionNotFound`, `PeerNotFound`... |
| 300–399 | The state of things does not allow it: `Conflict`, `NameTaken`, `SessionFull`, `NotAdmitted`, `CannotTargetSelf`, `HierarchyViolation`... |
| 400–499 | A value the format allows but the server cannot use: `InvalidValue`, the attachment codes, `UnsupportedMedia` |
| 500–599 | Account security: `ProofRequired`, `VerificationFailed` |
| 600–699 | Media servers: `SFUError`, `SFUUnavailable` |

`Conflict` means someone else changed the settings or the role after the revision the change was
based on; the client fetches them again and the user decides anew.

A client must therefore expect either the regular response or `ErrorResponse` for every request. The
FlowRate client turns the latter into an exception that carries the `ErrorCode`
(`Client.Api/Protocol/ResponseAwaiter.cs`), and gives up on a request after 40 seconds without a
response. Giving up is the client's own matter and is not an `ErrorCode`.

## Message areas

| Area | Namespace (`Shared.Models.…`) | Content |
|------|-------------------------------|---------|
| Auth | `Requests.Auth`, `Responses.Auth` | Login by device, registration, recovery phrase, username and factors, login code, device link |
| Devices | `Requests.Coordinator.Devices`, `Responses.Coordinator.Devices` | The devices of the account, logout, approving a new device |
| Coordinator | `Requests.Coordinator`, `Notifications.CoordinatorInfo` | Server info, users, profile, settings, roles, push tokens, media token |
| Account security | `Requests.Coordinator.Security`, `Responses.Coordinator.Security` | The sender's password, one-time codes and passkeys |
| Heartbeat | `Requests.Heartbeat`, `Notifications.Heartbeat` | Ping, server closing or restarting |
| Generic sessions | `Requests.SessionActions.Generic`, `Notifications.SessionInfo` | Create, join, leave, kick, approve; categories and layout |
| Chat sessions | `Requests.SessionActions.ChatSession` | History, paging, changes since a revision, send, edit, delete, read state |
| Hybrid sessions | `Requests.SessionActions.HybridSession` | Voice and video rooms on an SFU: transport, voice, camera, screen share, mute |

Joining a hybrid session gives `TransportData` (ICE parameters and candidates, DTLS parameters) in
`HybridSessionJoinResponse`. The client answers with its own DTLS parameters in
`HybridSessionConnectTransportRequest`. `HybridSessionJoinRequest.ClientEpoch` identifies the
client's DTLS context: while it stays the same, the SFU reuses the transport it has.

The client offers what it sends, as the offerer of its own WebRTC round. To start a voice, a camera or
a screen it first makes the offer with a new section in it, then sends `HybridSessionStartVoiceRequest`,
`HybridSessionStartVideoRequest` or `HybridSessionStartScreenShareRequest` with an `OutboundOffer` read
from that section: its mid, the SSRC of the stream and of its RTX stream, every codec it offers with the
payload type it offers it under, and the header extensions with their ids. The server picks the codec by
the media settings of the session, `UnsupportedMedia` when none of the offered fits, and the SFU creates
the producer with the SSRCs of the client. `OutboundOffer.Rids` is reserved for simulcast: protocol 4
takes a single stream and refuses layers. The returned `Outbound` is what the SFU took, and the client
answers its offer by it: the payload type, `RtxPayloadType` and `TransportCcExtensionId` are those it
offered. When the request fails, the client answers the section as inactive and may reuse it later.
A screen share with sound carries `AudioOffer` too; sent again for a running share, it answers with what
the share runs with, and adds the sound to a share started without it when `AudioOffer` is there (the
picture and its `Offer` stay as they are). Those who watch the share already get the track of the sound
as a `HybridSessionPeerMediaChangedNotification` of the screen with its `Inbound`.

When `RtxPayloadType` is not 0, the client answers NACKs of the SFU for that track by resending the lost
packets as RTX (RFC 4588) with `RtxPayloadType` and `RtxSSRC`; the SFU knows no other SSRC. An
`Inbound` has no RTX stream: the SFU resends a lost packet as it was, on the same SSRC, so the client
only has to ask for it with a NACK, and only when `IsNackEnabled` says the SFU keeps the packets of
the track. `Inbound.JitterBufferMs` is how long the client buffers the track. For receiving, the client
still describes the SFU as the offerer itself, with the SSRC of each `Inbound`. An Opus `Outbound`
says how the client encodes it: `IsFecEnabled`, `FecLossPercent` and `IsDtxEnabled`.

A hybrid session carries its media settings in `HybridSessionDTO.Media` (`HybridMediaSettingsDTO`):
the codecs of camera, screen and audio, NACK and RTX of video, NACK of audio, Opus FEC and DTX, the
jitter buffers of receivers and the keyframe request delay of the SFU. They are given on creation
(`HybridSessionCreateData.Media`, defaults when null) and changed with
`ChangeHybridSessionSettingsRequest`. Only `SupportedVideoCodecs` and `SupportedAudioCodecs` are
accepted. Bitrate, frame rate and resolution are not session settings: the sender picks them when a
stream starts. The settings apply to tracks started after a change: the coordinator gives them
to the SFU and puts them into each `Outbound` and `Inbound`, which the client follows. A client
that receives a track does not read the session settings itself.

Only a hybrid session has a capacity: `HybridSessionCreateData.Capacity` on creation, then
`HybridSessionDTO.Capacity`, changed with `ChangeHybridSessionSettingsRequest` (from
`Limits.SessionCapacityMin` to `Limits.SessionCapacityMax`). Chats of any kind have no capacity;
the members of a group are limited by `ChatSessionCreateData.MemberIds` alone.

## Logging in and devices

An account is a set of devices. Each device has its own P-256 key: the client keeps the private part
(in the system keyring or a hardware key store), the server only the public one. Nothing a device sends
to log in is a secret the server could leak or replay.

Public keys travel as SubjectPublicKeyInfo DER, signatures as r‖s (IEEE P1363, 64 bytes), both
base64url. What is signed is `LoginSignature.Payload` (`Shared.Auth`): the purpose (`device` or
`recovery`), the coordinator id and the nonce of `LoginChallengeResponse`, and for the recovery key the
public key of the device being added. A nonce is good for one login of its connection and two minutes.

`LoginRequest` carries the server password, asked of every login while the coordinator has one, the
`DeviceInfoDTO` of the device, and one method (`LoginMethodDTO`, polymorphic by `$type`):

| Method | `$type` | What it proves | Second stage |
|--------|---------|----------------|--------------|
| `DeviceLoginDTO` | `Device` | The device id and a signature of the challenge with the device key | no |
| `RegisterLoginDTO` | `Register` | Nothing: a new account with a generated name | no |
| `RecoveryLoginDTO` | `Recovery` | A signature with the recovery key; its public part finds the account | no |
| `UsernameLoginDTO` | `Username` | The username | `LoginProofRequest` or `LoginPasskeyRequest` |
| `LoginCodeLoginDTO` | `LoginCode` | A one-time login code the control panel gave out for the user | no |
| `LegacyLoginDTO` | `Legacy` | The identity of the earlier protocol 3, with its session token when it had one | without a live token, when the user has factors |

Every method but `Device` adds a device: it brings `NewDeviceDTO` (the public key and `IsTemporary`),
and `LoginResponse` answers with `DeviceId`, the id to log in with from then on. A device ends after
90 days without a login, a temporary one after a day, or when it is removed; a login with it is then
answered `DeviceNotFound`. The other connected devices of the user are told with
`AccountDeviceAddedNotification`, so a login that was not theirs is noticed.

- Registration and the legacy method bring `RecoveryKeysDTO`: the public keys the recovery phrase of the
  account derives (`RecoveryPublicKey` to log in with the phrase, `AccountPublicKey` kept for
  end-to-end encryption). The server never sees the phrase. Recovery keys are unique among accounts.
- A login by username is answered `SecondStageRequired` with `Factors` (`LoginFactor`) and, when the user
  has passkeys, `PasskeyOptions`. An account with no factor is answered `LoginFactorsMissing`. Usernames
  are compared ignoring case. Three tries within two minutes; a one-time code is good for one login.
- The recovery phrase alone is enough, one-time codes or not: it is what restores an account whose
  devices and factors are all gone.
- A login code is good once and for 15 minutes; codes are kept hashed.
- The legacy identity works once: the account gets the device and the recovery keys, and the identity and
  the earlier sessions are removed.

### Adding a device from another one

```
new device                       coordinator                         device of the account
  │ DeviceLinkStartRequest ────────► │                                      │
  │ ◄──── DeviceLinkStartResponse    │                                      │
  │   (Code shown as text and QR)    │ ◄──────────── DeviceLinkInfoRequest  │
  │                                  │ DeviceLinkInfoResponse ────────────► │
  │                                  │ ◄────────── DeviceLinkApproveRequest │
  │ ◄─ DeviceLinkCompletedNotification (user, device id) or                 │
  │    DeviceLinkDeclinedNotification                                       │
```

The code is eight characters (two groups of four), good for five minutes; the waiting connection stays
open, logged out, until then. The QR code holds the app link `flowrate://link?code=<code>&host=<host>&port=<port>`; clients still read the
`flowrate-link:<code>` of earlier builds. A completed link logs the new
device in at once.

With the server feature `device-invite` it also goes the other way, for a new phone and an account on a computer without a
camera:

```
new device                       coordinator                         device of the account
  │                                  │ ◄─────────────── DeviceInviteRequest │
  │                                  │ DeviceInviteResponse ──────────────► │
  │                                  │                (Code shown as a QR)  │
  │ DeviceLinkStartRequest ────────► │                                      │
  │   (InviteCode)                   │ DeviceLinkRequestedNotification ───► │
  │ ◄──── DeviceLinkStartResponse    │                    (the user is asked)
  │                                  │ ◄────────── DeviceLinkApproveRequest │
  │ ◄─ DeviceLinkCompletedNotification or DeviceLinkDeclinedNotification     │
```

The invite is good once and for five minutes, while the connection that asked for it lives; a new one replaces it. It is no
login by itself, since a QR code on a screen may be seen by others: the new device waits for the approval as above, and only
the user who invited it can give it. The QR code holds `flowrate://device?host=<host>&port=<port>&cert=<fingerprint>&code=<code>`.

### Devices of the account

| Request | Does |
|---------|------|
| `AccountDevicesRequest` | The devices of the account, the latest used first; `IsCurrent` marks the asking one |
| `AccountDeviceRevokeRequest` | Removes one device (not the current one), or every other one with `DeviceId` null; no proof asked |
| `LogoutRequest` | Removes the current device; the server answers and closes the connection |
| `DeviceLinkInfoRequest`, `DeviceLinkApproveRequest`, `DeviceInviteRequest` | See above |

A removed device that is connected gets `AccountDeviceEndedNotification` (`Revoked` or `LoggedOut`) and
is closed. The client drops its key and does not reconnect on its own.

### Account security

Once logged in, the client sets up the sender's own login with the `User*` requests of
`Requests.Coordinator.Security`. Each answers with `UserSecurityDTO`, what the user has now.

| Request | Does |
|---------|------|
| `UserSecurityInfoRequest` | Tells what the user has |
| `UserSetPasswordRequest` | Sets the password (8–128 characters), or removes it with `NewPassword` null |
| `UserTwoFactorSetupRequest` | Offers a secret for an authenticator app (`Secret`, `otpauth://` `Uri`) |
| `UserTwoFactorEnableRequest` | Turns codes on with a code made from the offered secret |
| `UserTwoFactorDisableRequest` | Turns codes off |
| `UserPasskeyOptionsRequest` | WebAuthn creation options (`PublicKeyCredentialCreationOptionsJSON`) |
| `UserPasskeyRegisterRequest` | Registers the passkey made for those options (`RegistrationResponseJSON`) |
| `UserPasskeyDeleteRequest` | Removes a passkey |
| `UserRecoveryKeyResetRequest` | Replaces the recovery keys with those of a new phrase (answered `UserRecoveryKeyResetResponse`); the devices stay |
| `UserDeleteAccountRequest` | Deletes the account with its devices, logins, roles and avatar (answered `UserDeleteAccountResponse`); the messages stay, from a deleted user. The server then closes every connection of the user. Only with the server feature `account-deletion` |

Every request that changes something or starts a setup carries `UserSecurityProofDTO`: the current
password and one-time code, each when the user has it. A missing or wrong proof is answered
`ProofRequired`, so an open session alone cannot change how the account logs in. The control panel can
set up and take away all of it too, for a user who lost a device, remove devices and give out login
codes.

Binary values of the passkey messages (challenge, credential ids, the parts of the assertion) are
base64url. The user handle of a passkey is the user id as UTF-8 text. User verification is always
required.

### The device others see

`UserDTO.Device` (`UserDeviceDTO`: platform, system and version, architecture, client version) tells
everyone which device a user is on. The server remembers the device of every open connection, in memory
only, and shows one: a phone (`DevicePlatforms.IsMobile`: Android, iOS) when one is connected, since a phone
is connected only while it is used, otherwise the device connected last. The name of the device is never
shown to others. Like the status, it is null while others see the user offline or invisible; the user
always gets their own. A change of the device shown is announced with `CoordinatorUserUpdatedNotification`.
Clients draw a phone instead of the dot of the online status for a user on a phone.

### Contacts and blocked users

With the server feature `user-relations` the server keeps, for every user, their contacts and the users they
blocked, the same on all their devices. Both are one-way: the other user is not asked and not told. There are at
most `Limits.UserRelationsMaxCount` of them together, more is answered `TooManyUserRelations`. Bots have none.

| Request | What it does |
| --- | --- |
| `CoordinatorUserRelationsRequest` | All of them (`UserRelationDTO`: the user, `IsContact`, `IsBlocked`) |
| `CoordinatorSetContactRequest` | Adds a contact or takes it off |
| `CoordinatorSetBlockedRequest` | Blocks a user or unblocks them; a contact stays one meanwhile |

Every connected device of the user gets `CoordinatorUserRelationChangedNotification`; with neither flag set the
relation is gone. A deleted user is dropped from every list, announced only as `CoordinatorUserDeletedNotification`.

What the server does about a block:

- Their direct chat is closed to both: writing, editing, reactions, pins and calls are answered
  `InsufficientPermissions`, a running call ends, and a new direct chat is not created. The history stays.
- The blocked user cannot add the other to a group or poke them (`InsufficientPermissions`), and their group call
  does not ring for them, though they may join it.
- Their typing, push notifications (mentions too) and unread counts do not reach who blocked them.

In channels, groups and voice both still take part, and messages and media of a blocked user are sent as before:
hiding them is up to the client. Roles and moderation are not affected.

### Reports

With the server feature `reports` users report messages and each other to the moderators of the server: the users
with the permission `ManageReports`, and the administrators of its panel.

| Request | What it does |
| --- | --- |
| `CoordinatorReportMessageRequest` | Reports a message of a chat the sender sees |
| `CoordinatorReportUserRequest` | Reports a user |
| `CoordinatorReportsRequest` | Moderators: the open reports and the last closed ones |
| `CoordinatorSetReportClosedRequest` | Moderators: closes a report or opens it again |
| `CoordinatorDeleteReportedMessageRequest` | Moderators: deletes the reported message, in a private chat as well |

What is said about one message, or about one user, is one `ReportDTO` with a complaint for each reporter, until it is
closed. A report has the message as it was when it was first reported: its text, the names of its files and reduced
images under `/media/reports`. A moderator gets nothing else of a private chat. A user has complaints in at most
`Limits.OpenReportsPerUserMaxCount` open reports, more is answered `TooManyReports`.

Moderators get `CoordinatorReportChangedNotification` about each change. Neither the reported user is told, nor a
moderator about a report on themselves: for them it does not exist (`ReportNotFound`). Banning is done with
`CoordinatorBanRequest`, and needs `BanMembers`, as ever. The server removes a report some months after it was closed.

### Idle presence

`CoordinatorSetIdleRequest(Level)` tells how long the sending device has gone without input (`IdleLevel`:
`Active`, `Idle`, `Sleeping`) and is acknowledged by `CoordinatorSetIdleResponse`. The server keeps the level of
every open connection in memory only; a new connection starts `Active`, and the level ends with the connection.
While the user picked `Online`, others see `UserStatus.Idle` or `UserStatus.Sleeping` when every connected device
is at least that idle: one active device keeps the user online. The other picked statuses are shown as they are.
The user gets the idle status on themselves too, as others see it, but invisible stays invisible for them; a
client tells the status picked from it (idle and sleeping are picked online). `CoordinatorSetUserStatusRequest` refuses
`Idle` and `Sleeping`. A change of what others see is announced with `CoordinatorUserUpdatedNotification`.
Clients send only changes of the level; desktop clients measure input in the whole system, and stay `Active`
during a call when their user asks for it. Mobile clients do not send the request.

### Bots

A bot is an account with `UserDTO.Kind = UserKind.Bot`, run by a program on the client libraries instead of a
person. `UserKind.DebugBot` is a bot for testing and debugging (the test bot of the client): it behaves as a bot,
is made with `CoordinatorCreateBotRequest.IsDebug`, takes no place under `MaxBots`, and clients mark it apart.
Everything below about bots holds for both kinds. `UserDTO.OwnerUserId` names the user who made it (null once that
user is deleted). Bots came without a new protocol version: an older client sees a bot as a user, an older server
answers the bot requests with `UnsupportedRequest`.

- **Managing bots** needs `Permission.ManageBots`: `CoordinatorBotsRequest` lists them,
  `CoordinatorCreateBotRequest(Username, IsDebug)` makes one owned by the sender, with the everyone role only, and answers
  the bot and a `BotLoginCodeDTO`; `CoordinatorBotLoginCodeRequest(TargetUserId, EndDevices)` gives a new code,
  the earlier ones stop working, and with `EndDevices` the devices of the bot end and it is disconnected;
  `CoordinatorDeleteBotRequest` deletes a bot as `CoordinatorDeleteUserRequest` deletes a user. Deleting one keeps
  to the role hierarchy. A bot cannot manage bots, whatever its roles. A taken username is refused with
  `NameTaken`, a bot past `CoordinatorSettingsDTO.MaxBots` with `BotLimitReached`. The control panel can give a
  bot a login code as well, as for any user.
- **Logging in:** the bot logs in once with the code (`LoginCodeLoginDTO`), which adds its device key, and with
  `DeviceLoginDTO` from then on, sending the server password like any client. A bot has no recovery phrase,
  passwords, one-time codes or passkeys, so it cannot log in another way, and the requests of account security,
  device links and push tokens are refused with `InsufficientPermissions`.
- **Limits:** bots take no place among `MaxOnlineUsers` or `MaxUsers`; `MaxBots` limits them instead.
  `CoordinatorSettingsUpdateDTO.MaxBots` null keeps the limit, so clients that do not know it change nothing.
- **What a bot may do** comes from its roles and the overrides of the sessions, as for anyone: give it a role to
  let it into a channel or a voice session.
- **Presence:** a bot is never idle (`CoordinatorSetIdleRequest` is acknowledged and changes nothing). Its read
  position is kept as anyone's, so its own unread counts work, but clients leave bots out of the readers of a
  message.
- Clients mark bots with an icon next to the name, debug bots with an icon of their own.
- **Media:** a bot in a hybrid session receives no voices and no cameras of the others until it asks with
  `HybridSessionSetMediaSubscriptionRequest(Voices, Cameras)`; a person receives them from joining on, and may send the
  request too. A joined peer starts again from that default. See [Media of a peer](#media-of-a-peer).

## Validation

Every request field that comes from the user has a limit, and the client and the server check
the same limits:

- The constants are in `Limits`. String limits match the server database columns.
- The rules are standard `System.ComponentModel.DataAnnotations` attributes (`Required`,
  `StringLength`, `Range`) together with the protocol's own:

| Attribute | Accepts |
|-----------|---------|
| `EntityId` | An id of an existing entity: `1` or more |
| `DefinedEnum` | A declared member of the enum; blocks values like `(SessionType)99` |
| `NoControlCharacters` | Text without control characters; optionally with line breaks and tabs |
| `NotBlank` | Text that is not empty or whitespace |
| `HttpsUrl` | An absolute `https` URL |
| `GuidString` | A GUID written as text |
| `DTLSFingerprint` | Colon-separated hex pairs |
| `HexBytes(n)` | Exactly `n` bytes in hex |
| `Base64Bytes(n)` | Exactly `n` bytes in base64; overlong input is refused without decoding |
| `OneOf(...)` | One of a fixed set of strings, ignoring case |
| `ItemCount(min, max)` | A collection with that many items |

Use `ItemCount` for collections, never `Length` or `MaxLength`: those read `Count` by reflection
and are not trim-safe.

`MessageValidator.TryValidate` walks a message through the metadata of `ProtocolJsonContext`, not
by reflection. It checks the attributes of every property, then nested objects, collection items
and dictionary values, up to 8 levels deep. A type that implements `IValidatableObject` gets its
object-level rules checked once all its properties are valid; `NewChatMessageModel` uses this,
for example for "text or an attachment".

The client validates before sending (`Client.Api/CoordinatorGateway.Requests.cs`). An invalid
request then fails at once and never reaches the server, which would answer `InvalidRequest`.

## HTTP endpoints

Some traffic does not fit the socket. The coordinator serves it over HTTP on the same address and
port.

**Media** (`MediaEndpoints`). Every request carries the media token as a bearer token. The client
gets the token with `MediaTokenRequest`; it is short-lived and requested again when it expires or
an endpoint answers 401.

| Path | Use |
|------|-----|
| `/media/uploads` | Uploads by the tus protocol 1.0.0. `Upload-Metadata` keys are in `MediaUploadMetadata` (`chatId`, `mimeType`, `kind`) |
| `GET /media/images/{id}?variant=original\|preview` | An image of a chat message (`ChatImageFileDTO`); byte ranges supported |
| `GET /media/files/{id}` | A file of a chat message, to be saved; byte ranges supported, so a video plays while it downloads |
| `GET /media/files/{id}?variant=preview` | The frame a video is shown with, when `ChatVideoFileDTO.HasPreview` says it has one. The sender uploads it as `imagePreview` and names it in `NewChatFileModel.PreviewUploadId` |
| `GET /media/avatars/{id}` | A user avatar; a new avatar has a new id, so a fetched one never changes |
| `GET /media/link-previews/{id}` | The image of a link preview; a preview never changes, so a fetched one stays valid |

**Push** (`PushEndpoints`). A device answers a notification without a connection, using the reply
token it got on registering. Bodies are serialized with the same context.

| Path | Body | Use |
|------|------|-----|
| `POST /push/reply` | `PushReplyRequest` | Sends a text message to a chat |
| `POST /push/read` | `PushMarkReadRequest` | Moves the read position, like "Mark as read" |
| `POST /push/call/decline` | `PushDeclineCallRequest` | Declines a call ringing for the user, like "Decline" of an incoming call |

All answer 204 on success, 400 for an invalid body, 401 for an unknown token, 403 when the user
may not write there, 404 for a chat that does not exist and 429 for too many requests. Declining a
call answers 204 also when the call has already ended, 403 when it does not ring for the user or was
answered on another device, and 404 for a call the server does not know.

## Versioning

`ProtocolVersion.Current` must change whenever old clients or servers can no longer read the
messages: a field removed or renamed, a type changed, an enum member renumbered. A new request
does not need it, since older servers answer it with `UnsupportedRequest`. `MinSupported` is the oldest client version the server still serves.

The current protocol version and minimum supported version are both 3. Clients using earlier
versions are rejected during the WebSocket upgrade with 426 Upgrade Required.

Protocol 3 was still being shaped while pre-release builds went out: some of them announce 3
with an earlier schema, others 4, 5 or 6. Every feature described below is part of protocol 3,
those pre-releases are not supported and will be withdrawn. Once a release ships protocol 3,
the next breaking change raises the version to 4.

So that no such change goes unnoticed, `ProtocolSchemaTests` describes the whole schema as text.
The description contains every type reachable from `BaseMessage`, `PushReplyRequest`,
`PushMarkReadRequest` and `PushDeclineCallRequest`, with property types, `$type` discriminators and enum numbers. The test
compares it with `Shared.Tests/protocol-schema.txt`:

```
version 1
ApproveUserRequest.SessionId: Int32
BaseMessage <- "ApproveUserRequest": ApproveUserRequest
SessionType = enum Undefined=0, Chat=1, Hybrid=2, Voice=3
...
```

When the schema differs, the test fails and writes `protocol-schema.received.txt` next to the
snapshot (git ignores it). Then:

1. Decide whether the change is breaking. Adding an optional field that old readers can ignore
   usually is not. Adding a request is not either: an older server answers it with
   `UnsupportedRequest`, and the client tells the user the server is outdated. A field of an existing
   request that changes what it does is, when ignoring it would be wrong (an older server would
   silently do the old thing). Removing or renaming anything, changing a type or renumbering an enum
   member always is.
2. If it is, raise `Current`. Raise `MinSupported` too once the server stops serving the old
   version.
3. Replace `protocol-schema.txt` with the received file and commit it with the change.

## Adding a message

1. Write the record in the folder of its area. Derive from the area's base (`CoordinatorRequest`,
   `HybridSessionRequest`, ...). For a request, add a `ToResponse(...)` method.
2. Register it in `BaseMessage.cs` with
   `[JsonDerivedType(typeof(X), typeDiscriminator: "X")]`. Write the discriminator as a string, not
   `nameof(X)`: it is part of the protocol and must not follow a rename of the class.
   `BaseMessageRegistrationTests` fails for an unregistered concrete type or a duplicate.
3. Put limits on every string and collection of a request, including nested DTOs and every
   derived type a polymorphic property can hold. `EveryStringAndCollection_InARequest_HasASizeLimit`
   finds the ones you missed. Add `EntityId` to ids and `DefinedEnum` to enums.
4. Add typical valid and invalid instances to `MessageValidatorTests` when the rules are not
   trivial.
5. Run the tests and handle the schema snapshot as described in [Versioning](#versioning).
6. Update the client submodule and implement the server side. Both must be built from the same
   Shared commit.

## Sending messages

`SendMessageRequest(ChatId, Message)` stores a new message and broadcasts it as
`ChatSessionMessageAddedNotification`, to its author's devices too, and then answers with
`SendMessageResponse`, which carries the stored message in `Message`.

A client shows the message in the chat at once, before the server has it. To tell the stored copy from
the one it shows, it gives the message `NewChatMessageModel.ClientMessageId`, a GUID of its own, and
the server keeps it: `ChatMessageDTO.ClientMessageId` holds it in the notification, the response and
the history. A request that repeats the `ClientMessageId` of a message the same author already stored
in that chat stores nothing and sends no notification: it is answered with the stored message, so a
client can send again whatever it did not get an answer to (a lost answer, a reconnect, a restart).

All three fields are optional. Older clients send no `ClientMessageId`, and their messages are stored
every time they are sent; older servers ignore it and answer without `Message`.

## Forwarding messages

With the server feature `message-forwarding`, `ForwardMessageRequest(ChatId, SourceChatId, MessageId)` puts a
copy of a message into `ChatId` and answers with it in `ForwardMessageResponse.Message`. One request forwards one
message to one chat; `ClientMessageId` works as above. The sender needs ViewSessions in the source chat (and to
be its member when it is private), and in the other one what sending takes: ViewSessions, SendMessages, and
AttachFiles for a message with files.

- The text, the images, the files and the preview of the link go along; the reply, the reactions and the pin stay.
- The server copies the files, so the copy outlives the message. Without room for them it answers `StorageFull`.
- `ChatMessageDTO.ForwardedFromUserId` is the first author. The chat it came from is not told.
- The copy is not edited, and the mentions in its text notify nobody. System messages are not forwarded.
- Who blocked the first author gets no push of the copy, and it is not counted as unread.

## Typing activity

`ChatTypingRequest(ChatId, IsTyping)` is acknowledged by `ChatTypingResponse`. The authenticated
sender must be connected and have ViewSessions and SendMessages in that chat. Activity is sent
only to users who can view the chat, as `ChatSessionUserTypingNotification(ChatId, UserId, IsTyping)`.
It is transient: no database writes, history revisions or push notifications. Clients send an active
pulse at most once every two seconds while the input changes, then send false after five seconds
without changes, when the input is cleared, or when closing the chat.
Switching chat views does not stop or renew activity. Receivers also expire activity
five seconds after the last pulse, clear it on an incoming message from that author, and ignore
activity from their own user (including other devices).

## Message reactions

`SetMessageReactionRequest(ChatId, MessageId, Emoji, IsAdded)` sets or removes the authenticated
sender's reaction and is acknowledged by `SetMessageReactionResponse`.
`ChatReactionEmoji.All` supplies the eight default quick choices. A reaction may be any single
Unicode Emoji 16.0 sequence accepted by `ChatReactionEmoji.IsSupported`, including skin tones,
joined emoji, flags and keycaps. Fully qualified, minimally qualified and unqualified forms are
accepted and preserved as submitted; standalone components, plain text and multiple emoji are
rejected. The existing 32 UTF-16 code unit limit remains in place. The sender needs ViewSessions
and SendMessages in that chat. Archived and read-only chats and system, deleted or read-only
messages reject changes. Repeating the same
state does not write a revision or broadcast another update. A user can react with multiple emoji.

Changes persist in the existing reaction rows, advance the chat revision and broadcast the existing
`ChatSessionMessageEditedNotification` with the full message. They do not alter the text or EditTime.
History and incremental synchronization include reactions as before; no database migration is needed.

## Link previews

A message shows a preview of the first web address in its text, as `ChatLinkPreviewDTO`: the site
name, title, description and an image of the page. Client and server find the address with the same
`ChatLinks.PreviewTarget`.

The server makes previews. A sent or edited message is stored and broadcast at once; the server then
fetches the page in the background and puts the preview into the message as an ordinary change (a
new revision, no `EditTime`). Pages are cached by address for a day, so the same link in another
message or chat is not fetched again.

The composer asks for the preview of the address being typed with
`ChatLinkPreviewRequest(ChatId, Url)`, answered by `ChatLinkPreviewResponse(Preview)`; `Preview` is
null when the page has nothing to show or cannot be fetched. It needs the rights to send messages
there. A message sent with the same address then carries the preview from the cache.

The author can send a message without its preview (`NewChatMessageModel.IsLinkPreviewDisabled`) and
turn it off or back on when editing (`EditMessageRequest.IsLinkPreviewDisabled`, null leaves it as it
was). `ChatMessageDTO.IsLinkPreviewDisabled` tells that it was turned off.

The server fetches only http and https on ports 80 and 443, never addresses of its own networks
(loopback, private, link-local and similar ranges, checked on every connection and redirect), with
a short timeout and limits on the size of the page and the image.

## Pinned messages and history windows

`SetMessagePinnedRequest(ChatId, MessageId, IsPinned)` requires `ViewSessions` and
`ManageMessages` in the chat. Repeating the current state is harmless; at most 100 messages
may be pinned in a chat. Archived chats and system messages cannot be pinned. Read-only
chats still allow moderators to manage pins. `PinnedAt` and `PinnedByUserId` describe
the current pin; both are null after unpinning. Pin changes increment the chat revision and
use the existing message-edited notification, without changing `EditTime` or sending a push.
Deleting a message clears its pin.

`ChatPinnedMessagesRequest(ChatId)` returns the full independently loaded pin list and its
revision. `ChatHistoryWindowRequest(ChatId, MessageId, Direction, Take)` returns up to `Take`
live messages in ascending ID order. `Around` includes the live target, with half the page
before it and the remaining messages after it. `Before` and `After` exclude the cursor and
can continue from a soft-deleted cursor. All targets and cursors must belong to the chat.
`HasOlder` and `HasNewer` describe the returned page boundaries. Both reads require view
access. Window responses are serialized with writes in that chat, so revision and boundaries
refer to the same state.

Clients keep a historical window separate from their contiguous cached tail. Live messages
beyond an unfilled gap update the cache and unread indicator; they are not appended to the
historical window. Returning to latest replaces the visible window with the current tail.

## Chat commands

When a new message starts with `/roll` or `/flip`, the server validates and executes the command
once, before persistence and the existing message-added notification. `/roll` defaults to 1–100;
`/roll minimum-maximum` accepts inclusive bounds from 1 to 1000. `/flip` has no arguments.
Invalid arguments return `InvalidValue` without storing a message. Unknown commands remain text.

`ChatTextContentDTO.CommandResult` is optional, server-owned metadata (`Kind`: Roll=1, Flip=2;
`Minimum`, `Maximum`, `Value`). Flip uses 0=heads, 1=tails. Client-supplied results are ignored.
`Text` contains a readable fallback with the resolved result for replies, previews and exports.
Command messages cannot be edited; deletion, replies, attachments, pins and reactions keep their
existing behavior. History and cache preserve the outcome. Clients animate only a newly received
message, once, and show the stored outcome immediately for history, sync and pinned copies.

## Personal chats and groups

`ChatSessionDTO.Kind` distinguishes `ServerChannel` (0), `Direct` (1), and `Group` (2).
Personal conversations belong to the coordinator and never enter the shared session category layout.
`MemberIds` is persistent membership, independent of online presence and viewer subscriptions.
Only members receive the conversation, its messages, read state, typing, or media. Server role
administration does not grant access to a personal conversation.

Use `CreateSessionRequest` with `ChatSessionCreateData.Kind` and `MemberIds` for conversations.
The authenticated sender is included automatically. A direct conversation has exactly two members;
creation for an existing unordered pair returns that conversation, including for simultaneous requests.
Groups initially require at least two members and allow up to 100. Group names need not be unique.
Creation of personal conversations does not require `CreateSessions`.

`ChangeChatSessionSettingsRequest` updates the name and description of a server chat channel and requires `ManageSessions`.
The server broadcasts `ChatSessionReconfiguredNotification` after saving the name. Private groups
continue to use `ChangeGroupRequest`; direct chats cannot be renamed.

`ChangeGroupRequest` replaces the name, membership and owner, and requires the current group owner.
The new owner must be a member, and member ids must not repeat. `LeaveGroupRequest(SessionId)` removes
the sender; an owner gets `Conflict` and must transfer ownership or delete the group first. Added members see the existing history. Removing a member
immediately revokes access and removes the conversation from that member's live list.

`ChatSessionDTO.LastMessage` contains the latest nondeleted message, or `null` for an empty chat.
It is included in the initial session list and refreshed through `ChatSessionReconfiguredNotification`
when the latest message is sent, edited, or deleted. Deletion restores the previous nondeleted message.
Consumers can render text or attachment previews without fetching each chat's history. The last
message carries its author, sent time, ID and revision using the existing message DTO.

## System chat messages

System events use the existing `ChatMessageDTO`, history, incremental revisions, last-message preview
and `ChatSessionMessageAddedNotification`. `IsSystem` and `IsReadOnly` are true; the sender is the
server system user (-1). Clients cannot create these messages through `NewChatMessageModel`.

Optional `SystemContent` contains `Kind` (`MemberAdded`=1, `MemberRemoved`=2, `MemberLeft`=3,
`CallStarted`=4, `CallEnded`=5), `ActorUserId`, `SubjectUserId` and `CallId`. Member events identify
the affected user; call events identify the call by GUID. A server-ended call may have no actor.
Clients should localize the structured event; `TextContent.Text` supplies a readable fallback.
Older stored system messages may have no `SystemContent`.

Successful group membership changes append one message per added/removed member, or a
`MemberLeft` message for voluntary departure. Membership and messages commit atomically.
Unchanged membership and rejected changes create no messages. Initial group creation does not
append membership-change messages. Removed users lose access before notifications are delivered.
System messages cannot be edited, deleted, pinned or reacted to and do not generate message push
notifications. Read-only chat settings do not suppress server events.

The server-only `IChatSessionManager.AddCallSystemMessageAsync` entry point records call start/end
events using the same storage and delivery path. The call lifecycle must invoke it after a successful
transition and ensure each transition is recorded once; calls invoke this entry point as described below.

## Calls in direct chats and groups

`ChatCallRequest(ChatId, CallId, Action, TargetUserId?)` drives one call per Direct or Group chat. Calls
require chat membership independently of server roles, and the sender must be connected.

- **Start** opens a call and joins the sender to it at once; every other member is rung for 45 seconds. The
  caller generates one nonempty GUID and reuses it on retries. Starting while the chat already has a running
  call joins that call instead.
- **Join** enters the running call; answering a ring is a join. Members join late at any time while the call
  lives, including members added to the group after it started.
- **Decline** turns down one's own ring; the call goes on.
- **Leave** hangs up on the selected device.
- **Ring** calls `TargetUserId` again, or without it every member not in the call; only a member in the call
  may ring, and the target rings for another 45 seconds.

Joining a call leaves any voice session or other call the user was in. A user takes part from one device;
joining from another device returns `CallAnsweredElsewhere`. An action on a call the server does not know
returns `CallNotFound`. The call lives while anyone is in it, a caller left alone stays, and it ends when the
last member leaves. Members removed from a group leave its call.

`ChatCallResponse.Call` and `ChatCallChangedNotification.Call` carry Active or Ended, the caller, creation
time, `StartedAt` (when a second member first joined), the outcome and `Participants`: each member that was
rung or joined, as Ringing, Joined, Declined, Missed or Left. Notifications go to every connection of every
member, so clients show running calls and offer to join; `IsSelectedDevice` and `Session` are computed per
connection, and only the connection taking part gets the session. A reconnecting member receives the running
calls of their chats. Connection identifiers never cross the protocol boundary. Ended call IDs are retained
for harmless retries.

The call runs in a runtime hybrid media session under the chat ID, omitted from channel lists, on the existing
SFU/WebRTC transport. Its capacity is the size of the chat. Only the selected connections of joined members may
join it or send media requests. Members in the call may speak, send video and share their screen. The owner of
a group may kick a member from its call; the member stays in the group and may join again. Disconnecting the
selected device leaves the call; a graceful server shutdown ends it. Calls are transient and do not resume
after a coordinator connection is lost. Losing an SFU node follows existing media recovery.

Clients show rings in FlowRate's notification system with Join and Decline actions. Joining, declining or
timeout dismisses the ring on all devices of that member. Only rung members hear the ringing signal, which
respects notification muting and repeats until the ring resolves. Android also receives encrypted
high-priority FCM data pushes on every registered device of a rung member, including when disconnected. Call
pushes carry callId, callState (0 while that member rings, otherwise not ringing), recipientId, expiresAt and,
for groups, the group name as the title, with a 45-second transport TTL. Android shows a system call
notification with Join and Decline actions while the app is in the background. An action opens the app,
reconnects the saved recipient account using its normal authentication/certificate flow, and submits the
call action over the authenticated connection. Non-ringing pushes dismiss the notification; expired or
reordered rings are ignored. `POST /push/call/decline` declines one's own ring without starting the app.
Push delivery requires configured FCM/relay and a registered device.

Starting appends CallStarted with the caller as actor. The end appends CallEnded with CallEndReason:
Completed when another member joined (with CallDurationSeconds from StartedAt), otherwise Declined when
every rung member declined, Missed when the rings timed out, Cancelled when the caller left while members
still rang, and Disconnected when the server ended it. The DirectCallOutcomes server migration adds nullable
outcome and duration columns to ChatMessages; existing system messages remain readable. Clients localize the
stored outcome.

## Server database information

`CoordinatorSettingsResponse.DatabaseProvider` is the read-only database name (`SQLite` or
`PostgreSQL`), read from the server's database configuration. It is separate from the editable
coordinator settings and is not accepted by `CoordinatorUpdateSettingsRequest`. It contains no
connection string, host, credentials or database path. The existing ViewCoordinatorSettings
permission guards the response. Clients must handle null or missing values from earlier servers.
This optional response field and the expanded reaction acceptance remain part of protocol 3.

## Attachments

A message carries one list, `ChatMessageDTO.Files`, of `ChatFileDTO`. The base type is a plain file, only downloaded
from `/media/files/{id}`. A kind shown in the chat is a derived type with its own `$type`: `ChatImageFileDTO`
("Image", served from `/media/images/{id}`, with its size, thumbnail and description) and `ChatVideoFileDTO`
("Video", with its size, length and frame). The base type is concrete and the hierarchy ignores unknown discriminators
(`IgnoreUnrecognizedTypeDiscriminators`): a reader that does not know a newer kind, such as a future audio file, reads it
as a plain file, so the message survives and a new kind needs no protocol version. The ids of images and files come from
separate stores, so the kind and the id together name an attachment. The server lists images first.

A new message sends `NewChatMessageModel.Files` the same way: `NewChatFileModel`, and `NewChatImageModel` for an image
with its reduced copy as `PreviewUploadId` (required for an image).

## Sessions have no owners

A voice session has no host: creating it gives no right in it. Managing, kicking and approving come only from roles
(`ManageSessions`, `KickMembers`, `ApproveMembers`). In a session with `IsApprovalRequired`, users with `ApproveMembers`
there come in at once and the rest wait. A group has an owner, `ChatSessionDTO.OwnerUserId` (`ChangeGroupRequest.OwnerUserId`
passes it on), who alone changes its members and name; private chats do not depend on roles.

## Media of a peer

`HybridSessionPeerMediaChangedNotification` tells that a peer started or stopped its microphone, camera or screen
(`Source`, `IsActive`). A started track goes to each listener with the `Inbound` to consume; a started screen share or
camera is first announced to everyone without one, a screen share with `HasAudio`. A stop goes to everyone, with
`InitiatorUserId` when someone else stopped it. `PeerDTO.IsScreenShareActive` and `PeerDTO.IsVideoShareActive` (the
camera) give the same state to whoever sees the session later.

Who receives the voices and cameras is set with `HybridSessionSetMediaSubscriptionRequest`: a person from joining on,
a bot only after asking. Asking for a kind sends the tracks of that kind already running as
`HybridSessionPeerMediaChangedNotification` with their `Inbound`, and the later ones as to anyone. Giving one up drops
its inbounds on the SFU without a notification: the client stops them itself once answered. Screen shares and their
sound are watched apart, with `HybridSessionSetScreenShareWatchRequest`, by bots as by persons.

`PeerDTO.IsListening` and `HybridSessionPeerListeningChangedNotification` tell that a peer receives media of the
session: an inbound of a voice or a camera (paused only while the client gets ready counts), or of a screen share or
its sound it watches (one paused after watching or after the share stopped does not). The server sets it from what
the SFU sends, so a client cannot hide it. Clients show it on bots only, as a recording mark: a person receives the
voices all the time.

## Drawing on a shared screen

With the server feature `screen-drawing` the viewers of a screen share draw on it. The lines are not part of the
picture: clients show them over it and let them fade by themselves. The server keeps none.

Who shares lets the viewers draw with `HybridSessionSetScreenDrawingRequest(SessionId, IsAllowed, ForbiddenUserIds)`, which
is `MediaNotActive` without a running share. It carries the whole state each time. Everyone in the session gets
`HybridSessionScreenDrawingChangedNotification`, and whoever comes later `PeerDTO.IsScreenDrawingAllowed`. A forbidden user
alone is told, with `HybridSessionScreenDrawingForbiddenNotification`, and again on each start of watching. All of it ends
with the share. A restart (`IsRestarting`) keeps it, so a client sends the state after every start, also when it is off.

A viewer sends the points of a line with `HybridSessionDrawRequest` about every 50 ms, which the one who shares and the
other viewers get as `HybridSessionDrawnNotification`:

- `Points` are triples `x, y, t`: the place in the picture from 0 to 10000 and the milliseconds since the line was
  begun. At most 32 points in a message; a line of one point is a mark.
- `StrokeId` is the same in all parts of a line.
- `Style` is how the line looks, null for the usual. Clients do not use it yet.

The request has no answer when it is well formed. The server drops it silently when drawing is off, the sender does
not watch the share, is forbidden to draw or blocked by who shares, or sends more than 25 in a second. A receiver whose
connection is behind misses some parts.

## Server restarts

`ServerRestartNotification(Reason, At, Message)` warns that the server goes down: `Restart`, `Update` or `Shutdown`.
With `At` it is a warning an administrator announced in the panel; it is also sent after `CoordinatorInfoRequest` to
whoever connects while it stands, until its time has passed. `ServerRestartCancelledNotification` calls it off;
an announcement that has run out is dropped without it. A restart at once comes with no warning before the notice
that the server goes down. Without `At` the server is going
down now and closes the connection. A plain stop of the process tells the announced reason, or `Restart` without one,
since the server cannot know whether it comes back. Clients reconnect on their own for every reason but `Shutdown`, and
compare `CoordinatorSessionDTO.ServerVersion` after a reconnect to tell that the server was updated.

