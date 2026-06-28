namespace DomainModels
{
    public class ProductImage : BaseEntity
    {
        public string? Src { get; set; }
        public string? Alt { get; set; }
        public int Position { get; set; }
        public long ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}