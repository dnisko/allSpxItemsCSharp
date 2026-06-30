namespace DTOs
{
    public class CategoryDto
    {
        public long Id { get; set; }

        public string Title { get; set; }
        public string Handle { get; set; }

        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        public int ProductsCount { get; set; }
    }
}
