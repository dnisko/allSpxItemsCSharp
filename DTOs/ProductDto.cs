namespace DTOs
{
    public class ProductDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Handle { get; set; }
        public string Description { get; set; }

        public string Vendor { get; set; }
        public string ProductType { get; set; }

        public List<string> Tags { get; set; }

        public string? ImageUrl { get; set; }

        public decimal Price { get; set; }

        public List<string> Categories { get; set; } = [];
    }
}
