#nullable enable

using System.Text.RegularExpressions;

using AngleSharp.Dom;

using ImoveisCrawler.Helpers;
using ImoveisCrawler.Models;

using Microsoft.Extensions.Logging;


namespace ImoveisCrawler.Scrappers;

// =====================================================================
// Zuckerman
// =====================================================================
public sealed class ZuckermanScraper : ScraperBase
{
    public ZuckermanScraper(Website website, HttpClient http, ILogger<ZuckermanScraper> logger)
        : base(website, http, logger) { }

    public override string Key => "zuckerman";
    protected override string ItemSelector => ".card-property.card_lotes_div";

    protected override ImovelData? ParseItem(IElement item, Website website)
    {
        var title = Text(item, ".card-property-address > span:last-of-type");
        var amount = ImovelParsing.ConvertToNumber(
            Text(item, ".card-property-prices > li:last-of-type .card-property-price-value"));
        if (amount is null) return null;

        var status = Regex.Replace(
            Text(item, ".cd-it-r2-1").ToLowerInvariant(), "^leil[aã]o\\s+", "");
        var description = Attr(item, ".card-property-image-wrapper > a > img", "alt") ?? string.Empty;
        var type = Text(item, ".card-property-prices > li:first-of-type > span");

        return new ImovelData
        {
            Slug = ImovelParsing.CreateSlug(title, description, amount.Value),
            Title = title,
            Amount = amount.Value,
            Status = status,
            Description = description,
            Image = Attr(item, ".card-property-image-wrapper > a > img", "src"),
            Size = Text(item, ".card-property-info-label"),
            Type = ImovelParsing.ConvertImovelType(type),
            Url = Combine(website.BaseUrl, Attr(item, ".card-property-image-wrapper > a", "href")),
        };
    }
}
