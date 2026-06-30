using HtmlAgilityPack;
using Services.Interfaces;
using static System.Net.WebRequestMethods;

namespace Services.Implementation
{
    public class CollectionCrawlerService : ICollectionCrawlerService
    {
        private readonly HttpClient _http;

        public CollectionCrawlerService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("shopify_html");
        }

        public async Task<List<string>> GetProductHandlesAsync(string collectionHandle)
        {
            var allHandles = new HashSet<string>();
            var page = 1;

            while (true)
            {
                var response = await _http.GetAsync($"collections/{collectionHandle}?page={page}");

                if (!response.IsSuccessStatusCode)
                    break;

                var html = await response.Content.ReadAsStringAsync();

                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                var nodes = doc.DocumentNode.SelectNodes("//a[contains(@href,'/products/')]");

                if (nodes == null || nodes.Count == 0)
                    break;

                var handles = nodes
                    .Select(n => n.GetAttributeValue("href", ""))
                    .Where(h => h.Contains("/products/"))
                    .Select(h => h.Split("/products/").Last().Split('?').First());

                int before = allHandles.Count;

                foreach (var h in handles)
                    allHandles.Add(h);

                if (allHandles.Count == before)
                    break;

                page++;
            }

            return allHandles.ToList();
        }
    }
}
