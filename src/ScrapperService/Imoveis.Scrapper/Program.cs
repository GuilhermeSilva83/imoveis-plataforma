using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

using ImoveisCrawler.Services;

namespace ImoveisCrawler
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Creates the host: loads appsettings.json, appsettings.{Environment}.json,
            // environment variables, command-line args, user secrets (Development),
            // and sets up logging + dependency injection.

            var builder = Host.CreateApplicationBuilder(args);

            builder.ConfigureServices();

            using IHost host = builder.Build();

            var logger = host.Services.GetRequiredService<ILogger<Program>>();

            try
            {
                logger.LogInformation("Starting Scrapper...");

                var crawler = host.Services.GetRequiredService<ICrawlerService>();
                await crawler.RunAsync();

                logger.LogInformation("Finished.");
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Unhandled exception.");
                Environment.ExitCode = 1;
            }
        }
    }


    public static class ServiceRegistration
    {
        // Register all your services here.
        public static HostApplicationBuilder ConfigureServices(this HostApplicationBuilder builder)
        {
            
            // Bind the "Crawler" section of appsettings.json to CrawlerOptions
            builder.Services.Configure<CrawlerOptions>(
                builder.Configuration.GetSection(CrawlerOptions.SectionName));

            // Typed HttpClient (managed lifetime, ready for Polly etc.)
            builder.Services.AddHttpClient<ICrawlerService, CrawlerService>();

            builder.Services.AddImovelScrapers(builder.Configuration);


            return builder;
        }
    }
}
