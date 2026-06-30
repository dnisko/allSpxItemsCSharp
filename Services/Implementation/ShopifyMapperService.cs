using DomainModels;
using External.Shopify.Models;
using Services.Interfaces;
using System.Globalization;

namespace Services.Implementation
{
    public class ShopifyMapperService : IShopifyMapperService
    {
        private static decimal SafePrice(string price)
        {
            return decimal.TryParse(
                price,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out var result
            ) ? result : 0;
        }
        public List<Category> MapCategories(ShopifyCollectionsResponse response)
        {
            if (response?.Collections == null)
                return [];

            return response.Collections.Select(c => new Category
            {
                Id = c.Id,
                Title = c.Title,
                Handle = c.Handle,
                Description = c.Description,
                ImageUrl = c.Image?.Src,
                ProductsCount = c.ProductsCount,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();
        }

        public List<Product> MapProducts(ShopifyProductsResponse response, List<Category> categories)
        {
            if (response?.Products == null)
                return [];

            return response.Products.Select(p =>
            {
                var productCategories = new List<ProductCategory>();

                foreach (var category in categories)
                {
                    // match logic (simple but effective)
                    bool matches =
                        (!string.IsNullOrEmpty(category.Handle) &&
                         (p.Tags?.Contains(category.Handle, StringComparer.OrdinalIgnoreCase) == true
                          || p.Product_Type?.Equals(category.Handle, StringComparison.OrdinalIgnoreCase) == true));

                    if (matches)
                    {
                        productCategories.Add(new ProductCategory
                        {
                            CategoryId = category.Id,
                            ProductId = p.Id
                        });
                    }
                }

                return new Product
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
                        Alt = i.Alt,
                        Position = 0
                    }).ToList() ?? new(),

                    Variants = p.Variants?.Select(v => new ProductVariant
                    {
                        Id = v.Id,
                        ProductId = p.Id,
                        Title = v.Title,
                        Price = decimal.TryParse(
                            v.Price, 
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out var price) ? price : 0,

                        Available = v.Available
                    }).ToList() ?? new(),

                    ProductCategories = productCategories,

                    CreatedAt = p.Created_At ?? DateTime.UtcNow,
                    UpdatedAt = p.Updated_At ?? DateTime.UtcNow
                };
            }).ToList();
        }
    }
}