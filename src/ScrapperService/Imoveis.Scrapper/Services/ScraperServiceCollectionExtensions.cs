#nullable enable

using ImoveisCrawler;
using ImoveisCrawler.Abstraction;
using ImoveisCrawler.Scrappers;
using ImoveisCrawler.Scrappers.Caixa;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImoveisCrawler.Services;

public static class ScraperServiceCollectionExtensions
{
    /// <summary>Usage: builder.Services.AddImovelScrapers(builder.Configuration);</summary>
    public static IServiceCollection AddImovelScrapers(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CaixaSearchOptions>(configuration.GetSection("Caixa"));

        services.AddHttpClient<LanceJudicialScraper>();
        services.AddHttpClient<LeilaoImovelScraper>();
        services.AddHttpClient<ZuckermanScraper>();

        // Equivalent of `rejectUnauthorized: false`. Caixa's certificate chain is the reason
        // it was disabled in the Node code; this only applies to this one client.
        services.AddHttpClient<CaixaScraper>()
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            });

    // "https://venda-imoveis.caixa.gov.br/"
        //services.AddTransient<IImovelScraper>(sp => {

        //    var scrapper = sp.GetRequiredService<ILogger<CaixaScraper>>();
        //    var opt = sp.GetRequiredService<IOptions<CaixaSearchOptions>>();

        //    return new CaixaScraper(
        //        new Core.Website()
        //        {
        //            BaseUrl = "https://venda-imoveis.caixa.gov.br/"
        //        }, sp.GetRequiredService<HttpClient>(), scrapper, opt);

        //});

        services.AddTransient<IImovelScraper>(sp => sp.GetRequiredService<LanceJudicialScraper>());
        services.AddTransient<IImovelScraper>(sp => sp.GetRequiredService<LeilaoImovelScraper>());
        services.AddTransient<IImovelScraper>(sp => sp.GetRequiredService<ZuckermanScraper>());

        return services;
    }
}
