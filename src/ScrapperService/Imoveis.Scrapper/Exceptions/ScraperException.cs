#nullable enable

using ImoveisCrawler;

namespace ImoveisCrawler.Exceptions;

/// <summary>Equivalent of InternalServerErrorException with context + cause.</summary>
public sealed class ScraperException : Exception
{
    public string Scraper { get; }
    public string? WebsiteSlug { get; }
    //public string? Page { get; }
    public string? Url { get; }

    public ScraperException(
        string message, string scraper, string? websiteSlug, string? url, Exception? inner = null)
        : base(message, inner)
    {
        Scraper = scraper;
        WebsiteSlug = websiteSlug;
        //Page = page;
        Url = url;
    }
}
