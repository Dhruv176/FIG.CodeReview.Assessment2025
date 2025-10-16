namespace ProductCatalog.Models
{
    // this is the product model class, it was moved to a separate file for better organization.
    // what are the max length of strings ? here I have guesed some for example, in actual we have user requirements.
    public class Product
    {
        public int Id { get; set; }

        [Required]         // Name is required
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(500)]   // Description is optional but should have a max length
        public string Description { get; set; }

        [Range(0.01, 999999.99)]       // Price should be positive and reasonable
        public decimal Price { get; set; }

        [Required]
        [StringLength(50)]   // Category is required with a max length
        public string Category { get; set; }

        public bool InStock { get; set; } = true; // Default value

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow; // Auto-set on creation
    }
}
