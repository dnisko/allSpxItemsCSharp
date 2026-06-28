namespace DTOs
{
    public class ProductVariantDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        //public string Currency { get; set; }
        public bool Available { get; set; }
        public long ProductId { get; set; }
    }
}
