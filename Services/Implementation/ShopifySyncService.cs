using Common.Responses;
using DataAccess.Interfaces;
using DTOs;
using External.Shopify;
using Services.Interfaces;

namespace Services.Implementation
{
    public class ShopifySyncService : IShopifySyncService
    {
        private readonly IShopifyClient _client;
        private readonly IShopifyMapperService _mapper;
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ShopifySyncService(
            IShopifyClient client,
            IShopifyMapperService mapper,
            IProductRepository productRepo,
            ICategoryRepository categoryRepo)
        {
            _client = client;
            _mapper = mapper;
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<CustomResponse<SyncResultDto>> SyncAllAsync()
        {
            var productsJson = await _client.GetProductsAsync();
            var categoriesJson = await _client.GetCollectionsAsync();

            var categories = _mapper.MapCategories(categoriesJson);
            var products = _mapper.MapProducts(productsJson);

            await _categoryRepo.UpsertRangeAsync(categories);
            await _productRepo.UpsertRangeAsync(products);

            var result = new SyncResultDto
            {
                ProductsImported = products.Count,
                CategoriesImported = categories.Count,
                SyncTime = DateTime.UtcNow
            };

            return CustomResponse<SyncResultDto>.Success(result);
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
            var products = _mapper.MapProducts(productsJson);

            await _productRepo.UpsertRangeAsync(products);

            var result = new SyncResultDto
            {
                ProductsImported = products.Count,
                CategoriesImported = 0,
                SyncTime = DateTime.UtcNow
            };

            return CustomResponse<SyncResultDto>.Success(result);
        }
    }
}
