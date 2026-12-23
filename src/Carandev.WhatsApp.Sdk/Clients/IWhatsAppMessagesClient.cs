using Carandev.WhatsApp.Sdk.Models.Messages;
using Carandev.WhatsApp.Sdk.Models.Messages.Interactive;

namespace Carandev.WhatsApp.Sdk.Clients;

/// <summary>
/// Client for the WhatsApp Cloud API messages resource: send text, template, media, location, and
/// contacts messages via <c>POST /{phone_number_id}/messages</c>. Every method resolves its target
/// phone number id from a per-call <c>phoneNumberIdOverride</c> or, when omitted,
/// <see cref="WhatsAppOptions.PhoneNumberId"/>. All methods are non-throwing for Graph API-level
/// (HTTP 4xx/5xx) failures — outcomes are reported via <see cref="Result{T}"/>, never an exception.
/// Local validation failures (e.g. mutually exclusive media reference) throw synchronously, before
/// any HTTP request is sent.
/// </summary>
public interface IWhatsAppMessagesClient
{
    /// <summary>
    /// Sends a text message via <c>POST /{phone_number_id}/messages</c>.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="body">The message body.</param>
    /// <param name="previewUrl">Whether Meta should render a link preview for a URL found in <paramref name="body"/>.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    Task<Result<MessageResponse>> SendTextAsync(string to, string body, bool previewUrl = false, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends an approved template message with optional send-time parameter values via
    /// <c>POST /{phone_number_id}/messages</c>.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="templateName">The approved template's name.</param>
    /// <param name="languageCode">The template's language/locale code, e.g. <c>en_US</c>.</param>
    /// <param name="components">
    /// The send-time parameter values for the template's placeholders, or <see langword="null"/>
    /// when the template has no placeholders.
    /// </param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    Task<Result<MessageResponse>> SendTemplateAsync(string to, string templateName, string languageCode, IReadOnlyList<TemplateParameterComponent>? components = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends an image message via <c>POST /{phone_number_id}/messages</c>. Exactly one of
    /// <paramref name="mediaId"/> or <paramref name="link"/> must be supplied.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <param name="caption">An optional caption shown alongside the image.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are
    /// supplied, before any HTTP request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendImageAsync(string to, string? mediaId = null, string? link = null, string? caption = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends a document message via <c>POST /{phone_number_id}/messages</c>. Exactly one of
    /// <paramref name="mediaId"/> or <paramref name="link"/> must be supplied.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <param name="caption">An optional caption shown alongside the document.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are
    /// supplied, before any HTTP request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendDocumentAsync(string to, string? mediaId = null, string? link = null, string? caption = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends a video message via <c>POST /{phone_number_id}/messages</c>. Exactly one of
    /// <paramref name="mediaId"/> or <paramref name="link"/> must be supplied.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <param name="caption">An optional caption shown alongside the video.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are
    /// supplied, before any HTTP request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendVideoAsync(string to, string? mediaId = null, string? link = null, string? caption = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends an audio message via <c>POST /{phone_number_id}/messages</c>. Exactly one of
    /// <paramref name="mediaId"/> or <paramref name="link"/> must be supplied. Meta does not
    /// support a caption on audio messages.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are
    /// supplied, before any HTTP request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendAudioAsync(string to, string? mediaId = null, string? link = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends a sticker message via <c>POST /{phone_number_id}/messages</c>. Exactly one of
    /// <paramref name="mediaId"/> or <paramref name="link"/> must be supplied. Meta does not
    /// support a caption on sticker messages.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are
    /// supplied, before any HTTP request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendStickerAsync(string to, string? mediaId = null, string? link = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends a location message via <c>POST /{phone_number_id}/messages</c>.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="latitude">The location's latitude.</param>
    /// <param name="longitude">The location's longitude.</param>
    /// <param name="name">An optional name for the location.</param>
    /// <param name="address">An optional address for the location.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    Task<Result<MessageResponse>> SendLocationAsync(string to, double latitude, double longitude, string? name = null, string? address = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends one or more contact cards via <c>POST /{phone_number_id}/messages</c>.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="contacts">The contact cards to send.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    Task<Result<MessageResponse>> SendContactsAsync(string to, IReadOnlyList<Contact> contacts, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends a reply-buttons interactive message via <c>POST /{phone_number_id}/messages</c>.
    /// <paramref name="buttons"/> must contain 1-3 items. <paramref name="header"/> may be any
    /// header kind (text, image, video, document) or omitted.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="bodyText">The message body text.</param>
    /// <param name="buttons">The 1-3 reply buttons offered to the recipient.</param>
    /// <param name="header">An optional header of any kind (text, image, video, document).</param>
    /// <param name="footerText">Optional footer text.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="bodyText"/> is null, empty, or whitespace; or when
    /// <paramref name="buttons"/> is null, empty, or contains more than 3 items; or when any
    /// button's title exceeds 20 characters or id has leading/trailing whitespace. Thrown
    /// synchronously, before any HTTP request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendReplyButtonsAsync(string to, string bodyText, IReadOnlyList<ReplyButton> buttons, InteractiveHeader? header = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends a list interactive message via <c>POST /{phone_number_id}/messages</c>.
    /// <paramref name="sections"/> must contain 1 or more items, and each section must contain 1 or
    /// more rows. <paramref name="headerText"/> is a plain <see cref="string"/>, not an
    /// <see cref="InteractiveHeader"/> — Meta only permits text headers on list messages, so there
    /// is no representable way to pass an image, video, or document header through this method.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="bodyText">The message body text.</param>
    /// <param name="buttonLabel">The label of the button that opens the list.</param>
    /// <param name="sections">The list's sections, each with a title and 1 or more rows.</param>
    /// <param name="headerText">Optional header text.</param>
    /// <param name="footerText">Optional footer text.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="bodyText"/> or <paramref name="buttonLabel"/> is null, empty,
    /// or whitespace; or when <paramref name="sections"/> is null or empty; or when any section's
    /// title/rows are invalid. Thrown synchronously, before any HTTP request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendListMessageAsync(string to, string bodyText, string buttonLabel, IReadOnlyList<ListSection> sections, string? headerText = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends a CTA-URL interactive message via <c>POST /{phone_number_id}/messages</c>.
    /// <paramref name="header"/> may be any header kind (text, image, video, document) or omitted.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="bodyText">The message body text.</param>
    /// <param name="displayText">The button's user-facing label.</param>
    /// <param name="url">The URL opened when the recipient taps the button.</param>
    /// <param name="header">An optional header of any kind (text, image, video, document).</param>
    /// <param name="footerText">Optional footer text.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="bodyText"/>, <paramref name="displayText"/>, or
    /// <paramref name="url"/> is null, empty, or whitespace. Thrown synchronously, before any HTTP
    /// request is sent.
    /// </exception>
    Task<Result<MessageResponse>> SendCtaUrlButtonAsync(string to, string bodyText, string displayText, string url, InteractiveHeader? header = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default);

    /// <summary>
    /// Sends an interactive Flow message via <c>POST /{phone_number_id}/messages</c>. The
    /// recipient taps the call-to-action button to open the Flow; their answers arrive later as a
    /// <c>nfm_reply</c> interactive webhook message (<c>WebhookFlowReply</c>).
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="bodyText">The message body text.</param>
    /// <param name="flow">The Flow to open (by id or name), its call-to-action text, and how it opens.</param>
    /// <param name="headerText">Optional header text.</param>
    /// <param name="footerText">Optional footer text.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="flow"/> is null. No request is sent.</exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="bodyText"/> is null, empty, or whitespace. No request is sent.
    /// </exception>
    /// <remarks>
    /// This member has a default implementation that throws <see cref="NotSupportedException"/>, so
    /// third-party implementations written before it existed keep compiling;
    /// <see cref="WhatsAppMessagesClient"/> implements it.
    /// </remarks>
    Task<Result<MessageResponse>> SendFlowAsync(string to, string bodyText, FlowMessageParameters flow, string? headerText = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) =>
        throw new NotSupportedException(
            $"{GetType().FullName} does not implement {nameof(SendFlowAsync)}. Use WhatsAppMessagesClient or implement the member.");

    /// <summary>
    /// Sends a single-product message via <c>POST /{phone_number_id}/messages</c>: one product
    /// of a catalog connected to the WhatsApp Business Account. WhatsApp only delivers it inside an
    /// open conversation (it cannot start one). Meta returns an error when the product is not in
    /// the catalog.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="catalogId">The id of the catalog the product belongs to.</param>
    /// <param name="productRetailerId">The product's retailer id (SKU) in the catalog.</param>
    /// <param name="bodyText">Optional body text.</param>
    /// <param name="footerText">Optional footer text.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="catalogId"/> or <paramref name="productRetailerId"/> is null, empty,
    /// whitespace, or padded with whitespace; or <paramref name="bodyText"/> or
    /// <paramref name="footerText"/> is supplied but empty or whitespace. No request is sent.
    /// </exception>
    /// <remarks>
    /// This member has a default implementation that throws <see cref="NotSupportedException"/>, so
    /// third-party implementations written before it existed keep compiling;
    /// <see cref="WhatsAppMessagesClient"/> implements it.
    /// </remarks>
    Task<Result<MessageResponse>> SendProductAsync(string to, string catalogId, string productRetailerId, string? bodyText = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) =>
        throw new NotSupportedException(
            $"{GetType().FullName} does not implement {nameof(SendProductAsync)}. Use WhatsAppMessagesClient or implement the member.");

    /// <summary>
    /// Sends a multi-product message via <c>POST /{phone_number_id}/messages</c>: up to 30
    /// products of a catalog, grouped in sections. WhatsApp only delivers it inside an open
    /// conversation (it cannot start one). Products missing from the catalog are dropped; Meta
    /// returns an error only when none of them exist.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="headerText">The required header text (Meta only allows a text header here).</param>
    /// <param name="bodyText">The required body text.</param>
    /// <param name="catalogId">The id of the catalog the products belong to.</param>
    /// <param name="sections">The product sections: at least 1, with at most 30 products in total.</param>
    /// <param name="footerText">Optional footer text.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="headerText"/> or <paramref name="bodyText"/> is null, empty, or whitespace;
    /// <paramref name="catalogId"/> is invalid; or <paramref name="sections"/> is null, empty, or
    /// holds more than 30 products in total. No request is sent.
    /// </exception>
    /// <remarks>
    /// This member has a default implementation that throws <see cref="NotSupportedException"/>, so
    /// third-party implementations written before it existed keep compiling;
    /// <see cref="WhatsAppMessagesClient"/> implements it.
    /// </remarks>
    Task<Result<MessageResponse>> SendProductListAsync(string to, string headerText, string bodyText, string catalogId, IReadOnlyList<ProductSection> sections, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) =>
        throw new NotSupportedException(
            $"{GetType().FullName} does not implement {nameof(SendProductListAsync)}. Use WhatsAppMessagesClient or implement the member.");

    /// <summary>
    /// Sends a catalog message via <c>POST /{phone_number_id}/messages</c>: a button that opens
    /// the business's whole catalog. WhatsApp draws the header from the catalog. To reach a
    /// customer outside the 24-hour customer service window, send an approved catalog template
    /// with <see cref="SendTemplateAsync"/> instead.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format.</param>
    /// <param name="bodyText">The required body text, at most 1024 characters.</param>
    /// <param name="thumbnailProductRetailerId">
    /// Optional retailer id (SKU) of the product used as the thumbnail. When
    /// <see langword="null"/>, WhatsApp uses the first catalog item's image.
    /// </param>
    /// <param name="footerText">Optional footer text, at most 60 characters.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <param name="phoneNumberIdOverride">
    /// An optional phone number id that takes precedence over
    /// <see cref="WhatsAppOptions.PhoneNumberId"/> when resolving the sending identity.
    /// </param>
    /// <param name="ct">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result{T}"/> wrapping the sent <see cref="MessageResponse"/> on
    /// success; a failed <see cref="Result{T}"/> when the Graph API call fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="bodyText"/> is null, empty, whitespace, or longer than 1024 characters;
    /// <paramref name="footerText"/> is supplied but empty, whitespace, or longer than 60
    /// characters; or <paramref name="thumbnailProductRetailerId"/> is supplied but invalid. No
    /// request is sent.
    /// </exception>
    /// <remarks>
    /// This member has a default implementation that throws <see cref="NotSupportedException"/>, so
    /// third-party implementations written before it existed keep compiling;
    /// <see cref="WhatsAppMessagesClient"/> implements it.
    /// </remarks>
    Task<Result<MessageResponse>> SendCatalogAsync(string to, string bodyText, string? thumbnailProductRetailerId = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) =>
        throw new NotSupportedException(
            $"{GetType().FullName} does not implement {nameof(SendCatalogAsync)}. Use WhatsAppMessagesClient or implement the member.");
}
