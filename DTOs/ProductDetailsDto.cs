namespace DTOs
{
    public class ProductDetailsDto
    {
        //public long Id { get; set; }

        //public string Title { get; set; }

        //public string Description { get; set; }

        //public List<ProductImageDto> Images { get; set; }

        //public List<ProductVariantDto> Variants { get; set; }

        //public List<string> Tags { get; set; }
        public long Id { get; set; }
        public string Title { get; set; }
        public string Handle { get; set; }
        public string Description { get; set; }

        public List<ProductImageDto> Images { get; set; }
        public List<ProductVariantDto> Variants { get; set; }
        public List<string> Tags { get; set; }
    }
}
