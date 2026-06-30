using DomainModels;
using External.Shopify.Models;

namespace Services.Interfaces
{
    public interface IShopifyMapperService
    {
        List<Category> MapCategories(ShopifyCollectionsResponse response);
        List<Product> MapProducts(ShopifyProductsResponse response, List<Category> categories);
    }
}
