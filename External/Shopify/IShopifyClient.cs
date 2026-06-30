using External.Shopify.Models;

namespace External.Shopify
{
    public interface IShopifyClient
    {
        Task<ShopifyProductsResponse> GetProductsAsync(int limit = 250);
        Task<ShopifyCollectionsResponse> GetCollectionsAsync(int limit = 250);
        Task<string> GetCollectionHtmlAsync(string handle);
    }
}
