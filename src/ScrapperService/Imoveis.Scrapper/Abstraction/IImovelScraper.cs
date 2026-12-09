#nullable enable

using ImoveisCrawler;
using ImoveisCrawler.Models;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ImoveisCrawler.Abstraction;

/// <summary>Contract implemented by every site-specific scraper.</summary>
public interface IImovelScraper
{
    string Key { get; }

    Task<IReadOnlyList<ImovelData>> ScrapeAsync(CancellationToken cancellationToken = default);
}