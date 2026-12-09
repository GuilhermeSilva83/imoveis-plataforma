#nullable enable

using AngleSharp.Dom;

using ImoveisCrawler.Helpers;
using ImoveisCrawler.Models;

using Microsoft.Extensions.Logging;


namespace ImoveisCrawler.Scrappers;

// =====================================================================
// Lance Judicial
// =====================================================================
public sealed class LanceJudicialScraper : ScraperBase
{
    public LanceJudicialScraper(Website website, HttpClient http, ILogger<LanceJudicialScraper> logger)
        : base(website, http, logger) { }

    public override string Key => "lancejudicial";
    protected override string ItemSelector => ".card-item";

    protected override ImovelData? ParseItem(IElement item, Website website)
    {
        var title = Attr(item, ".card-title", "title") ?? string.Empty;
        var amount = ImovelParsing.ConvertToNumber(Text(item, ".card-price"));
        if (amount is null) return null;

        var status = Text(item, ".card-info .float-left.text-uppercase a").ToLowerInvariant();
        var image = Combine(website.BaseUrl, Attr(item, ".card-image", "data-bg"));
        var url = Combine(website.BaseUrl, Attr(item, ".card-title", "href"));
        const string description = "";

        return new ImovelData
        {
            Slug = ImovelParsing.CreateSlug(title, description, amount.Value),
            Title = title,
            Amount = amount.Value,
            Image = image,
            Type = ImovelParsing.ConvertImovelType(title),
            Description = description,
            Status = status,
            Url = url,
        };
    }
}
