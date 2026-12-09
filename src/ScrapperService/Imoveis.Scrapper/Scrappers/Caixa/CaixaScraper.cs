#nullable enable

using AngleSharp.Dom;

using ImoveisCrawler.Abstraction;
using ImoveisCrawler.Helpers;
using ImoveisCrawler.Models;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImoveisCrawler.Scrappers.Caixa;


public sealed class CaixaScraper : IImovelScraper
{
    private readonly CaixaSearchOptions _options;
    private readonly ILogger<CaixaScraper> logger;

    public CaixaScraper(ILogger<CaixaScraper> logger, IOptions<CaixaSearchOptions> options)
    {
        this.logger = logger;
        this._options = options.Value;
    }

    public string Key => "caixa";

    public Task<IReadOnlyList<ImovelData>> ScrapeAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}


//public sealed class CaixaScraper : ScraperBase, ICaixaScraper
//{
//    private readonly CaixaSearchOptions _options;

//    public CaixaScraper(Website website, HttpClient http, ILogger<CaixaScraper> logger, IOptions<CaixaSearchOptions> options)
//        : base(website, http, logger) => _options = options.Value;

//    public override string Key => "caixa";
//    protected override string ItemSelector => "li.group-block-item";

//    // Step 1 + 2 happen here; the base class then parses the final HTML.
//    protected override async Task<string> FetchHtmlAsync(CancellationToken ct)
//    {
//        var searchForm = new Dictionary<string, string>
//        {
//            ["hdn_estado"] = _options.State,
//            ["hdn_cidade"] = _options.CityCode.ToString(),
//            ["hdn_bairro"] = "",
//            ["hdn_tp_venda"] = "0",
//            ["hdn_tp_imovel"] = "Selecione",
//            ["hdn_area_util"] = "Selecione",
//            ["hdn_faixa_vlr"] = "0",
//            ["hdn_quartos"] = _options.Bedrooms.ToString(),
//            ["hdn_vg_garagem"] = "Selecione",
//            ["strValorSimulador"] = "",
//            ["strAceitaFGTS"] = "",
//            ["strAceitaFinanciamento"] = "",
//        };

//        //using var first = await Http.PostAsync("https://venda-imoveis.caixa.gov.br/sistema/carregaListaCidades.asp", new FormUrlEncodedContent(searchForm), ct);
//        //first.EnsureSuccessStatusCode();

//        //var firstHtml = await first.Content.ReadAsStringAsync(ct);

//        //var firstDoc = await ParseHtmlAsync(firstHtml, ct);

//        //var ids = firstDoc.QuerySelectorAll("input[id*='hdnImov']")
//        //    .Select(i => i.GetAttribute("value"))
//        //    .Where(v => !string.IsNullOrEmpty(v));


//        //var listForm = new Dictionary<string, string> { ["hdnImov"] = string.Join("||", ids) };
//        var listForm = new Dictionary<string, string>();


//        var hdnImov = "01555509938951_08444406886866_08444424036666_08444404281762_01787701589251_08444413262872_08555531016164_08555531021036";

//        listForm.Add("hdnImov", hdnImov);

//        using var second = await Http.PostAsync(
//            "https://venda-imoveis.caixa.gov.br/sistema/carregaListaImoveis.asp",
//            new FormUrlEncodedContent(listForm), ct);

//        second.EnsureSuccessStatusCode();

//        return await second.Content.ReadAsStringAsync(ct);
//    }

//    protected override ImovelData? ParseItem(IElement item, Website website)
//    {
//        var title = Text(item, "span > strong > font");
//        var description = Text(item, ".form-row.clearfix > .control-item font");
//        var image = Attr(item, "div.fotoimovel-col1 > img", "src");
//        var dispute = Text(item, "span > strong > span > b");

//        var amount = ImovelParsing.ConvertToNumber(title) ?? ImovelParsing.ConvertToNumber(description);
//        if (amount is null) return null;

//        return new ImovelData
//        {
//            Slug = ImovelParsing.CreateSlug(title, description, amount.Value),
//            Title = dispute.Length > 0 ? $"{dispute} - {title}" : title,
//            Description = ImovelParsing.StripHtmlTags(description),
//            Image = string.IsNullOrEmpty(image) ? null : $"{website.BaseUrl}{image}",
//            Type = ImovelParsing.ConvertImovelType(description),
//            Amount = amount.Value,
//            Url = website.BaseUrl,
//        };
//    }
//}
