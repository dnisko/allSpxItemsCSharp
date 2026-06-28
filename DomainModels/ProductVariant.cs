namespace DomainModels
{
    public class ProductVariant : BaseEntity
    {
        public string? Title { get; set; }
        public decimal Price { get; set; }
        //public string Currency { get; set; }
        public bool Available { get; set; }
        public long ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}