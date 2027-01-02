namespace Shared.Validation;

/// <summary>
/// Size limits of request fields, shared so the client can check input before sending and the
/// server rejects the same things. String limits match the server database columns.
/// </summary>
public static class Limits
{
    public const int PasswordMaxLength = 128;
    /// <summary>A P-256 SubjectPublicKeyInfo (91 bytes), base64url, with room to spare.</summary>
    public const int PublicKeyMaxLength = 256;
    /// <summary>A P-256 signature, r‖s (64 bytes), base64url.</summary>
    public const int SignatureMaxLength = 128;
    /// <summary>A one-time login code from the control panel, dashes included.</summary>
    public const int LoginCodeMaxLength = 32;
    /// <summary>The code a new device shows to be added to an account, dashes included.</summary>
    public const int LinkCodeMaxLength = 16;
    public const int DeviceNameMaxLength = 64;
    public const int DevicePlatformMaxLength = 32;
    public const int AppVersionMaxLength = 32;
    public const int OsVersionMaxLength = 64;
    public const int ArchitectureMaxLength = 16;
    public const int TwoFactorMaxLength = 6;
    public const int FIDO2FieldMaxLength = 4096;
    public const int FIDO2UserHandleMaxLength = 128;
    /// <summary>The JSON of a new passkey (attestation object and client data, base64url).</summary>
    public const int FIDO2CredentialJsonMaxLength = 16384;
    public const int PasskeyLabelMaxLength = 64;
    public const int UserIdsMaxCount = 100;
    public const int UsernameMaxLength = 32;
    public const int UserSearchMaxCount = 20;

    /// <summary>Contacts and blocked users of one user together.</summary>
    public const int UserRelationsMaxCount = 1000;

    public const int ReportCommentMaxLength = 1000;

    /// <summary>Open reports one user has a complaint in.</summary>
    public const int OpenReportsPerUserMaxCount = 20;

    public const int RoleNameMaxLength = 32;
    public const int RolesMaxCount = 100;
    public const int RoleColorMax = 0xFFFFFF;

    public const int SessionNameMaxLength = 50;
    public const int SessionCapacityMin = 1;
    public const int SessionCapacityMax = 100;
    public const int SessionDescriptionMaxLength = 500;
    public const int SessionCategoryNameMaxLength = 50;
    public const int SessionCategoriesMaxCount = 50;
    public const int SessionLayoutIndexMax = 1000;
    public const int UrlMaxLength = 2048;

    // The streams a client offers to send (OutboundOffer)
    public const int MidMaxLength = 32;
    public const int FormatParametersMaxLength = 512;
    public const int OfferedCodecsMaxCount = 32;
    public const int DecodedCodecsMaxCount = 16;
    public const int OfferedHeaderExtensionsMaxCount = 16;
    public const int RidsMaxCount = 4;
    public const int ScalabilityModeMaxLength = 16;
    public const int KeyFrameRequestDelayMinMs = 0;
    public const int KeyFrameRequestDelayMaxMs = 10_000;
    public const int JitterBufferMinMs = 20;
    public const int JitterBufferMaxMs = 2000;

    public const int ReasonMaxLength = 200;
    public const int BanReasonMaxLength = 1000;
    public const int GroupMembersMaxCount = 100;
    public const int PokeMessageMaxLength = 200;

    public const int ChatTextMaxLength = 4000;
    public const int ChatHistoryMaxTake = 100;
    public const int ChatAttachmentsMaxCount = 10;
    public const int ChatAttachmentDescriptionMaxLength = 500;
    public const int ChatImageMaxSide = 16384;
    public const int ChatImagePreviewMaxSize = 1024 * 1024;

    // What a coordinator may ask images to be compressed to
    public const int ChatImageCompressedSideMin = 320;
    public const int ChatImageQualityMin = 30;
    public const int ChatImageQualityMax = 100;

    // What a coordinator may ask videos to be compressed to: the shorter side, like 720 for 720p
    public const int ChatVideoCompressedSideMin = 240;
    public const int ChatVideoCompressedSideMax = 2160;
    public const int ChatVideoAudioKbps = 128;

    /// <summary>
    /// The video bitrate, in kbit/s, a video of <paramref name="shortSide"/> is compressed to at up to
    /// 30 frames per second: about 2.5 Mbit/s for 720p.
    /// </summary>
    public static int ChatVideoKbps(int shortSide) => (int)((long)shortSide * shortSide * 16 / 9 * 27 / 10_000);

    /// <summary>
    /// The highest average bitrate, sound included, the server takes of a video of <paramref name="shortSide"/>
    /// when it accepts only compressed ones: three times the compressed one, for 60 frames per second and
    /// encoders that overshoot.
    /// </summary>
    public static int ChatVideoMaxKbps(int shortSide) => ChatVideoKbps(shortSide) * 3 + ChatVideoAudioKbps * 2;
    public const int AvatarMaxSize = 1024 * 1024;
    public const int FileNameMaxLength = 255;
    public const int MimeTypeMaxLength = 100;

    // Longer texts of a page are cut by the server
    public const int LinkPreviewSiteNameMaxLength = 100;
    public const int LinkPreviewTitleMaxLength = 300;
    public const int LinkPreviewDescriptionMaxLength = 1000;

    // Bytes of the random id an upload is known by, written in hex
    public const int MediaUploadIdLength = 16;

    /// <summary>The image formats a message may carry.</summary>
    public static readonly IReadOnlyList<string> ChatImageMimeTypes =
        ["image/jpeg", "image/png", "image/webp", "image/gif"];
    public static readonly TimeSpan ChatMessageMaxDelay = TimeSpan.FromDays(30);
    public static readonly TimeSpan ChatMessageMaxLifetime = TimeSpan.FromDays(365);

    public const int ClientEpochMaxLength = 36;
    public const int ResumedInboundsMaxCount = 256;

    public const int ScreenDrawingForbiddenMaxCount = 1000;
    /// <summary>x, y and t of one point of a stroke.</summary>
    public const int StrokePointSize = 3;
    /// <summary>In one message; a client sends one about every 50 ms.</summary>
    public const int StrokePointsMaxCount = 32;
    public const int StrokeCoordinateMax = 10_000;
    public const int StrokeTimeMaxMs = 60 * 60 * 1000;
    public const int StrokeColorLength = 7;
    public const int StrokeWidthMax = 20;

    public const int DTLSFingerprintsMaxCount = 5;
    public const int DTLSAlgorithmMaxLength = 16;

    // sha-512 is 64 bytes written as colon-separated hex pairs
    public const int DTLSFingerprintMaxLength = 64 * 3 - 1;

    public const int SdpMaxLength = 64 * 1024;

    public const int PushTokenMaxLength = 512;

    // Bytes: an AES-256 key and the random id the device knows it by
    public const int PushKeyLength = 32;
    public const int PushKeyIdLength = 16;
    public const int PushKeyBase64Length = (PushKeyLength + 2) / 3 * 4;

    // Bytes of the token a device answers notifications with
    public const int PushReplyTokenLength = 32;

    public const int CoordinatorNameMaxLength = 100;
    public const int MOTDTextMaxLength = 2000;
    // The longest IPv6 address written out, with an IPv4 tail
    public const int IpAddressMaxLength = 45;
    public const int IpListMaxCount = 1000;
    public const int SFUNodesMaxCount = 100;

    public const int UnattachedUploadsMaxCount = 1000;
    public const int UnattachedUploadLifetimeMaxHours = 24 * 30;
    public const int MediaTokenLifetimeMaxMinutes = 24 * 60;

    public const int RequestRateCountMax = 1_000_000;
    public const double RequestRatePeriodMinSeconds = 0.001;
    public const double RequestRatePeriodMaxSeconds = 86_400;
    public const int RequestRejectionsMax = 1_000_000;
    public const int RequestRejectionWindowMaxSeconds = 86_400;
    public const int ConnectionsPerIpMax = 1_000_000;
}
