using ProductCatalog.Interfaces;
// this is how a service class looks like., it will call the DB to get the data.
namespace ProductCatalog.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products = new();

        public ProductService()
        {
            //dummy data
            _products.Add(new Product { Id = 1, Name = "Laptop", Description = "A powerful laptop", Price = 999.99m, Category = "Electronics", InStock = true, CreatedDate = DateTime.UtcNow });
            _products.Add(new Product { Id = 2, Name = "Headphones", Description = "Noise-cancelling", Price = 199.99m, Category = "Audio", InStock = true, CreatedDate = DateTime.UtcNow });
        }

        public Task<List<Product>> GetAllProductsAsync()
        {
            // Just return all products 
            return Task.FromResult(_products);
        }

        public Task<Product> GetProductByIdAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task<Product> CreateProductAsync(Product product)
        {
            product.Id = _products.Count + 1;
            product.CreatedDate = DateTime.UtcNow;
            _products.Add(product);
            return Task.FromResult(product);
        }
    }
}
