using System.Text.Json.Serialization;

namespace Carandev.WhatsApp.Sdk.Models.Messages.Interactive;

/// <summary>
/// Validation shared by the commerce (catalog/product) message models.
/// </summary>
internal static class CommerceValidation
{
    /// <summary>
    /// The most products Meta accepts in one multi-product message or MPM template.
    /// </summary>
    internal const int MaxProducts = 30;

    /// <summary>
    /// Throws when <paramref name="value"/> is null, empty, whitespace, or padded with
    /// leading/trailing whitespace. Used for catalog ids and product retailer ids, which Meta
    /// matches exactly.
    /// </summary>
    internal static void ThrowIfInvalidId(string value, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);
        if (value != value.Trim())
        {
            throw new ArgumentException($"{paramName} must not have leading or trailing whitespace.", paramName);
        }
    }

    /// <summary>
    /// Throws when <paramref name="value"/> is longer than <paramref name="maxLength"/> characters.
    /// </summary>
    internal static void ThrowIfLongerThan(string value, int maxLength, string paramName)
    {
        if (value.Length > maxLength)
        {
            throw new ArgumentException($"{paramName} must not exceed {maxLength} characters.", paramName);
        }
    }
}

/// <summary>
/// The <c>action</c> object of a single-product message: the catalog and the one product shown.
/// </summary>
public sealed record ProductAction
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductAction"/> class.
    /// </summary>
    /// <param name="catalogId">
    /// The id of the catalog connected to the WhatsApp Business Account. Must not be null, empty,
    /// whitespace, or padded with leading/trailing whitespace.
    /// </param>
    /// <param name="productRetailerId">
    /// The product's retailer id (SKU) in that catalog. Must not be null, empty, whitespace, or
    /// padded with leading/trailing whitespace.
    /// </param>
    /// <exception cref="ArgumentException">Thrown when either id is invalid.</exception>
    public ProductAction(string catalogId, string productRetailerId)
    {
        CommerceValidation.ThrowIfInvalidId(catalogId, nameof(catalogId));
        CommerceValidation.ThrowIfInvalidId(productRetailerId, nameof(productRetailerId));
        CatalogId = catalogId;
        ProductRetailerId = productRetailerId;
    }

    /// <summary>
    /// The id of the catalog the product belongs to.
    /// </summary>
    [JsonPropertyName("catalog_id")]
    public string CatalogId { get; }

    /// <summary>
    /// The product's retailer id (SKU) in the catalog.
    /// </summary>
    [JsonPropertyName("product_retailer_id")]
    public string ProductRetailerId { get; }
}

/// <summary>
/// The <c>interactive</c> object of a single-product message (<c>type: "product"</c>). Meta takes
/// the header from the product itself, so this type has no header.
/// </summary>
public sealed record ProductInteractive
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductInteractive"/> class.
    /// </summary>
    /// <param name="action">The catalog and product shown.</param>
    /// <param name="body">Optional body text.</param>
    /// <param name="footer">Optional footer text.</param>
    public ProductInteractive(ProductAction action, InteractiveBody? body = null, InteractiveFooter? footer = null)
    {
        ArgumentNullException.ThrowIfNull(action);
        Action = action;
        Body = body;
        Footer = footer;
    }

    /// <summary>
    /// The interactive message kind. Always <c>product</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type => "product";

    /// <summary>
    /// Optional body text. Omitted from the payload when <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("body")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InteractiveBody? Body { get; }

    /// <summary>
    /// Optional footer text. Omitted from the payload when <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InteractiveFooter? Footer { get; }

    /// <summary>
    /// The catalog and product shown.
    /// </summary>
    [JsonPropertyName("action")]
    public ProductAction Action { get; }
}

/// <summary>
/// A single-product interactive message envelope sent via <c>SendProductAsync</c>. Meta only
/// delivers it inside an open conversation: it cannot start one.
/// </summary>
public sealed record SendProductMessageRequest : SendMessageRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendProductMessageRequest"/> class.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format. Must not be null, empty, or whitespace.</param>
    /// <param name="catalogId">The id of the catalog the product belongs to.</param>
    /// <param name="productRetailerId">The product's retailer id (SKU) in the catalog.</param>
    /// <param name="bodyText">Optional body text; when supplied it must not be empty or whitespace.</param>
    /// <param name="footerText">Optional footer text; when supplied it must not be empty or whitespace.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="catalogId"/> or <paramref name="productRetailerId"/> is invalid,
    /// or when <paramref name="bodyText"/> or <paramref name="footerText"/> is supplied but empty
    /// or whitespace.
    /// </exception>
    public SendProductMessageRequest(string to, string catalogId, string productRetailerId, string? bodyText = null, string? footerText = null, Context? context = null)
        : base(to, context)
    {
        Interactive = new ProductInteractive(
            new ProductAction(catalogId, productRetailerId),
            bodyText is null ? null : new InteractiveBody(bodyText),
            footerText is null ? null : new InteractiveFooter(footerText));
    }

    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override string Type => "interactive";

    /// <summary>
    /// The single-product interactive payload.
    /// </summary>
    [JsonPropertyName("interactive")]
    public ProductInteractive Interactive { get; }
}
