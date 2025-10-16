using Microsoft.AspNetCore.Mvc;

namespace ProductCatalog.Controllers
{
    // this tells system that this is an API controller.
    [ApiController]
    [Route("api/[controller]")] // this will run as api/product
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        // constructor injection of product service.
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // This is a GET method to get products with optional filtering and pagination.
        [HttpGet]
        public async Task<IActionResult> GetProducts(string category = null, int page = 1, int pageSize = 10, decimal? minPrice = null, decimal? maxPrice = null)
        {
            // what if someone passes negative or zero page or pageSize ? we should validate it.and set to default values.
            page= page <= 0 ? 1 : page;
            pageSize= pageSize <=0 ? 10 : Math.Min(pageSize, 100); // limiting max page size to 100.; someone might enter 100000.

            var allProducts = await _productService.GetAllProductsAsync();

            // Filter products-- here instead of looping through all products, we can use LINQ for better performance and readability.
            //also for large data, filtering should be done at the db level, the service we are using should be
            // doing that,this might consume more memory and cpu.
            // Multiple Where calls (LINQ chain version)
            var filteredProducts = allProducts
                .Where(p => string.IsNullOrEmpty(category) || 
                            string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase))
                .Where(p => !minPrice.HasValue || p.Price >= minPrice.Value)
                .Where(p => !maxPrice.HasValue || p.Price <= maxPrice.Value)
                .ToList();


            // Apply pagination
            var pagedProducts = filteredProducts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // here we can create a response model class instead of using anonymous object.
            var response = new ProductListResponse
            {
                Products = pagedProducts,
                TotalCount = filteredProducts.Count,
                Page = page,
                PageSize = pageSize
            };
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductCreateRequest request)
        {
            // Manual validation instead of using data annotations-- 
            // this is not necessary if we use data annotations in the request model.
            // what is the maximum length of name, description, category ? we should validate that too.
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // we can use Trim to remove spaces in strings
            var product = new Product
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),// is Description required ? if not we should check for null before Trim.
                Price = request.Price,
                Category = request.Category.Trim(),
                InStock = request.InStock 
            };
            // here await will pause the method until product is created and give us actual product object.
            var createdProduct = await _productService.CreateProductAsync(product);

            // ideally we should return 201 Created with newly created product with url to get the product.
            return CreatedAtAction(nameof(GetProductById), new { id = createdProduct.Id }, createdProduct);

        }
        // This is a new method to get product by id, used in CreatedAtAction above.
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet("category/{categoryName}")]
        public async Task<IActionResult> GetProductsByCategory(string categoryName)
        {
            // validate input if categoryName is null or empty.
            if (string.IsNullOrWhiteSpace(categoryName))
            return BadRequest("Category name must be provided.");

            var allProducts = await _productService.GetAllProductsAsync();

            // here instead of looping through all products, we can use LINQ for better performance and readability.
            var categoryProducts = allProducts
                .Where(p => string.Equals(p.Category, categoryName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(categoryProducts);
        }

        [HttpGet("search")]
        public IActionResult SearchProducts(string searchTerm)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(searchTerm))
            return BadRequest("Search term must be provided.");

            // await sync call to get all products.
            var allProducts = await _productService.GetAllProductsAsync();

            // here instead of looping through all products, we can use LINQ for better performance and readability.
            var matchingProducts = allProducts
                .Where(p =>
                    (!string.IsNullOrEmpty(p.Name) && p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Description) && p.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                )       
                .ToList();

            return Ok(matchingProducts);
        }
    }

// here the productCreateRequest and ProductListResponse classes can be moved to separate files for better organization.
    // similarly Product class and IProductService interface can be moved to separate files.

}