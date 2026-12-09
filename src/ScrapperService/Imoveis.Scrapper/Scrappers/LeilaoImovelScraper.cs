#nullable enable

using AngleSharp.Dom;

using ImoveisCrawler.Helpers;
using ImoveisCrawler.Models;

using Microsoft.Extensions.Logging;


namespace ImoveisCrawler.Scrappers;

// =====================================================================
// Leilão Imóvel
// =====================================================================
public sealed class LeilaoImovelScraper : ScraperBase
{
    public LeilaoImovelScraper(Website website, HttpClient http, ILogger<LeilaoImovelScraper> logger)
        : base(website, http, logger) { }

    public override string Key => "leilaoimovel";
    protected override string ItemSelector => ".place-box";

    protected override ImovelData? ParseItem(IElement item, Website website)
    {
        var title = Text(item, ".address > p > b");
        var description = Text(item, ".address > p > span");

        // Sometimes the price is a "consultar" text instead of a number: skip those.
        var amount = ImovelParsing.ConvertToNumber(Text(item, ".discount-price"));
        if (amount is null) return null;

        return new ImovelData
        {
            Slug = ImovelParsing.CreateSlug(title, description, amount.Value),
            Title = title,
            Description = description,
            Amount = amount.Value,
            Status = Text(item, ".categories a").ToLowerInvariant(),
            Url = Combine(website.BaseUrl, Attr(item, ".Link_Redirecter", "href")),
            Image = Attr(item, ".Link_Redirecter > picture > img", "src"),
            Type = ImovelParsing.ConvertImovelType(title),
        };
    }
}
