using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestaurantProject.APIs.Data.Entities;
using RestaurantProject.APIs.Dtos.Category;
using RestaurantProject.APIs.Dtos.Product;
using RestaurantProject.APIs.Services.ProductServices;

namespace RestaurantProject.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("GetAllProducts")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("GetProductBy/{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            var checkResult = product ?? throw new Exception("Not found Category");

            return Ok(product);
        }

        [HttpPost("CreateProduct")]
        public async Task<ActionResult> CreateProduct([FromBody] CreateProductDto createProduct)
        {
            var createdProduct = await _productService.CreateProductAsync(createProduct);
            return Ok(createdProduct);
        }


        [HttpPut("UpdateProduct/{id}")]
        public async Task<ActionResult> UpdateProduct(int id, [FromBody] CreateProductDto productDto)
        {
            await _productService.UpdateProductAsync(id, productDto);
            return Ok("Product updated successfully");
        }

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        { 
            await _productService.DeleteProductAsync(id);
            return Ok("Product deleted successfully");
        }
    }
}
