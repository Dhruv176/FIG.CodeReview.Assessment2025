namespace ProductCatalog.Models
{
  // the benefit of using a separate request model is that we can add validation attributes here, so here 
    // we can use data annotations to validate the incoming request.
    public class ProductCreateRequest
    {
        [Required
        [MinLength(3)]]
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        [Required]
        public string Category { get; set; }
        public bool InStock { get; set; }
    }
}