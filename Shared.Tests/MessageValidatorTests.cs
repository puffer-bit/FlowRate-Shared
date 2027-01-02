using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Shared.Enums;
using Shared.Enums.WebRTC;
using Shared.Models;
using Shared.Models.DataTransferObjects;
using Shared.Models.DataTransferObjects.ChatSession.Messages.Content;
using Shared.Models.Media.Transport;
using Shared.Models.Requests;
using Shared.Models.Requests.Auth;
using Shared.Models.Requests.Coordinator;
using Shared.Models.Requests.Coordinator.Devices;
using Shared.Models.Requests.Coordinator.Security;
using Shared.Models.Requests.SessionActions.ChatSession;
using Shared.Models.Requests.SessionActions.ChatSession.Models;
using Shared.Models.Requests.SessionActions.Generic;
using Shared.Models.Requests.SessionActions.Generic.Models;
using Shared.Models.Requests.SessionActions.Generic.Models.SessionData;
using Shared.Models.Requests.SessionActions.HybridSession;
using Shared.Validation;
using Xunit;

namespace Shared.Tests;

public class MessageValidatorTests
{
    [Fact]
    public void Av1SessionCanBeCreatedAndUpdated()
    {
        var media = new HybridMediaSettingsDTO
        {
            CameraCodec = WebRTCVideoCodecs.AV1,
            ScreenCodec = WebRTCVideoCodecs.AV1
        };
        Assert.True(MessageValidator.TryValidate(new CreateSessionRequest(new CreateSessionModel("Room",
            new HybridSessionCreateData(WebRTCEngine.Mediasoup, 10, Media: media))), out _));
        Assert.True(MessageValidator.TryValidate(
            new ChangeHybridSessionSettingsRequest(1, "Room", 10, false, media), out _));
    }

    // Types whose fields get limits once they can be sent; none now
    private static readonly HashSet<Type> PendingMediaTypes = [];

    private static readonly Assembly SharedAssembly = typeof(BaseMessage).Assembly;

    public static TheoryData<Type> ConcreteRequestTypes()
    {
        var data = new TheoryData<Type>();
        foreach (var type in SharedAssembly.GetTypes()
                     .Where(t => typeof(Request).IsAssignableFrom(t) && !t.IsAbstract)
                     .OrderBy(t => t.FullName))
            data.Add(type);
        return data;
    }

    [Theory]
    [MemberData(nameof(ConcreteRequestTypes))]
    public void EveryStringAndCollection_InARequest_HasASizeLimit(Type requestType)
    {
        var unbounded = new List<string>();
        var visited = new HashSet<Type>();
        CollectUnbounded(requestType, requestType.Name, unbounded, visited);

        Assert.True(unbounded.Count == 0, "No size limit on: " + string.Join(", ", unbounded));
    }

    [Theory]
    [MemberData(nameof(ConcreteRequestTypes))]
    public void Validator_HandlesEmptyRequestsWithoutThrowing(Type requestType)
    {
        var request = RuntimeHelpers.GetUninitializedObject(requestType);

        MessageValidator.TryValidate(request, out _);
    }

    [Fact]
    public void TypicalRequests_AreValid()
    {
        object[] requests =
        [
            new LoginChallengeRequest(),
            new LoginRequest("secret", new DeviceLoginDTO(Guid.NewGuid(), new string('s', 86))),
            new LoginRequest(null, new RegisterLoginDTO(new NewDeviceDTO(Key), new RecoveryKeysDTO(Key, Key)),
                new DeviceInfoDTO("desk", "Linux", "0.8.0")),
            new LoginRequest(null, new RecoveryLoginDTO(new NewDeviceDTO(Key, IsTemporary: true), Key, new string('s', 86))),
            new LoginRequest(null, new UsernameLoginDTO(new NewDeviceDTO(Key), "alice")),
            new LoginRequest(null, new LoginCodeLoginDTO(new NewDeviceDTO(Key), "ABCD-EFGH-JKMN")),
            new LoginProofRequest("secret", "123456"),
            new DeviceLinkStartRequest(null, new NewDeviceDTO(Key)),
            new DeviceLinkStartRequest(null, new NewDeviceDTO(Key), null, "ABCD-EFGH-JKMN"),
            new DeviceInviteRequest(),
            new AccountDevicesRequest(),
            new AccountDeviceRevokeRequest(null),
            new LogoutRequest(),
            new DeviceLinkInfoRequest("ABCD-EFGH"),
            new DeviceLinkApproveRequest("ABCD-EFGH", true),
            new UserRecoveryKeyResetRequest(new UserSecurityProofDTO("secret", null), new RecoveryKeysDTO(Key, Key)),
            new UserDeleteAccountRequest(null),
            new CoordinatorUserRelationsRequest(),
            new CoordinatorSetContactRequest(2, true),
            new CoordinatorSetBlockedRequest(2, false),
            new CoordinatorReportMessageRequest(3, 4, ReportReason.Spam),
            new CoordinatorReportUserRequest(2, ReportReason.Other, "first line\nsecond line"),
            new CoordinatorReportsRequest(),
            new CoordinatorSetReportClosedRequest(5, true),
            new CoordinatorDeleteReportedMessageRequest(5),
            new UserDeleteAccountRequest(new UserSecurityProofDTO("secret", "123456")),
            new UserSecurityInfoRequest(),
            new UserSetPasswordRequest(new UserSecurityProofDTO("old secret", "123456"), "new secret"),
            new UserSetPasswordRequest(null, null),
            new UserTwoFactorEnableRequest("123456"),
            new UserPasskeyRegisterRequest("YubiKey", "{\"id\":\"AQ\"}"),
            new UserPasskeyDeleteRequest(null, 3),
            new CoordinatorUserInfoRequest([1, 2, 3]),
            new CoordinatorChangeUsernameRequest("alice"),
            new CoordinatorSetAvatarRequest(new string('a', Limits.MediaUploadIdLength * 2)),
            new CoordinatorSetAvatarRequest(null, 7),
            new RegisterPushTokenRequest("token", PushPlatform.Android, new string('a', Limits.PushKeyIdLength * 2),
                Convert.ToBase64String(new byte[Limits.PushKeyLength])),
            new UnregisterPushTokenRequest("token"),
            new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData(WebRTCEngine.Mediasoup, 10))),
            new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData(WebRTCEngine.Mediasoup, 10,
                Media: new HybridMediaSettingsDTO { CameraCodec = WebRTCVideoCodecs.H264, IsAudioNackEnabled = true }))),
            new ChangeHybridSessionSettingsRequest(1, "Room", 10, false, new HybridMediaSettingsDTO()),
            new CreateSessionRequest(new CreateSessionModel("Chat", new ChatSessionCreateData("About\nus"))),
            new CreateSessionRequest(new CreateSessionModel("Chat", new ChatSessionCreateData())),
            new KickFromSessionRequest(1, 2, "spam"),
            new SessionInfoRequest(null),
            new CreateSessionRequest(new CreateSessionModel("Room", new ChatSessionCreateData(), CategoryId: 3)),
            new CreateSessionCategoryRequest("Voice rooms"),
            new RenameSessionCategoryRequest(1, "Games"),
            new DeleteSessionCategoryRequest(1),
            new MoveSessionRequest(1, null, 0),
            new MoveSessionRequest(1, 2, 5),
            new MoveSessionCategoryRequest(1, 0),
            new ChatSessionHistoryPageRequest(1, null, 50),
            new ChatSessionHistoryPageRequest(1, 7, 50),
            new ChatSessionChangesRequest(1, 0, 50),
            new ChatReadStatesRequest(),
            new ChatMarkReadRequest(1, 2),
            new ChatMessageReadersRequest(1, 2),
            new ChatTypingRequest(1, true),
            new HybridSessionSetScreenDrawingRequest(1, true),
            new HybridSessionSetScreenDrawingRequest(1, true, [2, 3]),
            new HybridSessionDrawRequest(1, 2, 1, [0, Limits.StrokeCoordinateMax, 0]),
            new HybridSessionDrawRequest(1, 2, 1, [5000, 5000, 0, 5040, 4980, 16],
                new StrokeStyleDTO { Color = "#4FC3F7", Width = 4, Kind = (StrokeKind)200 }),
            new ChatTypingRequest(1, false),
            new EditMessageRequest(1, 2, "fixed\ttypo"),
            new ForwardMessageRequest(1, 2, 3),
            new ForwardMessageRequest(1, 1, 3) { ClientMessageId = Guid.NewGuid() },
            new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, TextContent = new ChatTextContentDTO { Text = "hi" }, ReplyToMessageId = 5 }),
            new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "b")] }),
            new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [File("c", "notes.txt")] }),
            new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "b"), File("c")] }),
            new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, TextContent = new ChatTextContentDTO { Text = "hi" }, ClientMessageId = Guid.NewGuid() }),
            new MediaTokenRequest(),
            new HybridSessionJoinRequest(1) { ClientEpoch = Guid.NewGuid().ToString("N") },
            ConnectTransport(new DTLSFingerprint { Algorithm = "sha-256", Fingerprint = "AB:CD:EF:01" })
        ];

        foreach (var request in requests)
            Assert.True(MessageValidator.TryValidate(request, out var errors), $"{request.GetType().Name}: {string.Join("; ", errors)}");
    }

    // The ids are padded to the length of an upload id, so a test names them by their first digits
    private static NewChatImageModel Image(string upload, string preview, string? uploadId = null, int width = 640,
        string fileName = "photo.jpg") => new()
    {
        UploadId = uploadId ?? upload.PadRight(Limits.MediaUploadIdLength * 2, '0'),
        PreviewUploadId = preview.PadRight(Limits.MediaUploadIdLength * 2, '0'),
        FileName = fileName,
        Width = width,
        Height = 480
    };

    private static NewChatFileModel File(string upload, string fileName = "notes.txt") => new()
    {
        UploadId = upload.PadRight(Limits.MediaUploadIdLength * 2, '0'),
        FileName = fileName
    };

    // Stands for a public key: only its length and characters are checked here
    private const string Key = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE";

    public static TheoryData<object, string> InvalidRequests() => new()
    {
        { new LoginRequest(null, new DeviceLoginDTO(Guid.Empty, "sig")), "DeviceId" },
        { new LoginRequest(null, new DeviceLoginDTO(Guid.NewGuid(), new string('s', Limits.SignatureMaxLength + 1))), "Signature" },
        { new LoginRequest(null, new UsernameLoginDTO(new NewDeviceDTO(new string('k', Limits.PublicKeyMaxLength + 1)), "alice")), "PublicKey" },
        { new LoginRequest(null, new UsernameLoginDTO(new NewDeviceDTO(Key), new string('u', Limits.UsernameMaxLength + 1))), "Username" },
        { new LoginRequest(null, new LoginCodeLoginDTO(new NewDeviceDTO(Key), new string('c', Limits.LoginCodeMaxLength + 1))), "Code" },
        { new LoginRequest(null, new RegisterLoginDTO(new NewDeviceDTO(Key), new RecoveryKeysDTO(Key, "bad\u0007key"))), "AccountPublicKey" },
        { new DeviceLinkInfoRequest(new string('c', Limits.LinkCodeMaxLength + 1)), "Code" },
        { new LoginRequest(null, new DeviceLoginDTO(Guid.NewGuid(), "sig"), new DeviceInfoDTO(new string('d', Limits.DeviceNameMaxLength + 1), "Linux", "0.8.0")), "Name" },
        { new LoginRequest(null, new DeviceLoginDTO(Guid.NewGuid(), "sig"), new DeviceInfoDTO("desk", "Linux", "bad\u0007version")), "AppVersion" },
        { new LoginRequest(null, new DeviceLoginDTO(Guid.NewGuid(), "sig"), new DeviceInfoDTO("desk", "Linux", "0.8.0", new string('o', Limits.OsVersionMaxLength + 1))), "OsVersion" },
        { new LoginRequest(null, new DeviceLoginDTO(Guid.NewGuid(), "sig"), new DeviceInfoDTO("desk", "Linux", "0.8.0", "Ubuntu", "x6\u00074")), "Architecture" },
        { new UserSetPasswordRequest(null, new string('p', Limits.PasswordMaxLength + 1)), "NewPassword" },
        { new UserTwoFactorSetupRequest(new UserSecurityProofDTO(null, "1234567")), "TwoFactorCode" },
        { new UserTwoFactorEnableRequest("12\u00073"), "Code" },
        { new UserPasskeyRegisterRequest("bad\u0007name", "{}"), "Label" },
        { new UserPasskeyRegisterRequest(null, new string('j', Limits.FIDO2CredentialJsonMaxLength + 1)), "CredentialJson" },
        { new UserPasskeyDeleteRequest(null, 0), "PasskeyId" },
        { new CoordinatorUserInfoRequest(Enumerable.Range(1, Limits.UserIdsMaxCount + 1).ToList()), "UserIds" },
        { new CoordinatorUserInfoRequest([]), "UserIds" },
        { new CoordinatorChangeUsernameRequest(new string('u', Limits.UsernameMaxLength + 1)), "Username" },
        { new CoordinatorChangeUsernameRequest("   "), "Username" },
        { new CoordinatorChangeUsernameRequest("bad\u0007name"), "Username" },
        { new CoordinatorSetAvatarRequest("xyz"), "UploadId" },
        { new CoordinatorSetAvatarRequest(new string('a', Limits.MediaUploadIdLength * 2 + 2)), "UploadId" },
        { new RegisterPushTokenRequest(new string('t', Limits.PushTokenMaxLength + 1), PushPlatform.Android, new string('a', Limits.PushKeyIdLength * 2), Convert.ToBase64String(new byte[Limits.PushKeyLength])), "Token" },
        { new RegisterPushTokenRequest("token", (PushPlatform)99, new string('a', Limits.PushKeyIdLength * 2), Convert.ToBase64String(new byte[Limits.PushKeyLength])), "Platform" },
        { new RegisterPushTokenRequest("token", PushPlatform.Android, "xyz", Convert.ToBase64String(new byte[Limits.PushKeyLength])), "KeyId" },
        { new RegisterPushTokenRequest("token", PushPlatform.Android, new string('a', Limits.PushKeyIdLength * 2), Convert.ToBase64String(new byte[Limits.PushKeyLength - 1])), "Key" },
        { new RegisterPushTokenRequest("token", PushPlatform.Android, new string('a', Limits.PushKeyIdLength * 2), "not base64!"), "Key" },
        { new UnregisterPushTokenRequest("  "), "Token" },
        { new CreateSessionRequest(new CreateSessionModel(new string('n', Limits.SessionNameMaxLength + 1), new ChatSessionCreateData())), "Name" },
        { new CreateSessionRequest(new CreateSessionModel("   ", new ChatSessionCreateData())), "Name" },
        { new CreateSessionRequest(new CreateSessionModel("bad\u0007name", new ChatSessionCreateData())), "Name" },
        { new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData(WebRTCEngine.Mediasoup, 0))), "Capacity" },
        { new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData(WebRTCEngine.Mediasoup, -1))), "Capacity" },
        { new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData(WebRTCEngine.Mediasoup, Limits.SessionCapacityMax + 1))), "Capacity" },
        { new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData((WebRTCEngine)99, 10))), "EngineType" },
        { new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData(WebRTCEngine.Mediasoup, 10, Media: new HybridMediaSettingsDTO { CameraCodec = WebRTCVideoCodecs.H265 }))), "CameraCodec" },
        { new CreateSessionRequest(new CreateSessionModel("Room", new HybridSessionCreateData(WebRTCEngine.Mediasoup, 10, Media: new HybridMediaSettingsDTO { AudioCodec = WebRTCAudioCodecs.G711 }))), "AudioCodec" },
        { new ChangeHybridSessionSettingsRequest(1, "Room", 10, false, new HybridMediaSettingsDTO { OpusPacketLossPercent = 101 }), "OpusPacketLossPercent" },
        { new ChangeHybridSessionSettingsRequest(1, "Room", 10, false, new HybridMediaSettingsDTO { VoiceJitterBufferMs = 5 }), "VoiceJitterBufferMs" },
        { new ChangeHybridSessionSettingsRequest(1, "Room", 10, false, null!), "Media" },
        { new KickFromSessionRequest(1, 2, new string('r', Limits.ReasonMaxLength + 1)), "Reason" },
        { new DeleteSessionRequest(0), "SessionId" },
        { new CreateSessionRequest(new CreateSessionModel("Room", new ChatSessionCreateData(), CategoryId: 0)), "CategoryId" },
        { new CreateSessionCategoryRequest(new string('n', Limits.SessionCategoryNameMaxLength + 1)), "Name" },
        { new CreateSessionCategoryRequest("  "), "Name" },
        { new RenameSessionCategoryRequest(1, "bad\u0007name"), "Name" },
        { new RenameSessionCategoryRequest(0, "Games"), "CategoryId" },
        { new DeleteSessionCategoryRequest(0), "CategoryId" },
        { new MoveSessionRequest(0, null, 0), "SessionId" },
        { new MoveSessionRequest(1, 0, 0), "CategoryId" },
        { new MoveSessionRequest(1, null, -1), "Index" },
        { new MoveSessionRequest(1, null, Limits.SessionLayoutIndexMax + 1), "Index" },
        { new MoveSessionCategoryRequest(1, -1), "Index" },
        { new ChatSessionHistoryPageRequest(1, 0, 50), "BeforeMessageId" },
        { new ChatSessionHistoryPageRequest(1, null, Limits.ChatHistoryMaxTake + 1), "Take" },
        { new ChatSessionChangesRequest(1, -1, 50), "AfterRevision" },
        { new ChatSessionChangesRequest(1, 0, 0), "Take" },
        { new ChatMarkReadRequest(1, 0), "MessageId" },
        { new ChatMessageReadersRequest(0, 2), "ChatId" },
        { new ChatMessageReadersRequest(1, 0), "MessageId" },
        { new ChatTypingRequest(0, true), "ChatId" },
        { new HybridSessionSetScreenDrawingRequest(1, true, Enumerable.Range(1, Limits.ScreenDrawingForbiddenMaxCount + 1).ToList()), "ForbiddenUserIds" },
        { new HybridSessionDrawRequest(1, 2, 0, [1, 1, 0]), "StrokeId" },
        { new HybridSessionDrawRequest(1, 2, 1, null!), "Points" },
        { new HybridSessionDrawRequest(1, 2, 1, []), "Points" },
        { new HybridSessionDrawRequest(1, 2, 1, [1, 1, 0, 1]), "Points" },
        { new HybridSessionDrawRequest(1, 2, 1, [Limits.StrokeCoordinateMax + 1, 1, 0]), "Points" },
        { new HybridSessionDrawRequest(1, 2, 1, [1, -1, 0]), "Points" },
        { new HybridSessionDrawRequest(1, 2, 1, [1, 1, Limits.StrokeTimeMaxMs + 1]), "Points" },
        { new HybridSessionDrawRequest(1, 2, 1, Enumerable.Repeat(1, (Limits.StrokePointsMaxCount + 1) * Limits.StrokePointSize).ToList()), "Points" },
        { new HybridSessionDrawRequest(1, 2, 1, [1, 1, 0], new StrokeStyleDTO { Color = "red" }), "Color" },
        { new HybridSessionDrawRequest(1, 2, 1, [1, 1, 0], new StrokeStyleDTO { Color = "#GG0000" }), "Color" },
        { new HybridSessionDrawRequest(1, 2, 1, [1, 1, 0], new StrokeStyleDTO { Width = Limits.StrokeWidthMax + 1 }), "Width" },
        { new ForwardMessageRequest(1, 0, 3), "SourceChatId" },
        { new ForwardMessageRequest(1, 2, 3) { ClientMessageId = Guid.Empty }, "ClientMessageId" },
        { new EditMessageRequest(1, 2, new string('t', Limits.ChatTextMaxLength + 1)), "Text" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1 }), "text or an attachment" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, TextContent = new ChatTextContentDTO { Text = "hi" }, ClientMessageId = Guid.Empty }), "ClientMessageId" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, TextContent = new ChatTextContentDTO { Text = "" } }), "Text" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "a")] }), "attached once" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "b"), Image("c", "B")] }), "attached once" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "b", uploadId: "not-hex")] }), "UploadId" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "b", width: 0)] }), "Width" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "b", fileName: " ")] }), "FileName" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = Enumerable.Range(0, Limits.ChatAttachmentsMaxCount + 1).Select(i => (NewChatFileModel)Image($"a{i:x}", $"b{i:x}")).ToList() }), "Files" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [new NewChatImageModel { UploadId = File("a").UploadId, FileName = "a.jpg", Width = 1, Height = 1 }] }), "reduced copy" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [Image("a", "b"), File("B")] }), "attached once" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [File("a"), File("A")] }), "attached once" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [File("a", "bad\u0001name")] }), "FileName" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [new NewChatFileModel { UploadId = File("a").UploadId, FileName = "a.mp4", PreviewUploadId = File("A").UploadId }] }), "attached once" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [new NewChatFileModel { UploadId = File("a").UploadId, FileName = "a.mp4", PreviewUploadId = "not-hex" }] }), "PreviewUploadId" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = [new NewChatFileModel { UploadId = "not-hex", FileName = "a.txt" }] }), "UploadId" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, Files = Enumerable.Range(0, Limits.ChatAttachmentsMaxCount + 1).Select(i => File($"a{i:x}")).ToList() }), "Files" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, TextContent = new ChatTextContentDTO { Text = "x" }, ScheduledAt = DateTimeOffset.UtcNow.AddYears(1) }), "ScheduledAt" },
        { new SendMessageRequest(1, new NewChatMessageModel { ChatId = 1, TextContent = new ChatTextContentDTO { Text = "x" }, ExpiresAt = DateTimeOffset.UtcNow.AddYears(5) }), "ExpiresAt" },
        { new HybridSessionJoinRequest(1) { ClientEpoch = "not-a-guid" }, "ClientEpoch" },
        { ConnectTransport(new DTLSFingerprint { Algorithm = "md5", Fingerprint = "AB:CD" }), "Fingerprints[0]" },
        { ConnectTransport(new DTLSFingerprint { Algorithm = "sha-256", Fingerprint = "<script>" }), "Fingerprints[0]" },
    };

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void InvalidRequests_AreRejected(object request, string expectedInError)
    {
        Assert.False(MessageValidator.TryValidate(request, out var errors));
        Assert.Contains(errors, error => error.Contains(expectedInError, StringComparison.OrdinalIgnoreCase));
    }

    private static HybridSessionConnectTransportRequest ConnectTransport(DTLSFingerprint fingerprint) =>
        new(1) { DTLSParameters = new DTLSParameters { Role = "client", Fingerprints = [fingerprint] } };

    private static void CollectUnbounded(Type type, string path, List<string> unbounded, HashSet<Type> visited)
    {
        if (!visited.Add(type) || PendingMediaTypes.Contains(type))
            return;

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            var propertyPath = $"{path}.{property.Name}";
            var bounded = property.GetCustomAttributes<ValidationAttribute>()
                .Any(a => a is StringLengthAttribute or ItemCountAttribute or OneOfAttribute);

            if (propertyType == typeof(string))
            {
                if (!bounded)
                    unbounded.Add(propertyPath);
                continue;
            }

            if (typeof(IEnumerable).IsAssignableFrom(propertyType))
            {
                if (!bounded)
                    unbounded.Add(propertyPath);

                var elementType = propertyType.IsArray
                    ? propertyType.GetElementType()
                    : propertyType.GetGenericArguments().FirstOrDefault();
                if (elementType != null)
                    CollectNested(elementType, propertyPath + "[]", unbounded, visited);
                continue;
            }

            CollectNested(propertyType, propertyPath, unbounded, visited);
        }
    }

    private static void CollectNested(Type type, string path, List<string> unbounded, HashSet<Type> visited)
    {
        if (type.Assembly != SharedAssembly || type.IsEnum)
            return;

        // A polymorphic property may hold any derived type, so each of them is checked
        foreach (var candidate in SharedAssembly.GetTypes().Where(t => type.IsAssignableFrom(t) && !t.IsAbstract))
            CollectUnbounded(candidate, path, unbounded, visited);
    }

    [Fact]
    public void EmptyGuids_AreRefused()
    {
        Assert.False(MessageValidator.TryValidate(
            new CoordinatorRevokeBanRequest(Guid.Empty), out _));
        Assert.False(MessageValidator.TryValidate(
            new CoordinatorRevokeBanRequest(Guid.NewGuid()) { RequestId = Guid.Empty }, out var errors));
        Assert.Contains(errors, error => error.Contains("RequestId"));
        Assert.True(MessageValidator.TryValidate(
            new CoordinatorRevokeBanRequest(Guid.NewGuid()), out _));
    }

    [Fact]
    public void Freeze_EndsOnlyAFreeze()
    {
        Assert.True(MessageValidator.TryValidate(new CoordinatorFreezeRequest(2, true), out _));
        Assert.True(MessageValidator.TryValidate(new CoordinatorFreezeRequest(2, true, DateTimeOffset.UtcNow.AddHours(1)), out _));
        Assert.True(MessageValidator.TryValidate(new CoordinatorFreezeRequest(2, false), out _));
        Assert.False(MessageValidator.TryValidate(new CoordinatorFreezeRequest(2, false, DateTimeOffset.UtcNow.AddHours(1)), out _));
        Assert.True(MessageValidator.TryValidate(new CoordinatorBanRequest(2, Shared.Enums.User.BanKind.Ip, "spam"), out _));
        Assert.False(MessageValidator.TryValidate(new CoordinatorBanRequest(2, Shared.Enums.User.BanKind.Ip, new string('a', 1001)), out _));
    }
}
