using System.Text.Json.Serialization;

namespace Carandev.WhatsApp.Sdk.Models.Messages.Interactive;

/// <summary>
/// One product in a <see cref="ProductSection"/>, as Meta's
/// <c>{"product_retailer_id": "..."}</c> wire shape.
/// </summary>
public sealed record ProductItem
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductItem"/> class.
    /// </summary>
    /// <param name="productRetailerId">
    /// The product's retailer id (SKU) in the catalog. Must not be null, empty, whitespace, or
    /// padded with leading/trailing whitespace.
    /// </param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="productRetailerId"/> is invalid.</exception>
    public ProductItem(string productRetailerId)
    {
        CommerceValidation.ThrowIfInvalidId(productRetailerId, nameof(productRetailerId));
        ProductRetailerId = productRetailerId;
    }

    /// <summary>
    /// The product's retailer id (SKU) in the catalog.
    /// </summary>
    [JsonPropertyName("product_retailer_id")]
    public string ProductRetailerId { get; }
}

/// <summary>
/// A titled group of catalog products, used by multi-product messages and by MPM templates
/// (<see cref="TemplateButtonAction"/>). Construction validates synchronously, before any HTTP
/// request is sent: <c>title</c> must not be null, empty, or whitespace, and the section must hold
/// at least one product.
/// </summary>
/// <remarks>
/// Meta documents a 24-character section title for MPM templates, which
/// <see cref="TemplateButtonAction"/> enforces. It states no title limit for interactive
/// multi-product messages, so this type does not enforce one.
/// </remarks>
public sealed record ProductSection
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductSection"/> class.
    /// </summary>
    /// <param name="title">The section's title. Must not be null, empty, or whitespace.</param>
    /// <param name="productRetailerIds">
    /// The retailer ids (SKUs) of the section's products, in display order. Must contain at least
    /// one id, and every id must be valid (see <see cref="ProductItem"/>).
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="title"/> is null, empty, or whitespace; when
    /// <paramref name="productRetailerIds"/> is null or empty; or when any id is invalid.
    /// </exception>
    public ProductSection(string title, IReadOnlyList<string> productRetailerIds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (productRetailerIds is null || productRetailerIds.Count < 1)
        {
            throw new ArgumentException("productRetailerIds must contain at least 1 item.", nameof(productRetailerIds));
        }

        Title = title;
        ProductItems = productRetailerIds.Select(id => new ProductItem(id)).ToList();
    }

    /// <summary>
    /// The section's title.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; }

    /// <summary>
    /// The section's products, in display order.
    /// </summary>
    [JsonPropertyName("product_items")]
    public IReadOnlyList<ProductItem> ProductItems { get; }

    /// <summary>
    /// Throws when <paramref name="sections"/> is null or empty, or when it holds more than
    /// <see cref="CommerceValidation.MaxProducts"/> products in total.
    /// </summary>
    internal static void ThrowIfInvalidList(IReadOnlyList<ProductSection>? sections, string paramName)
    {
        if (sections is null || sections.Count < 1)
        {
            throw new ArgumentException("sections must contain at least 1 item.", paramName);
        }

        if (sections.Any(section => section is null))
        {
            throw new ArgumentException("sections must not contain null items.", paramName);
        }

        var total = sections.Sum(section => section.ProductItems.Count);
        if (total > CommerceValidation.MaxProducts)
        {
            throw new ArgumentException(
                $"sections must contain at most {CommerceValidation.MaxProducts} products in total; got {total}.",
                paramName);
        }
    }
}

/// <summary>
/// The <c>action</c> object of a multi-product message: the catalog and the sections of products
/// shown. Construction validates synchronously, before any HTTP request is sent: at least one
/// section, and at most 30 products across all sections.
/// </summary>
public sealed record ProductListAction
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductListAction"/> class.
    /// </summary>
    /// <param name="catalogId">
    /// The id of the catalog connected to the WhatsApp Business Account. Must not be null, empty,
    /// whitespace, or padded with leading/trailing whitespace.
    /// </param>
    /// <param name="sections">The product sections. At least 1, with at most 30 products in total.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="catalogId"/> is invalid, or when <paramref name="sections"/> is
    /// null, empty, contains a null item, or holds more than 30 products in total.
    /// </exception>
    public ProductListAction(string catalogId, IReadOnlyList<ProductSection> sections)
    {
        CommerceValidation.ThrowIfInvalidId(catalogId, nameof(catalogId));
        ProductSection.ThrowIfInvalidList(sections, nameof(sections));
        CatalogId = catalogId;
        Sections = sections;
    }

    /// <summary>
    /// The id of the catalog the products belong to.
    /// </summary>
    [JsonPropertyName("catalog_id")]
    public string CatalogId { get; }

    /// <summary>
    /// The product sections.
    /// </summary>
    [JsonPropertyName("sections")]
    public IReadOnlyList<ProductSection> Sections { get; }
}

/// <summary>
/// The <c>interactive</c> object of a multi-product message (<c>type: "product_list"</c>). Meta
/// requires a text header and a body on this kind.
/// </summary>
public sealed record ProductListInteractive
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductListInteractive"/> class.
    /// </summary>
    /// <param name="header">The required text header.</param>
    /// <param name="body">The required message body.</param>
    /// <param name="action">The catalog and product sections shown.</param>
    /// <param name="footer">Optional footer text.</param>
    public ProductListInteractive(TextInteractiveHeader header, InteractiveBody body, ProductListAction action, InteractiveFooter? footer = null)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(action);
        Header = header;
        Body = body;
        Action = action;
        Footer = footer;
    }

    /// <summary>
    /// The interactive message kind. Always <c>product_list</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type => "product_list";

    /// <summary>
    /// The required text header. Declared as the polymorphic <see cref="InteractiveHeader"/> base
    /// so serialization emits the <c>"type":"text"</c> discriminator; the constructor accepts only
    /// a <see cref="TextInteractiveHeader"/>.
    /// </summary>
    [JsonPropertyName("header")]
    public InteractiveHeader Header { get; }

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
    /// The catalog and product sections shown.
    /// </summary>
    [JsonPropertyName("action")]
    public ProductListAction Action { get; }
}

/// <summary>
/// A multi-product interactive message envelope sent via <c>SendProductListAsync</c>. Meta only
/// delivers it inside an open conversation: it cannot start one.
/// </summary>
public sealed record SendProductListMessageRequest : SendMessageRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendProductListMessageRequest"/> class.
    /// </summary>
    /// <param name="to">The recipient's phone number, in E.164 format. Must not be null, empty, or whitespace.</param>
    /// <param name="headerText">The required header text. Must not be null, empty, or whitespace.</param>
    /// <param name="bodyText">The required body text. Must not be null, empty, or whitespace.</param>
    /// <param name="catalogId">The id of the catalog the products belong to.</param>
    /// <param name="sections">The product sections. At least 1, with at most 30 products in total.</param>
    /// <param name="footerText">Optional footer text; when supplied it must not be empty or whitespace.</param>
    /// <param name="context">An optional reference to a prior inbound message being replied to.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="headerText"/> or <paramref name="bodyText"/> is null, empty, or
    /// whitespace; when <paramref name="catalogId"/> is invalid; or when
    /// <paramref name="sections"/> is null, empty, or holds more than 30 products in total.
    /// </exception>
    public SendProductListMessageRequest(string to, string headerText, string bodyText, string catalogId, IReadOnlyList<ProductSection> sections, string? footerText = null, Context? context = null)
        : base(to, context)
    {
        Interactive = new ProductListInteractive(
            new TextInteractiveHeader(headerText),
            new InteractiveBody(bodyText),
            new ProductListAction(catalogId, sections),
            footerText is null ? null : new InteractiveFooter(footerText));
    }

    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override string Type => "interactive";

    /// <summary>
    /// The multi-product interactive payload.
    /// </summary>
    [JsonPropertyName("interactive")]
    public ProductListInteractive Interactive { get; }
}
