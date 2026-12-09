namespace ImoveisCrawler.Services
{
    public interface ICrawlerService
    {
        Task RunAsync(CancellationToken cancellationToken = default);
    }
}