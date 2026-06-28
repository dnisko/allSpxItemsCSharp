using System.Text.Json.Serialization;

namespace External.Shopify.Models
{
    public class ShopifyCollection
    {
        public long Id { get; set; }

        public string Title { get; set; }
        public string Handle { get; set; }
        public string Description { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public ShopifyCollectionImage Image { get; set; }

        [JsonPropertyName("products_count")]
        public int ProductsCount { get; set; }
    }
}
