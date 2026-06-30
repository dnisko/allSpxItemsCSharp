using Common.Exceptions.Product;
using Common.Exceptions.Server;
using DomainModels;
using DTOs.Pagination;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace allSpxItems.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : BaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories([FromQuery] ProductPaginationParams paginationParams)
        {
            try
            {
                var result = await _productService.GetAllProductsAsync(paginationParams);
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

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var result = await _productService.GetProductByIdAsync(id);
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

        [HttpGet("category/{tag}")]
        public async Task<IActionResult> ByCategory(long tag, [FromQuery] ProductPaginationParams paginationParams)
        {
            try
            {
                var result = await _productService.GetProductsByCategoryAsync(tag, paginationParams);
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

        [HttpGet("{categoryId}/products")]
        public async Task<IActionResult> GetProductsByCategory(long categoryId, [FromQuery] ProductPaginationParams paginationParams)
        {
            try
            {
                var result = await _productService.GetProductsByCategoryAsync(categoryId, paginationParams);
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

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] ProductPaginationParams paginationParams)
        {
            try
            {
                var result = await _productService.SearchProductsAsync(paginationParams);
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
