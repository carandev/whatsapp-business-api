using System.Text.Json.Serialization;

namespace Carandev.WhatsApp.Sdk.Models.Messages.Interactive;

/// <summary>
/// The optional <c>action.parameters</c> object of a catalog message.
/// </summary>
public sealed record CatalogMessageParameters
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogMessageParameters"/> class.
    /// </summary>
    /// <param name="thumbnailProductRetailerId">
    /// The retailer id (SKU) of the product whose image is the message's thumbnail. Must not be
    /// null, empty, whitespace, or padded with leading/trailing whitespace.
    /// </param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="thumbnailProductRetailerId"/> is invalid.</exception>
    public CatalogMessageParameters(string thumbnailProductRetailerId)
    {
        CommerceValidation.ThrowIfInvalidId(thumbnailProductRetailerId, nameof(thumbnailProductRetailerId));
        ThumbnailProductRetailerId = thumbnailProductRetailerId;
    }

    /// <summary>
    /// The retailer id (SKU) of the product whose image is the message's thumbnail.
    /// </summary>
    [JsonPropertyName("thumbnail_product_retailer_id")]
    public string ThumbnailProductRetailerId { get; }
}

/// <summary>
/// The <c>action</c> object of a catalog message.
/// </summary>
public sealed record CatalogAction
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogAction"/> class.
    /// </summary>
    /// <param name="parameters">
    /// Optional thumbnail choice. When <see langword="null"/>, WhatsApp uses the first catalog
    /// item's image.
    /// </param>
    public CatalogAction(CatalogMessageParameters? parameters = null)
    {
        Parameters = parameters;
    }

    /// <summary>
    /// The action name. Always <c>catalog_message</c>.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name => "catalog_message";

    /// <summary>
    /// Optional thumbnail choice. Omitted from the payload when <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("parameters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CatalogMessageParameters? Parameters { get; }
}

/// <summary>
/// The <c>interactive</c> object of a catalog message (<c>type: "catalog_message"</c>). WhatsApp
/// draws the header itself from the catalog, so this type has no header.
/// </summary>
public sealed record CatalogInteractive
{
    /// <summary>
    /// The longest body text Meta accepts on a catalog message.
    /// </summary>
    public const int MaxBodyLength = 1024;

    /// <summary>
    /// The longest footer text Meta accepts on a catalog message.
    /// </summary>
    public const int MaxFooterLength = 60;

    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogInteractive"/> class.
    /// </summary>
    /// <param name="body">The required body. Its text must not exceed 1024 characters.</param>
    /// <param name="action">The catalog action, with an optional thumbnail choice.</param>
    /// <param name="footer">Optional footer. Its text must not exceed 60 characters.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the body text exceeds 1024 characters or the footer text exceeds 60.
    /// </exception>
    public CatalogInteractive(InteractiveBody body, CatalogAction action, InteractiveFooter? footer = null)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(action);
        CommerceValidation.ThrowIfLongerThan(body.Text, MaxBodyLength, nameof(body));
        if (footer is not null)
        {
            CommerceValidation.ThrowIfLongerThan(footer.Text, MaxFooterLength, nameof(footer));
        }

        Body = body;
        Action = action;
        Footer = footer;
    }

    /// <summary>
    /// The interactive message kind. Always <c>catalog_message</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type => "catalog_message";

    /// <summary>
    /// The required message body.
    /// </summary>
    [JsonPropertyName("body")]
    public InteractiveBody Body { get; }

    /// <summary>
    /// Optional footer text. Omitted from the payload when <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InteractiveFooter? Footer { get; }

    /// <summary>
    /// The catalog action.
    /// </summary>
    [JsonPropertyName("action")]
    public CatalogAction Action { get; }
}

/// <summary>
/// A catalog interactive message envelope sent via <c>SendCatalogAsync</c>: it shows the business's
/// whole catalog. Meta requires the catalog to be connected to the WhatsApp Business Account.
/// </summary>
public sealed record SendCatalogMessageRequest : SendMessageRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendCatalogMessageRequest"/> class.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format. Must not be null, empty, or whitespace.</param>
    /// <param name="bodyText">The required body text. Must not be null, empty, whitespace, or longer than 1024 characters.</param>
    /// <param name="thumbnailProductRetailerId">
    /// Optional retailer id (SKU) of the product used as the thumbnail. When
    /// <see langword="null"/>, WhatsApp uses the first catalog item's image.
    /// </param>
    /// <param name="footerText">Optional footer text. When supplied it must not be empty, whitespace, or longer than 60 characters.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="bodyText"/> or <paramref name="footerText"/> is invalid, or when
    /// <paramref name="thumbnailProductRetailerId"/> is supplied but invalid.
    /// </exception>
    public SendCatalogMessageRequest(string to, string bodyText, string? thumbnailProductRetailerId = null, string? footerText = null, Context? context = null)
        : base(to, context)
    {
        Interactive = new CatalogInteractive(
            new InteractiveBody(bodyText),
            new CatalogAction(thumbnailProductRetailerId is null ? null : new CatalogMessageParameters(thumbnailProductRetailerId)),
            footerText is null ? null : new InteractiveFooter(footerText));
    }

    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override string Type => "interactive";

    /// <summary>
    /// The catalog interactive payload.
    /// </summary>
    [JsonPropertyName("interactive")]
    public CatalogInteractive Interactive { get; }
}
