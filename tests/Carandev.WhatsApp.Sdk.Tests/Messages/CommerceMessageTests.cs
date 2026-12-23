using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Carandev.WhatsApp.Sdk.Clients;
using Carandev.WhatsApp.Sdk.Models.Messages;
using Carandev.WhatsApp.Sdk.Models.Messages.Interactive;
using Carandev.WhatsApp.Sdk.Models.Templates;
using Carandev.WhatsApp.Sdk.Serialization;
using Carandev.WhatsApp.Sdk.Tests.Fakes;

namespace Carandev.WhatsApp.Sdk.Tests.Messages;

/// <summary>
/// Catalog, single-product, and multi-product messages, plus catalog and MPM templates (issue #81):
/// wire shape against Meta's documented payloads, local validation, and the client round trip.
/// </summary>
public class CommerceMessageTests
{
    private const string SuccessBody = """{"messaging_product":"whatsapp","contacts":[{"input":"+15550001111","wa_id":"15550001111"}],"messages":[{"id":"wamid.HBg"}]}""";
    private const string ErrorBody = """{"error":{"message":"Invalid parameter","type":"OAuthException","code":100}}""";

    private static (WhatsAppMessagesClient Client, RecordingHandler Handler) CreateClient(HttpStatusCode status = HttpStatusCode.OK, string body = SuccessBody)
    {
        var options = new WhatsAppOptions
        {
            AccessToken = "test-access-token",
            PhoneNumberId = "default-phone-id",
            ApiVersion = "v21.0",
            BaseUrl = "https://graph.facebook.com/{0}/",
        };
        var handler = new RecordingHandler(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        });
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(string.Format(options.BaseUrl, options.ApiVersion)),
        };
        var whatsAppClient = new WhatsAppClient(httpClient, Options.Create(options), NullLogger<WhatsAppClient>.Instance);
        return (new WhatsAppMessagesClient(whatsAppClient), handler);
    }

    private static void AssertJsonEquals(string expected, string actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)),
            $"Expected:\n{expected}\nActual:\n{actual}");

    // ---- Single product -------------------------------------------------------------------

    [Fact]
    public void SendProductMessageRequest_MatchesMetaDocumentedShape()
    {
        var request = new SendProductMessageRequest("15550001111", "194836987003835", "di9ozbzfi4", "Our best seller", "Ships today");

        var json = JsonSerializer.Serialize(request, WhatsAppJsonSerializerContext.Default.SendProductMessageRequest);

        AssertJsonEquals(
            """
            {"messaging_product":"whatsapp","to":"15550001111","type":"interactive",
             "interactive":{"type":"product","body":{"text":"Our best seller"},"footer":{"text":"Ships today"},
               "action":{"catalog_id":"194836987003835","product_retailer_id":"di9ozbzfi4"}}}
            """,
            json);
    }

    [Fact]
    public void SendProductMessageRequest_OmitsBodyAndFooter_WhenNotSupplied()
    {
        var request = new SendProductMessageRequest("15550001111", "1", "sku");

        var interactive = JsonNode.Parse(JsonSerializer.Serialize(request, WhatsAppJsonSerializerContext.Default.SendProductMessageRequest))!["interactive"]!.AsObject();

        Assert.False(interactive.ContainsKey("body"));
        Assert.False(interactive.ContainsKey("footer"));
        Assert.False(interactive.ContainsKey("header"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(" sku")]
    [InlineData("sku ")]
    public void ProductAction_Throws_WhenProductRetailerIdInvalid(string? id) =>
        Assert.ThrowsAny<ArgumentException>(() => new ProductAction("1", id!));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" 1")]
    public void ProductAction_Throws_WhenCatalogIdInvalid(string? id) =>
        Assert.ThrowsAny<ArgumentException>(() => new ProductAction(id!, "sku"));

    [Fact]
    public void SendProductMessageRequest_Throws_WhenBodySuppliedButBlank() =>
        Assert.ThrowsAny<ArgumentException>(() => new SendProductMessageRequest("15550001111", "1", "sku", bodyText: " "));

    // ---- Multi product --------------------------------------------------------------------

    [Fact]
    public void SendProductListMessageRequest_MatchesMetaDocumentedShape()
    {
        var request = new SendProductListMessageRequest(
            "15550001111",
            "Our menu",
            "Pick what you like",
            "194836987003835",
            [
                new ProductSection("Drinks", ["di9ozbzfi4", "nqryix03ez"]),
                new ProductSection("Snacks", ["pl5ol84hdz"]),
            ],
            "Prices include tax");

        var json = JsonSerializer.Serialize(request, WhatsAppJsonSerializerContext.Default.SendProductListMessageRequest);

        AssertJsonEquals(
            """
            {"messaging_product":"whatsapp","to":"15550001111","type":"interactive",
             "interactive":{"type":"product_list",
               "header":{"type":"text","text":"Our menu"},
               "body":{"text":"Pick what you like"},
               "footer":{"text":"Prices include tax"},
               "action":{"catalog_id":"194836987003835","sections":[
                 {"title":"Drinks","product_items":[{"product_retailer_id":"di9ozbzfi4"},{"product_retailer_id":"nqryix03ez"}]},
                 {"title":"Snacks","product_items":[{"product_retailer_id":"pl5ol84hdz"}]}]}}}
            """,
            json);
    }

    [Fact]
    public void ProductListAction_Accepts30Products_AndRejects31()
    {
        var thirty = Enumerable.Range(0, 30).Select(i => $"sku-{i}").ToList();
        _ = new ProductListAction("1", [new ProductSection("A", thirty[..15]), new ProductSection("B", thirty[15..])]);

        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new ProductListAction("1", [new ProductSection("A", thirty), new ProductSection("B", ["one-more"])]));
        Assert.Contains("30", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ProductListAction_Throws_WhenSectionsEmpty() =>
        Assert.ThrowsAny<ArgumentException>(() => new ProductListAction("1", []));

    [Fact]
    public void ProductSection_Throws_WhenNoProducts() =>
        Assert.ThrowsAny<ArgumentException>(() => new ProductSection("A", []));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ProductSection_Throws_WhenTitleBlank(string? title) =>
        Assert.ThrowsAny<ArgumentException>(() => new ProductSection(title!, ["sku"]));

    [Fact]
    public void SendProductListMessageRequest_Throws_WhenHeaderBlank() =>
        Assert.ThrowsAny<ArgumentException>(() =>
            new SendProductListMessageRequest("15550001111", " ", "Body", "1", [new ProductSection("A", ["sku"])]));

    // ---- Catalog --------------------------------------------------------------------------

    [Fact]
    public void SendCatalogMessageRequest_MatchesMetaDocumentedShape()
    {
        var request = new SendCatalogMessageRequest("15550001111", "Browse our catalog", "di9ozbzfi4", "Free delivery");

        var json = JsonSerializer.Serialize(request, WhatsAppJsonSerializerContext.Default.SendCatalogMessageRequest);

        AssertJsonEquals(
            """
            {"messaging_product":"whatsapp","to":"15550001111","type":"interactive",
             "interactive":{"type":"catalog_message","body":{"text":"Browse our catalog"},"footer":{"text":"Free delivery"},
               "action":{"name":"catalog_message","parameters":{"thumbnail_product_retailer_id":"di9ozbzfi4"}}}}
            """,
            json);
    }

    [Fact]
    public void SendCatalogMessageRequest_OmitsParameters_WhenNoThumbnail()
    {
        var request = new SendCatalogMessageRequest("15550001111", "Browse");

        var action = JsonNode.Parse(JsonSerializer.Serialize(request, WhatsAppJsonSerializerContext.Default.SendCatalogMessageRequest))!["interactive"]!["action"]!.AsObject();

        Assert.Equal("catalog_message", action["name"]!.GetValue<string>());
        Assert.False(action.ContainsKey("parameters"));
    }

    [Fact]
    public void SendCatalogMessageRequest_EnforcesBodyAndFooterLimits()
    {
        _ = new SendCatalogMessageRequest("15550001111", new string('a', 1024), footerText: new string('b', 60));

        Assert.ThrowsAny<ArgumentException>(() => new SendCatalogMessageRequest("15550001111", new string('a', 1025)));
        Assert.ThrowsAny<ArgumentException>(() => new SendCatalogMessageRequest("15550001111", "Body", footerText: new string('b', 61)));
    }

    // ---- Client ---------------------------------------------------------------------------

    [Fact]
    public async Task SendProductAsync_PostsProductPayload_AndReturnsMessageId()
    {
        var (client, handler) = CreateClient();

        var result = await client.SendProductAsync("15550001111", "1", "sku", bodyText: "Look");

        Assert.True(result.IsSuccess);
        Assert.Equal("wamid.HBg", result.Value!.MessageId);
        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("https://graph.facebook.com/v21.0/default-phone-id/messages", handler.LastRequest.RequestUri!.ToString());
        var body = await handler.LastRequest.Content!.ReadAsStringAsync();
        Assert.Contains("\"interactive\":{\"type\":\"product\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendProductListAsync_PostsProductListPayload_WithPhoneNumberOverride()
    {
        var (client, handler) = CreateClient();

        var result = await client.SendProductListAsync("15550001111", "Menu", "Pick", "1", [new ProductSection("A", ["sku"])], phoneNumberIdOverride: "other-phone");

        Assert.True(result.IsSuccess);
        Assert.Equal("https://graph.facebook.com/v21.0/other-phone/messages", handler.LastRequest!.RequestUri!.ToString());
        var body = await handler.LastRequest.Content!.ReadAsStringAsync();
        Assert.Contains("\"interactive\":{\"type\":\"product_list\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendCatalogAsync_ReturnsFailure_OnGraphError()
    {
        var (client, _) = CreateClient(HttpStatusCode.BadRequest, ErrorBody);

        var result = await client.SendCatalogAsync("15550001111", "Browse");

        Assert.False(result.IsSuccess);
        Assert.Equal(100, result.Error!.Code);
    }

    [Fact]
    public async Task SendProductListAsync_ThrowsBeforeSending_WhenTooManyProducts()
    {
        var (client, handler) = CreateClient();
        var ids = Enumerable.Range(0, 31).Select(i => $"sku-{i}").ToList();

        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            client.SendProductListAsync("15550001111", "Menu", "Pick", "1", [new ProductSection("A", ids)]));
        Assert.Null(handler.LastRequest);
    }

    [Fact]
    public async Task CommerceMembers_DefaultInterfaceImplementation_ThrowNotSupported()
    {
        IWhatsAppMessagesClient client = new MinimalMessagesClient();

        await Assert.ThrowsAsync<NotSupportedException>(() => client.SendProductAsync("1", "1", "sku"));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.SendProductListAsync("1", "H", "B", "1", [new ProductSection("A", ["sku"])]));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.SendCatalogAsync("1", "B"));
    }

    // ---- Templates ------------------------------------------------------------------------

    [Fact]
    public void CatalogTemplateButton_MatchesMetaDocumentedShape()
    {
        var component = new ButtonParameterComponent(
            ButtonParameterSubType.Catalog,
            "0",
            [new ActionParameter(TemplateButtonAction.ForCatalog("2lc20305pt"))]);

        var json = JsonSerializer.Serialize<TemplateParameterComponent>(component, WhatsAppJsonSerializerContext.Default.TemplateParameterComponent);

        AssertJsonEquals(
            """
            {"type":"button","sub_type":"CATALOG","index":"0",
             "parameters":[{"type":"action","action":{"thumbnail_product_retailer_id":"2lc20305pt"}}]}
            """,
            json);
    }

    [Fact]
    public void CatalogTemplateButton_WithoutThumbnail_WritesEmptyAction()
    {
        var parameter = new ActionParameter(TemplateButtonAction.ForCatalog());

        var json = JsonSerializer.Serialize<TemplateParameter>(parameter, WhatsAppJsonSerializerContext.Default.TemplateParameter);

        AssertJsonEquals("""{"type":"action","action":{}}""", json);
    }

    [Fact]
    public void MpmTemplateButton_MatchesMetaDocumentedShape()
    {
        var component = new ButtonParameterComponent(
            ButtonParameterSubType.Mpm,
            "0",
            [
                new ActionParameter(TemplateButtonAction.ForMultiProduct(
                    "di9ozbzfi4",
                    [new ProductSection("Popular", ["di9ozbzfi4", "nqryix03ez"])])),
            ]);

        var json = JsonSerializer.Serialize<TemplateParameterComponent>(component, WhatsAppJsonSerializerContext.Default.TemplateParameterComponent);

        AssertJsonEquals(
            """
            {"type":"button","sub_type":"mpm","index":"0",
             "parameters":[{"type":"action","action":{"thumbnail_product_retailer_id":"di9ozbzfi4",
               "sections":[{"title":"Popular","product_items":[{"product_retailer_id":"di9ozbzfi4"},{"product_retailer_id":"nqryix03ez"}]}]}}]}
            """,
            json);
    }

    [Fact]
    public void MpmTemplateAction_EnforcesMetaLimits()
    {
        var elevenSections = Enumerable.Range(0, 11).Select(i => new ProductSection($"S{i}", [$"sku-{i}"])).ToList();
        Assert.ThrowsAny<ArgumentException>(() => TemplateButtonAction.ForMultiProduct("sku", elevenSections));

        Assert.ThrowsAny<ArgumentException>(() =>
            TemplateButtonAction.ForMultiProduct("sku", [new ProductSection(new string('t', 25), ["sku"])]));
        _ = TemplateButtonAction.ForMultiProduct("sku", [new ProductSection(new string('t', 24), ["sku"])]);

        var thirtyOne = Enumerable.Range(0, 31).Select(i => $"sku-{i}").ToList();
        Assert.ThrowsAny<ArgumentException>(() => TemplateButtonAction.ForMultiProduct("sku", [new ProductSection("A", thirtyOne)]));

        Assert.ThrowsAny<ArgumentException>(() => TemplateButtonAction.ForMultiProduct(" ", [new ProductSection("A", ["sku"])]));
    }

    [Theory]
    [InlineData("\"CATALOG\"", ButtonParameterSubType.Catalog)]
    [InlineData("\"catalog\"", ButtonParameterSubType.Catalog)]
    [InlineData("\"mpm\"", ButtonParameterSubType.Mpm)]
    [InlineData("\"MPM\"", ButtonParameterSubType.Mpm)]
    public void ButtonParameterSubType_ReadsCatalogAndMpm(string json, ButtonParameterSubType expected) =>
        Assert.Equal(expected, JsonSerializer.Deserialize<ButtonParameterSubType>(json));

    [Fact]
    public void MpmButton_RoundTripsThroughTemplateDefinition()
    {
        const string json = """{"type":"BUTTONS","buttons":[{"type":"MPM","text":"View items"}]}""";

        var component = JsonSerializer.Deserialize(json, WhatsAppJsonSerializerContext.Default.TemplateComponent);

        var buttons = Assert.IsType<ButtonsComponent>(component);
        var mpm = Assert.IsType<MpmButton>(Assert.Single(buttons.Buttons));
        Assert.Equal("View items", mpm.Text);
        AssertJsonEquals(json, JsonSerializer.Serialize(component, WhatsAppJsonSerializerContext.Default.TemplateComponent));
    }

    [Fact]
    public void MpmButton_Throws_WhenTextBlank() =>
        Assert.ThrowsAny<ArgumentException>(() => new MpmButton(" "));

    private sealed class MinimalMessagesClient : IWhatsAppMessagesClient
    {
        public Task<Result<MessageResponse>> SendTextAsync(string to, string body, bool previewUrl = false, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendTemplateAsync(string to, string templateName, string languageCode, IReadOnlyList<TemplateParameterComponent>? components = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendImageAsync(string to, string? mediaId = null, string? link = null, string? caption = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendDocumentAsync(string to, string? mediaId = null, string? link = null, string? caption = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendVideoAsync(string to, string? mediaId = null, string? link = null, string? caption = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendAudioAsync(string to, string? mediaId = null, string? link = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendStickerAsync(string to, string? mediaId = null, string? link = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendLocationAsync(string to, double latitude, double longitude, string? name = null, string? address = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendContactsAsync(string to, IReadOnlyList<Contact> contacts, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendReplyButtonsAsync(string to, string bodyText, IReadOnlyList<ReplyButton> buttons, InteractiveHeader? header = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendListMessageAsync(string to, string bodyText, string buttonLabel, IReadOnlyList<ListSection> sections, string? headerText = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();

        public Task<Result<MessageResponse>> SendCtaUrlButtonAsync(string to, string bodyText, string displayText, string url, InteractiveHeader? header = null, string? footerText = null, Context? context = null, string? phoneNumberIdOverride = null, CancellationToken ct = default) => throw new NotImplementedException();
    }
}
