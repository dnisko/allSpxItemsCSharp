namespace DTOs
{
    public class CatalogDto
    {
        public long CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;

        public List<ProductDto> Products { get; set; } = [];
    }
}
