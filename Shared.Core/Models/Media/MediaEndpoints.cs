namespace Shared.Models.Media;

/// <summary>
/// The HTTP side of the coordinator, served on the same address and port as its web socket.
/// Every request carries the media token as a bearer token.
/// </summary>
public static class MediaEndpoints
{
    /// <summary>Uploads by the tus protocol, version 1.0.0.</summary>
    public const string Uploads = "/media/uploads";

    /// <summary>
    /// <c>GET {Images}/{id}?variant=...</c> returns an image of a message; byte ranges are supported.
    /// </summary>
    public const string Images = "/media/images";

    /// <summary>
    /// <c>GET {Files}/{id}</c> returns a file of a message, to be saved and not shown; byte ranges are supported.
    /// <c>GET {Files}/{id}?variant=preview</c> returns the frame a video is shown with, when
    /// <see cref="DataTransferObjects.ChatSession.Messages.Content.ChatVideoFileDTO.HasPreview"/> says it has one.
    /// </summary>
    public const string Files = "/media/files";

    /// <summary>
    /// <c>GET {Avatars}/{id}</c> returns the avatar a user has; <see cref="DataTransferObjects.UserDTO.AvatarUrl"/>
    /// holds this path. A new avatar has another id, so what was fetched once never changes.
    /// </summary>
    public const string Avatars = "/media/avatars";

    /// <summary>
    /// <c>GET {LinkPreviewImages}/{id}</c> returns the image of a link preview, by
    /// <see cref="DataTransferObjects.ChatSession.Messages.Content.ChatLinkPreviewDTO.Id"/>. A preview never
    /// changes, so what was fetched once stays valid.
    /// </summary>
    public const string LinkPreviewImages = "/media/link-previews";

    /// <summary>
    /// <c>GET {Reports}/{id}</c> returns an image kept with a report, for users who manage reports;
    /// <see cref="DataTransferObjects.ReportedFileDTO.PreviewUrl"/> holds this path.
    /// </summary>
    public const string Reports = "/media/reports";

    public const string VariantParameter = "variant";
    public const string VariantOriginal = "original";
    public const string VariantPreview = "preview";
}

/// <summary>
/// The keys of the tus <c>Upload-Metadata</c> header an upload is created with.
/// </summary>
public static class MediaUploadMetadata
{
    /// <summary>
    /// The chat the upload is meant for; it can be attached to a message of that chat only.
    /// An avatar has none.
    /// </summary>
    public const string ChatId = "chatId";

    public const string MimeType = "mimeType";

    /// <summary>
    /// <see cref="KindImage"/>, <see cref="KindImagePreview"/>, <see cref="KindFile"/> or <see cref="KindAvatar"/>.
    /// </summary>
    public const string Kind = "kind";

    public const string KindImage = "image";
    public const string KindImagePreview = "imagePreview";

    /// <summary>A file of any type, which a message carries to be downloaded.</summary>
    public const string KindFile = "file";

    /// <summary>A picture a user puts on their profile with <c>CoordinatorSetAvatarRequest</c>.</summary>
    public const string KindAvatar = "avatar";
}
