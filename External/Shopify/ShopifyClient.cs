using External.Shopify.Models;
using System.Net.Http.Json;

namespace External.Shopify
{
    public class ShopifyClient : IShopifyClient
    {
        private readonly HttpClient _http;

        public ShopifyClient(HttpClient http)
        {
            _http = http;

            //_http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
            //_http.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public async Task<ShopifyProductsResponse> GetProductsAsync(int limit = 250)
        {
            var response = await _http.GetAsync($"products.json?limit={limit}");

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Shopify API failed: {response.StatusCode}");

            var data = await response.Content.ReadFromJsonAsync<ShopifyProductsResponse>();

            return data ?? new ShopifyProductsResponse();
        }

        public async Task<ShopifyCollectionsResponse> GetCollectionsAsync(int limit = 250)
        {
            var response = await _http.GetAsync($"collections.json?limit={limit}");

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Shopify API failed: {response.StatusCode}");

            var data = await response.Content.ReadFromJsonAsync<ShopifyCollectionsResponse>();

            return data ?? new ShopifyCollectionsResponse();
            //return await _http.GetFromJsonAsync<ShopifyCollectionsResponse>(
            //    $"collections.json?limit={limit}");
        }

        public async Task<string> GetCollectionHtmlAsync(string handle)
        {
            return await _http.GetStringAsync($"collections/{handle}");
        }
    }
}
