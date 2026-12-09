namespace ImoveisCrawler.Services
{
    public class CrawlerOptions
    {
        public const string SectionName = "Crawler";

        public string BaseUrl { get; set; } = string.Empty;
        public int MaxPages { get; set; } = 1;
        public int DelayBetweenRequestsMs { get; set; } = 1000;
        public string UserAgent { get; set; } = "ImoveisCrawler/1.0";
    }
}