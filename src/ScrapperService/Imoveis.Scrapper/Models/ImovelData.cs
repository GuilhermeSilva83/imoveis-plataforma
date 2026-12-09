#nullable enable

using ImoveisCrawler;

namespace ImoveisCrawler.Models;

/// <summary>Equivalent of ImovelDataDto: what every scraper produces.</summary>
public sealed record ImovelData
{
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public required decimal Amount { get; init; }
    public required string Url { get; init; }
    public string Description { get; init; } = string.Empty;
    public string? Type { get; init; }
    public string? Image { get; init; }
    public string? Size { get; init; }
    public string? Status { get; init; }
}


public class Website
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string BaseUrl { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public bool IsActive { get; set; }
    public List<Page> Pages { get; set; } = new();
    public List<Imovel> Imoveis { get; set; } = new();
}


public class Page
{
    public string Id { get; set; } = default!;
    public string RelativeUrl { get; set; } = default!;
    public string WebsiteId { get; set; } = default!;
}

public class Post
{
    public string Id { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Text { get; set; } = default!;
    public bool IsPublished { get; set; }
}


public class Imovel
{
    public string Id { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string Url { get; set; } = default!;
    public string Description { get; set; } = default!;
    public double Amount { get; set; }
    public string WebsiteId { get; set; } = default!;
    public string? Type { get; set; }
    public string? Image { get; set; }
    public string? Size { get; set; }
    public string? Status { get; set; }
}