using System.Text.Json.Serialization;

namespace Carandev.WhatsApp.Sdk.Models.Webhooks;

/// <summary>
/// An order (cart) the customer sent from a catalog, single-product, or multi-product message
/// (<c>type: "order"</c>).
/// </summary>
public sealed record OrderWebhookMessage : WebhookMessage
{
    /// <summary>
    /// The order content.
    /// </summary>
    [JsonPropertyName("order")]
    public WebhookOrder Order { get; init; } = default!;
}

/// <summary>
/// The order content of an <see cref="OrderWebhookMessage"/>.
/// </summary>
public sealed record WebhookOrder
{
    /// <summary>
    /// The id of the catalog the ordered products belong to.
    /// </summary>
    [JsonPropertyName("catalog_id")]
    public string CatalogId { get; init; } = default!;

    /// <summary>
    /// The text the customer sent with the order, if any.
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>
    /// The products in the order, one entry per distinct product.
    /// </summary>
    [JsonPropertyName("product_items")]
    public IReadOnlyList<WebhookOrderItem> ProductItems { get; init; } = [];
}

/// <summary>
/// One product line of a <see cref="WebhookOrder"/>.
/// </summary>
public sealed record WebhookOrderItem
{
    /// <summary>
    /// The product's retailer id (SKU) in the catalog.
    /// </summary>
    [JsonPropertyName("product_retailer_id")]
    public string ProductRetailerId { get; init; } = default!;

    /// <summary>
    /// The number of units ordered. WhatsApp allows up to 99 of each product.
    /// </summary>
    [JsonPropertyName("quantity")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int Quantity { get; init; }

    /// <summary>
    /// The unit price of the product, in <see cref="Currency"/>. A <see cref="decimal"/>, because
    /// Meta sends fractional prices (for example <c>99.99</c>). Also read from a quoted number.
    /// </summary>
    [JsonPropertyName("item_price")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal ItemPrice { get; init; }

    /// <summary>
    /// The ISO 4217 code of the price's currency, for example <c>USD</c>.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = default!;
}
