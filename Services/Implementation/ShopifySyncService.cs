using Common.Responses;
using DataAccess.Interfaces;
using DomainModels;
using DTOs;
using External.Shopify;
using Services.Interfaces;
using System.Collections.Concurrent;

namespace Services.Implementation
{
    public class ShopifySyncService : IShopifySyncService
    {
        private readonly IShopifyClient _client;
        private readonly IShopifyMapperService _mapper;
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IRepository<ProductCategory> _productCategoryRepo;
        private readonly ICollectionCrawlerService _crawler;

        public ShopifySyncService(
            IShopifyClient client,
            IShopifyMapperService mapper,
            IProductRepository productRepo,
            ICategoryRepository categoryRepo,
            IRepository<ProductCategory> productCategoryRepo,
            ICollectionCrawlerService crawler)
        {
            _client = client;
            _mapper = mapper;
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _productCategoryRepo = productCategoryRepo;
            _crawler = crawler;
        }

        public async Task<CustomResponse<SyncResultDto>> SyncAllAsync()
        {
            var productsJson = await _client.GetProductsAsync();
            var categoriesJson = await _client.GetCollectionsAsync();

            var categories = _mapper.MapCategories(categoriesJson);
            var products = _mapper.MapProducts(productsJson, categories);

            await _categoryRepo.UpsertRangeAsync(categories);
            await _productRepo.UpsertRangeAsync(products);

            var productDict = products.ToDictionary(x => x.Handle, x => x);

            var productCategories = new ConcurrentBag<ProductCategory>();

            var tasks = categories.Select(async category =>
            {
                var handles = await _crawler.GetProductHandlesAsync(category.Handle);

                foreach (var handle in handles)
                {
                    if (productDict.TryGetValue(handle, out var product))
                    {
                        productCategories.Add(new ProductCategory
                        {
                            ProductId = product.Id,
                            CategoryId = category.Id
                        });
                    }
                }
            });

            await Task.WhenAll(tasks);

            var distinctRelations = productCategories
                .GroupBy(x => new { x.ProductId, x.CategoryId })
                .Select(x => x.First())
                .ToList();

            //await _productCategoryRepo.UpsertRangeAsync(distinctRelations);
            await _productCategoryRepo.DeleteAllAsync();
            await _productCategoryRepo.AddRangeAsync(distinctRelations);

            return CustomResponse<SyncResultDto>.Success(new SyncResultDto
            {
                ProductsImported = products.Count,
                CategoriesImported = categories.Count,
                SyncTime = DateTime.UtcNow
            });
        }

        public async Task<CustomResponse<SyncResultDto>> SyncCategoriesAsync()
        {
            var categoriesJson = await _client.GetCollectionsAsync();
            var categories = _mapper.MapCategories(categoriesJson);

            await _categoryRepo.UpsertRangeAsync(categories);

            var result = new SyncResultDto
            {
                ProductsImported = 0,
                CategoriesImported = categories.Count,
                SyncTime = DateTime.UtcNow
            };

            return CustomResponse<SyncResultDto>.Success(result);
        }

        public async Task<CustomResponse<SyncResultDto>> SyncProductsAsync()
        {
            var productsJson = await _client.GetProductsAsync();
            var categoriesJson = await _client.GetCollectionsAsync();

            var categories = _mapper.MapCategories(categoriesJson);

            var products = _mapper.MapProducts(productsJson, categories);

            await _productRepo.UpsertRangeAsync(products);

            return CustomResponse<SyncResultDto>.Success(new SyncResultDto
            {
                ProductsImported = products.Count,
                CategoriesImported = 0,
                SyncTime = DateTime.UtcNow
            });
        }
    }
}
