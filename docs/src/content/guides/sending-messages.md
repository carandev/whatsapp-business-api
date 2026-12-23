---
title: Sending messages
description: "Text, media, location, contacts, templates, and interactive messages."
order: 3
---

All send methods live on `IWhatsAppMessagesClient` and return `Task<Result<MessageResponse>>`. The examples assume `messages` is an `IWhatsAppMessagesClient` resolved from dependency injection and `to` is the recipient's number in international format without `+`.

Every method also accepts:

- `context`: reply to a previous message (`new Context { MessageId = "wamid..." }`).
- `phoneNumberIdOverride`: send from a number other than `WhatsAppOptions.PhoneNumberId`.
- `ct`: a `CancellationToken`.

## Text

```csharp
var result = await messages.SendTextAsync(to, "Your order has shipped: https://example.com/track/123", previewUrl: true);
```

## Reply to a message

```csharp
await messages.SendTextAsync(to, "Thanks, we got it!", context: new Context { MessageId = "wamid.HBgLMTY1MDUwNzY1MjAVAgARGBI5QTNDQTVCM0Q0Q0Q2RTY3RTcA" });
```

## Media

Send images, documents, videos, audio, and stickers by **either** a `mediaId` from an [upload](../media/) **or** a public HTTPS `link`:

```csharp
await messages.SendImageAsync(to, link: "https://example.com/product.jpg", caption: "New arrival");
await messages.SendDocumentAsync(to, mediaId: "1037543291543636", caption: "Invoice #42");
await messages.SendVideoAsync(to, link: "https://example.com/demo.mp4");
await messages.SendAudioAsync(to, mediaId: "1037543291543637");
await messages.SendStickerAsync(to, mediaId: "1037543291543638");
```

## Location

```csharp
await messages.SendLocationAsync(to, latitude: 4.6097, longitude: -74.0817, name: "Main office", address: "Bogotá, Colombia");
```

## Contacts

```csharp
await messages.SendContactsAsync(to,
[
    new Contact
    {
        Name = new ContactName { FormattedName = "Ana Pérez", FirstName = "Ana", LastName = "Pérez" },
        Phones = [new ContactPhone { Phone = "+15551234567", Type = "WORK" }],
    },
]);
```

## Templates

Template messages are the only messages you can send outside the 24-hour customer service window. The template must already be [approved](../templates/).

```csharp
await messages.SendTemplateAsync(to, templateName: "hello_world", languageCode: "en_US");
```

Fill template variables with parameter components:

```csharp
await messages.SendTemplateAsync(to, "order_update", "en_US",
[
    new HeaderParameterComponent([new TextParameter("#1234")]),
    new BodyParameterComponent([new TextParameter("Ana"), new TextParameter("Friday")]),
    new ButtonParameterComponent(ButtonParameterSubType.Url, index: "0", [new TextParameter("1234")]),
]);
```

Templates created with named placeholders (`parameter_format: NAMED`, e.g. `{{customer_name}}`) require every body and text-header parameter to carry its name. Set `ParameterName`; it is serialized as `parameter_name` only when set, so positional templates are unaffected:

```csharp
await messages.SendTemplateAsync(to, "order_update", "en_US",
[
    new BodyParameterComponent(
    [
        new TextParameter("Ada") { ParameterName = "customer_name" },
        new TextParameter("Friday") { ParameterName = "delivery_day" },
    ]),
]);
```

Available parameter types: `TextParameter`, `CurrencyParameter`, and `DateTimeParameter` for text variables; `ImageParameter`, `DocumentParameter`, and `VideoParameter` for media headers; `PayloadParameter` for quick-reply buttons; and `ActionParameter` for catalog and multi-product template buttons.

### Catalog and multi-product templates

Approved catalog and multi-product (MPM) templates are how you show products outside the 24-hour window. A catalog template's `CATALOG` button takes an optional thumbnail:

```csharp
await messages.SendTemplateAsync(to, "spring_catalog", "es",
[
    new ButtonParameterComponent(ButtonParameterSubType.Catalog, index: "0",
        [new ActionParameter(TemplateButtonAction.ForCatalog(thumbnailProductRetailerId: "sku-42"))]),
]);
```

An MPM template's `MPM` button carries the thumbnail and the products. `ForMultiProduct` enforces Meta's MPM limits (1 to 10 sections, section titles of up to 24 characters, at most 30 products):

```csharp
await messages.SendTemplateAsync(to, "weekly_picks", "es",
[
    new HeaderParameterComponent([new TextParameter("Ana")]),
    new ButtonParameterComponent(ButtonParameterSubType.Mpm, index: "0",
    [
        new ActionParameter(TemplateButtonAction.ForMultiProduct("sku-42",
        [
            new ProductSection("Drinks", ["sku-42", "sku-43"]),
            new ProductSection("Snacks", ["sku-77"]),
        ])),
    ]),
]);
```

## Interactive messages

### Reply buttons

One to three buttons (more throw an `ArgumentException`). The selected button arrives as an inbound webhook message.

```csharp
await messages.SendReplyButtonsAsync(to, "Do you confirm your appointment for tomorrow at 10:00?",
[
    new ReplyButton("confirm", "Confirm"),
    new ReplyButton("reschedule", "Reschedule"),
],
header: new TextInteractiveHeader("Appointment"),
footerText: "Reply STOP to opt out");
```

### List

```csharp
await messages.SendListMessageAsync(to,
    bodyText: "Pick a delivery slot",
    buttonLabel: "View slots",
    sections:
    [
        new ListSection("Tomorrow",
        [
            new ListRow("slot-am", "Morning", "08:00 to 12:00"),
            new ListRow("slot-pm", "Afternoon", "14:00 to 18:00"),
            new ListRow("slot-any", "Any time"), // the description is optional
        ]),
    ],
    headerText: "Delivery");
```

### Call-to-action URL button

```csharp
await messages.SendCtaUrlButtonAsync(to,
    bodyText: "Your invoice is ready.",
    displayText: "View invoice",
    url: "https://example.com/invoices/42");
```

### Flow

A Flow message opens a [WhatsApp Flow](../flows/) when the recipient taps its button. Address the Flow by `flowId` or `flowName` (exactly one), and pass a `flowToken` you can match against the reply:

```csharp
using System.Text.Json;
using Carandev.WhatsApp.Sdk.Models.Messages.Interactive;

var flow = new FlowMessageParameters(
    flowCta: "Book now",
    flowId: "1234567890",
    flowToken: bookingId,
    screen: "APPOINTMENT",
    data: JsonSerializer.SerializeToElement(new { clinic = "Centro" }),
    mode: FlowMode.Draft); // omit to open the published Flow

await messages.SendFlowAsync(to, "Book your next visit.", flow,
    headerText: "Appointments",
    footerText: "Takes one minute");
```

`FlowAction.Navigate` (the default) opens `screen` with `data`; both are optional, and `data` must be a non-empty JSON object. `FlowAction.DataExchange` asks your [Flow endpoint](../flows/#data-endpoint) for the first screen instead, so it rejects `screen` and `data`. Invalid combinations throw `ArgumentException` before any request is sent.

## Catalog and products

These messages show products from a Meta commerce catalog connected to your WhatsApp Business Account; products are addressed by their retailer ID (SKU). When the customer sends a cart, it arrives as an [order webhook](../webhooks/#orders).

### Catalog

Opens your whole catalog. WhatsApp draws the header; the body may be up to 1024 characters and the footer up to 60. The thumbnail defaults to the first catalog item:

```csharp
await messages.SendCatalogAsync(to,
    bodyText: "Browse our menu and order from the chat.",
    thumbnailProductRetailerId: "sku-42",
    footerText: "Free delivery today");
```

### Single product

```csharp
await messages.SendProductAsync(to, catalogId: "194836987003835", productRetailerId: "sku-42",
    bodyText: "Our best seller this week");
```

### Multi-product

A text header and a body are required. Sections hold up to 30 products in total; more throw an `ArgumentException` before anything is sent:

```csharp
await messages.SendProductListAsync(to,
    headerText: "Our menu",
    bodyText: "Pick what you like",
    catalogId: "194836987003835",
    sections:
    [
        new ProductSection("Drinks", ["sku-42", "sku-43"]),
        new ProductSection("Snacks", ["sku-77"]),
    ]);
```

Single-product and multi-product messages can only be sent inside an open conversation; they cannot start one. Use a [catalog or MPM template](#catalog-and-multi-product-templates) for that. Meta rejects the message when none of the products exist in the catalog, and drops the missing ones when only some do.

## Handling the result

```csharp
var sent = await messages.SendTextAsync(to, "Hi!");

if (sent.IsSuccess)
{
    Console.WriteLine(sent.Value!.MessageId);
}
else
{
    Console.WriteLine($"{sent.Error!.Code}: {sent.Error.ErrorUserMsg ?? sent.Error.Message}");
}
```

See [Errors and retries](../errors-and-resilience/) for when a call returns a failure versus throws.
