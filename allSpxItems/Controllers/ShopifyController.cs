using Common.Exceptions.Product;
using Common.Exceptions.Server;
using DTOs.Pagination;
using Microsoft.AspNetCore.Mvc;
using Services.Implementation;
using Services.Interfaces;

namespace allSpxItems.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopifyController : BaseController
    {
        private readonly IShopifySyncService _syncService;

        public ShopifyController(IShopifySyncService syncService)
        {
            _syncService = syncService;
        }

        [HttpGet]
        public async Task<IActionResult> SyncAll()
        {
            try
            {
                var result = await _syncService.SyncAllAsync();
                return Response(result);
            }
            catch (ProductNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ProductDataException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InternalServerErrorException ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
