using Common.Responses;
using DTOs;

namespace Services.Interfaces
{
    public interface IShopifySyncService
    {
        Task<CustomResponse<SyncResultDto>> SyncAllAsync();
        Task<CustomResponse<SyncResultDto>> SyncProductsAsync();
        Task<CustomResponse<SyncResultDto>> SyncCategoriesAsync();

    }
}
