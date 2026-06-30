namespace DomainModels
{
    public class Category : BaseEntity
    {
        public long ShopifyId { get; set; } // external reference

        public string? Title { get; set; }
        public string? Handle { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int ProductsCount { get; set; }

        public List<ProductCategory> ProductCategories { get; set; } = [];
    }
}
