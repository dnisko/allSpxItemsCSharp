namespace Services.Interfaces
{
    public interface ICollectionCrawlerService
    {
        Task<List<string>> GetProductHandlesAsync(string collectionHandle);
    }
}
