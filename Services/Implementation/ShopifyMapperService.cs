using DomainModels;
using External.Shopify.Models;
using Services.Interfaces;

namespace Services.Implementation
{
    public class ShopifyMapperService : IShopifyMapperService
    {
        public List<Category> MapCategories(ShopifyCollectionsResponse response)
        {
            return response.Collections.Select(c => new Category
            {
                Id = c.Id,
                Title = c.Title,
                Handle = c.Handle,
                Description = c.Description,
                ImageUrl = c.Image?.Src,
                ProductsCount = c.ProductsCount,
                CreatedAt = c.CreatedAt,// ?? DateTime.UtcNow,
                UpdatedAt = c.UpdatedAt
            }).ToList();
        }

        public List<Product> MapProducts(ShopifyProductsResponse response)
        {
            return response.Products.Select(p => new Product
            {
                Id = p.Id,
                Title = p.Title,
                Handle = p.Handle,
                Description = p.Body_Html,
                Vendor = p.Vendor,
                ProductType = p.Product_Type,

                Tags = p.Tags ?? new(),

                Images = p.Images?.Select(i => new ProductImage
                {
                    Id = i.Id,
                    Src = i.Src,
                    Alt = i.Alt
                }).ToList() ?? new(),

                Variants = p.Variants?.Select(v => new ProductVariant
                {
                    Id = v.Id,
                    Title = v.Title,
                    Price = decimal.TryParse(v.Price, out var price) ? price : 0m,
                    Available = v.Available
                }).ToList() ?? new(),

                CreatedAt = p.Created_At ?? DateTime.UtcNow,
                UpdatedAt = p.Updated_At
            }).ToList();
        }
    }
}
