namespace External.Shopify.Models
{
    public class ShopifyVariant
    {
        public long Id { get; set; }
        public string Title { get; set; }

        public string Price { get; set; }   // IMPORTANT: Shopify sends string
        public bool Available { get; set; }
    }
}
