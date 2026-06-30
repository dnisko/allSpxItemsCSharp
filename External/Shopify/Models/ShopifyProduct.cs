using System.Text.Json.Serialization;

namespace External.Shopify.Models
{
    public class ShopifyProduct
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Handle { get; set; } = string.Empty;
        public string Body_Html { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;

        [JsonPropertyName("product_type")]
        public string Product_Type { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = [];
        public List<ShopifyImage> Images { get; set; } = [];
        public List<ShopifyVariant> Variants { get; set; } = new();

        [JsonPropertyName("created_at")]
        public DateTime? Created_At { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime? Updated_At { get; set; }
    }
}
