using System.Text.Json.Serialization;
using Carandev.WhatsApp.Sdk.Models.Messages.Interactive;

namespace Carandev.WhatsApp.Sdk.Models.Messages;

/// <summary>
/// Base type for a single send-time template parameter value, nested inside a
/// <see cref="TemplateParameterComponent"/>. Discriminated on the wire by the Meta <c>type</c>
/// property.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(TextParameter), "text")]
[JsonDerivedType(typeof(CurrencyParameter), "currency")]
[JsonDerivedType(typeof(DateTimeParameter), "date_time")]
[JsonDerivedType(typeof(ImageParameter), "image")]
[JsonDerivedType(typeof(DocumentParameter), "document")]
[JsonDerivedType(typeof(VideoParameter), "video")]
[JsonDerivedType(typeof(PayloadParameter), "payload")]
[JsonDerivedType(typeof(ActionParameter), "action")]
public abstract record TemplateParameter
{
    private protected TemplateParameter()
    {
    }

    /// <summary>
    /// The placeholder name this value fills, serialized as Meta's <c>parameter_name</c>. Required
    /// on every body and text-header parameter of a template created with
    /// <c>parameter_format: NAMED</c> (e.g. <c>customer_name</c> for <c>{{customer_name}}</c>).
    /// Leave unset for positional templates; it is omitted from the JSON when <see langword="null"/>.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when set to an empty or whitespace value.</exception>
    [JsonPropertyName("parameter_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParameterName
    {
        get => _parameterName;
        init
        {
            if (value is not null)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
            }

            _parameterName = value;
        }
    }

    private readonly string? _parameterName;
}

/// <summary>
/// A plain-text parameter value, used for text placeholders in header/body components and for a
/// dynamic-URL button's variable suffix.
/// </summary>
public sealed record TextParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TextParameter"/> class.
    /// </summary>
    /// <param name="text">The substituted text. Must not be null, empty, or whitespace.</param>
    public TextParameter(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        Text = text;
    }

    /// <summary>
    /// The substituted text.
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; }
}

/// <summary>
/// A currency amount, nested inside a <see cref="CurrencyParameter"/>.
/// </summary>
public sealed record Currency
{
    /// <summary>
    /// The formatted, human-readable amount shown as a fallback when localization is unavailable.
    /// </summary>
    [JsonPropertyName("fallback_value")]
    public required string FallbackValue { get; init; }

    /// <summary>
    /// The ISO 4217 currency code, e.g. <c>USD</c>.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>
    /// The amount multiplied by 1000, per Meta's documented convention (e.g. <c>$1.00</c> is
    /// <c>1000</c>).
    /// </summary>
    [JsonPropertyName("amount_1000")]
    public required long Amount1000 { get; init; }
}

/// <summary>
/// A currency parameter value.
/// </summary>
public sealed record CurrencyParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CurrencyParameter"/> class.
    /// </summary>
    /// <param name="currency">The currency amount.</param>
    public CurrencyParameter(Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        Currency = currency;
    }

    /// <summary>
    /// The currency amount.
    /// </summary>
    [JsonPropertyName("currency")]
    public Currency Currency { get; }
}

/// <summary>
/// A date/time value, nested inside a <see cref="DateTimeParameter"/>.
/// </summary>
public sealed record TemplateDateTime
{
    /// <summary>
    /// The formatted, human-readable date/time shown as a fallback when localization is
    /// unavailable.
    /// </summary>
    [JsonPropertyName("fallback_value")]
    public required string FallbackValue { get; init; }
}

/// <summary>
/// A date/time parameter value.
/// </summary>
public sealed record DateTimeParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DateTimeParameter"/> class.
    /// </summary>
    /// <param name="dateTime">The date/time value.</param>
    public DateTimeParameter(TemplateDateTime dateTime)
    {
        ArgumentNullException.ThrowIfNull(dateTime);
        DateTime = dateTime;
    }

    /// <summary>
    /// The date/time value.
    /// </summary>
    [JsonPropertyName("date_time")]
    public TemplateDateTime DateTime { get; }
}

/// <summary>
/// An image parameter value, referenced by either an uploaded media id or a public link.
/// </summary>
public sealed record ImageParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImageParameter"/> class.
    /// </summary>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are supplied.
    /// </exception>
    public ImageParameter(string? mediaId = null, string? link = null)
    {
        Image = MediaReference.Create(mediaId, link);
    }

    /// <summary>
    /// The image's media reference.
    /// </summary>
    [JsonPropertyName("image")]
    public MediaReference Image { get; }
}

/// <summary>
/// A document parameter value, referenced by either an uploaded media id or a public link.
/// </summary>
public sealed record DocumentParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentParameter"/> class.
    /// </summary>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are supplied.
    /// </exception>
    public DocumentParameter(string? mediaId = null, string? link = null)
    {
        Document = MediaReference.Create(mediaId, link);
    }

    /// <summary>
    /// The document's media reference.
    /// </summary>
    [JsonPropertyName("document")]
    public MediaReference Document { get; }
}

/// <summary>
/// A video parameter value, referenced by either an uploaded media id or a public link.
/// </summary>
public sealed record VideoParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VideoParameter"/> class.
    /// </summary>
    /// <param name="mediaId">The uploaded media's opaque id. Mutually exclusive with <paramref name="link"/>.</param>
    /// <param name="link">A public URL Meta will fetch the media from. Mutually exclusive with <paramref name="mediaId"/>.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when both or neither of <paramref name="mediaId"/> and <paramref name="link"/> are supplied.
    /// </exception>
    public VideoParameter(string? mediaId = null, string? link = null)
    {
        Video = MediaReference.Create(mediaId, link);
    }

    /// <summary>
    /// The video's media reference.
    /// </summary>
    [JsonPropertyName("video")]
    public MediaReference Video { get; }
}

/// <summary>
/// A quick-reply button's payload parameter value.
/// </summary>
public sealed record PayloadParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PayloadParameter"/> class.
    /// </summary>
    /// <param name="payload">The developer-defined payload returned when the button is tapped. Must not be null, empty, or whitespace.</param>
    public PayloadParameter(string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        Payload = payload;
    }

    /// <summary>
    /// The developer-defined payload returned when the button is tapped.
    /// </summary>
    [JsonPropertyName("payload")]
    public string Payload { get; }
}

/// <summary>
/// The <c>action</c> object of an <see cref="ActionParameter"/>: the thumbnail and, for an MPM
/// template, the product sections. Build one with <see cref="ForCatalog"/> or
/// <see cref="ForMultiProduct"/>.
/// </summary>
public sealed record TemplateButtonAction
{
    /// <summary>
    /// The most sections Meta accepts in an MPM template.
    /// </summary>
    public const int MaxMultiProductSections = 10;

    /// <summary>
    /// The longest section title Meta accepts in an MPM template.
    /// </summary>
    public const int MaxMultiProductSectionTitleLength = 24;

    private TemplateButtonAction(string? thumbnailProductRetailerId, IReadOnlyList<ProductSection>? sections)
    {
        ThumbnailProductRetailerId = thumbnailProductRetailerId;
        Sections = sections;
    }

    /// <summary>
    /// The action of a catalog template's <c>CATALOG</c> button.
    /// </summary>
    /// <param name="thumbnailProductRetailerId">
    /// Optional retailer id (SKU) of the product used as the thumbnail. When
    /// <see langword="null"/>, WhatsApp uses the first catalog item's image.
    /// </param>
    /// <returns>The catalog button action.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="thumbnailProductRetailerId"/> is supplied but empty, whitespace,
    /// or padded with leading/trailing whitespace.
    /// </exception>
    public static TemplateButtonAction ForCatalog(string? thumbnailProductRetailerId = null)
    {
        if (thumbnailProductRetailerId is not null)
        {
            CommerceValidation.ThrowIfInvalidId(thumbnailProductRetailerId, nameof(thumbnailProductRetailerId));
        }

        return new TemplateButtonAction(thumbnailProductRetailerId, null);
    }

    /// <summary>
    /// The action of a multi-product (MPM) template's <c>MPM</c> button. Validated against Meta's
    /// MPM limits: 1-10 sections, section titles of at most 24 characters, and at most 30 products
    /// in total.
    /// </summary>
    /// <param name="thumbnailProductRetailerId">
    /// The retailer id (SKU) of the product used as the header thumbnail. Must not be null, empty,
    /// whitespace, or padded with leading/trailing whitespace.
    /// </param>
    /// <param name="sections">The product sections shown.</param>
    /// <returns>The MPM button action.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="thumbnailProductRetailerId"/> is invalid; when
    /// <paramref name="sections"/> is null, empty, or has more than 10 items; when a section title
    /// exceeds 24 characters; or when the sections hold more than 30 products in total.
    /// </exception>
    public static TemplateButtonAction ForMultiProduct(string thumbnailProductRetailerId, IReadOnlyList<ProductSection> sections)
    {
        CommerceValidation.ThrowIfInvalidId(thumbnailProductRetailerId, nameof(thumbnailProductRetailerId));
        ProductSection.ThrowIfInvalidList(sections, nameof(sections));
        if (sections.Count > MaxMultiProductSections)
        {
            throw new ArgumentException($"sections must contain at most {MaxMultiProductSections} items.", nameof(sections));
        }

        foreach (var section in sections)
        {
            if (section.Title.Length > MaxMultiProductSectionTitleLength)
            {
                throw new ArgumentException(
                    $"Section title '{section.Title}' must not exceed {MaxMultiProductSectionTitleLength} characters.",
                    nameof(sections));
            }
        }

        return new TemplateButtonAction(thumbnailProductRetailerId, sections);
    }

    /// <summary>
    /// The retailer id (SKU) of the product used as the thumbnail. Omitted when
    /// <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("thumbnail_product_retailer_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThumbnailProductRetailerId { get; }

    /// <summary>
    /// The product sections of an MPM template. <see langword="null"/>, and omitted, for a catalog
    /// template.
    /// </summary>
    [JsonPropertyName("sections")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ProductSection>? Sections { get; }
}

/// <summary>
/// An <c>action</c> parameter value, carried by the button of a catalog template
/// (<see cref="ButtonParameterSubType.Catalog"/>) or a multi-product template
/// (<see cref="ButtonParameterSubType.Mpm"/>).
/// </summary>
public sealed record ActionParameter : TemplateParameter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ActionParameter"/> class.
    /// </summary>
    /// <param name="action">
    /// The button action, from <see cref="TemplateButtonAction.ForCatalog"/> or
    /// <see cref="TemplateButtonAction.ForMultiProduct"/>.
    /// </param>
    public ActionParameter(TemplateButtonAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        Action = action;
    }

    /// <summary>
    /// The button action.
    /// </summary>
    [JsonPropertyName("action")]
    public TemplateButtonAction Action { get; }
}
