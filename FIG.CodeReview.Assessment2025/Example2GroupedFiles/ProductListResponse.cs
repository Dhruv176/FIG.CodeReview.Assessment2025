// this is a response model to return paged product list along with total count.
namespace ProductCatalog.Models
{
    public class ProductListResponse
    {
        public List<Product> Products { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
