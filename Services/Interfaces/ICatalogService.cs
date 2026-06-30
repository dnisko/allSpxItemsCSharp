using Common.Responses;
using DTOs;

namespace Services.Interfaces
{
    public interface ICatalogService
    {
        Task<CustomResponse<List<CatalogDto>>> GetCatalogAsync();
    }
}
