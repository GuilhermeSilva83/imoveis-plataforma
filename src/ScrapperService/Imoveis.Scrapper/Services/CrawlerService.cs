using ImoveisCrawler.Abstraction;


using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ImoveisCrawler.Services
{
    public class CrawlerService : ICrawlerService
    {
        private readonly HttpClient _http;
        private readonly CrawlerOptions _options;
        private readonly ILogger<CrawlerService> _logger;
        private readonly IEnumerable<IImovelScraper> crawlers;

        public CrawlerService(
            HttpClient http,
            IOptions<CrawlerOptions> options,
            ILogger<CrawlerService> logger, IEnumerable<IImovelScraper> crawlers)
        {
            _http = http;
            _options = options.Value;
            _logger = logger;
            this.crawlers = crawlers;
            _http.DefaultRequestHeaders.UserAgent.ParseAdd(_options.UserAgent);
        }

        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            foreach (var crawler in crawlers)
            {
                _logger.LogInformation("Running scraper {ScraperKey}", crawler.Key);
                var extractedData = await crawler.ScrapeAsync(cancellationToken);
            }


            //_logger.LogInformation("Crawling {BaseUrl} (max {MaxPages} pages)",
            //    _options.BaseUrl, _options.MaxPages);

            //// TODO: crawler logic
            //await Task.CompletedTask;
        }
    }
}