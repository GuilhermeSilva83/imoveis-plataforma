using System.Collections.Generic;
using System.Threading.Tasks;


namespace ImoveisCrawler.Core
{
    #nullable enable

        // ---------------------------------------------------------
        // Input types
        // ---------------------------------------------------------

        public class NewImovel
        {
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

        public class NewPage
        {
            public string RelativeUrl { get; set; } = default!;
            public string WebsiteId { get; set; } = default!;
        }

        public class NewWebsitePage
        {
            public string RelativeUrl { get; set; } = default!;
        }

        public class NewPost
        {
            public string Title { get; set; } = default!;
            public string Text { get; set; } = default!;
        }

        public class UpdatePost
        {
            public string Id { get; set; } = default!;
            public string? Title { get; set; }
            public string? Text { get; set; }
            public bool? IsPublished { get; set; }
        }

        public class NewWebsite
        {
            public string Name { get; set; } = default!;
            public string BaseUrl { get; set; } = default!;
            public string Slug { get; set; } = default!;
            public bool IsActive { get; set; }
            public List<NewWebsitePage> Pages { get; set; } = new();
        }

        // ---------------------------------------------------------
        // Object types
        // ---------------------------------------------------------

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

        public class ImovelResponse
        {
            public string Title { get; set; } = default!;
            public string Slug { get; set; } = default!;
            public string Url { get; set; } = default!;
            public string Description { get; set; } = default!;
            public double Amount { get; set; }
            public string? Type { get; set; }
            public string? Image { get; set; }
            public string? Size { get; set; }
            public string? Status { get; set; }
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

        // ---------------------------------------------------------
        // Operation contracts
        // ---------------------------------------------------------

        public interface IQuery
        {
            Task<List<Post>> PostsAsync();
            Task<Post?> PostAsync(string id);
            Task<List<Imovel>> ImoveisAsync();
            Task<List<Website>> WebsitesAsync();
            Task<List<Page>> PagesAsync();
            Task<List<ImovelResponse?>?> FindAsync();
            Task<string?> RemoveAllAsync();
            Task<string?> RemoveAllImoveisAsync();
        }

        public interface IMutation
        {
            Task<Website> CreateWebsiteAsync(NewWebsite website);
            Task<Imovel> CreateImovelAsync(NewImovel imovel);
            Task<Page> CreatePageAsync(NewPage page);
            Task<Post> CreatePostAsync(NewPost input);
            Task<Post?> UpdatePostAsync(UpdatePost input);
            Task<Post?> DeletePostAsync(string id);
        }

        public interface ISubscription
        {
            Task<Post?> PostCreatedAsync();
            Task<Website?> WebsiteCreatedAsync();
            Task<Page?> PageCreatedAsync();
            Task<Imovel?> ImovelCreatedAsync();
        }
    }
