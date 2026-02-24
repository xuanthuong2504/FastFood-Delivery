using FastFood.BLL.DTOS;
using FastFood.BLL.Product;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.UI.Controllers.API
{
    [Route("api/products")]
    [ApiController]
    public class ProductsApiController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsApiController> _logger;

        public ProductsApiController(IProductService productService, ILogger<ProductsApiController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        // GET: api/products

        [HttpGet]
        [ProducesResponseType(typeof(List<ProductDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API Error: Failed to get all products.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Lỗi hệ thống khi lấy sản phẩm." });
            }
        }


        // GET: api/products/{id}

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    return NotFound(new { message = $"Không tìm thấy sản phẩm ID {id}." });
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API Error: Failed to get product by ID {ProductId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Lỗi hệ thống khi lấy chi tiết sản phẩm." });
            }
        }

    }
}
