namespace DomainModels
{
    public class Product : BaseEntity
    {
        public long ShopifyId { get; set; }   // external reference

        public string Title { get; set; } = string.Empty;
        public string Handle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = [];

        public List<ProductImage> Images { get; set; } = [];
        public List<ProductVariant> Variants { get; set; } = [];

        public List<ProductCategory> ProductCategories { get; set; } = [];
    }
}
