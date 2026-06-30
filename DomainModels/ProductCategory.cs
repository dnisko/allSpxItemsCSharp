namespace DomainModels
{
    public class ProductCategory : BaseEntity
    {
        public long ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public long CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
