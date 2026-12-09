#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AngleSharp;
using AngleSharp.Dom;

using ImoveisCrawler.Abstraction;
using ImoveisCrawler.Exceptions;
using ImoveisCrawler.Models;

using Microsoft.Extensions.Logging;

namespace ImoveisCrawler.Scrappers;

/// <summary>
/// Template-method base class. The flow is always:
///   BuildUrl -> FetchHtmlAsync -> parse DOM -> select items -> ParseItem for each.
/// Subclasses only describe WHAT to select and HOW to read one item.
/// HTTP, DOM loading, error wrapping and null filtering live here (separation of concerns).
/// </summary>
public abstract class ScraperBase : IImovelScraper
{
    private static readonly IBrowsingContext Context =
        BrowsingContext.New(Configuration.Default);
    public readonly Website Website;

    protected HttpClient Http { get; }
    protected ILogger Logger { get; }

    protected ScraperBase(Website website, HttpClient http, ILogger logger)
    {
        this.Website = website;
        Http = http;
        Logger = logger;
    }

    public abstract string Key { get; }

    /// <summary>
    /// CSS selector that matches each listing card/item.
    /// </summary>
    protected abstract string ItemSelector { get; }

    /// <summary>
    /// Reads one item. Return null to skip it.
    /// </summary>
    protected abstract ImovelData? ParseItem(IElement item, Website website);

    // ------------------------------------------------------------------
    // Public entry point
    // ------------------------------------------------------------------
    public async Task<IReadOnlyList<ImovelData>> ScrapeAsync(CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(Website);

        try
        {
            var html = await FetchHtmlAsync(cancellationToken);

            var document = await ParseHtmlAsync(html, cancellationToken);

            var results = new List<ImovelData>();

            foreach (var element in document.QuerySelectorAll(ItemSelector))
            {
                try
                {
                    var imovel = ParseItem(element, Website);
                    if (imovel is not null) results.Add(imovel);
                }
                catch (Exception ex)
                {
                    throw new ScraperException(
                        "Erro ao pegar as informações do imovel", Key, Website.Slug, url, ex);
                }
            }

            return results;
        }
        catch (ScraperException)
        {
            throw;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Scraper {Scraper} failed for {Url}", Key, url);
            throw new ScraperException(
                "Erro ao buscar o imovel", Key, Website.Slug, url, ex);
        }
    }

    // ------------------------------------------------------------------
    // Overridable steps
    // ------------------------------------------------------------------
    protected virtual string BuildUrl(Website website, string page = "") => $"{website.BaseUrl}{page}";

    protected virtual async Task<string> FetchHtmlAsync(CancellationToken ct)
    {
        using var response = await Http.GetAsync(Website.BaseUrl, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(ct);
    }

    /// <summary>Loads an HTML string into a queryable DOM (like cheerio.load).</summary>
    protected static Task<IDocument> ParseHtmlAsync(string html, CancellationToken ct = default) =>
        Context.OpenAsync(r => r.Content(html), ct);

    // ------------------------------------------------------------------
    // jQuery-like helpers (cheerio's .find().text() / .attr())
    // ------------------------------------------------------------------

    /// <summary>Concatenated, trimmed text of every match (like cheerio's .text()).</summary>
    protected static string Text(IElement root, string selector) =>
        string.Concat(root.QuerySelectorAll(selector).Select(e => e.TextContent)).Trim();

    /// <summary>Attribute of the first match, or null.</summary>
    protected static string? Attr(IElement root, string selector, string attribute) =>
        root.QuerySelector(selector)?.GetAttribute(attribute);

    /// <summary>Combines a base URL and a relative/absolute link safely.</summary>
    protected static string Combine(string baseUrl, string? link)
    {
        if (string.IsNullOrWhiteSpace(link)) return string.Empty;
        if (Uri.TryCreate(link, UriKind.Absolute, out var abs)) return abs.ToString();
        if (link.StartsWith("//")) return $"https:{link}";
        return $"{baseUrl.TrimEnd('/')}/{link.TrimStart('/')}";
    }
}
