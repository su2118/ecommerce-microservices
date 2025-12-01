namespace ProductService.Models
{
    public class Product
    {
        public int Id { get; set; } // Auto-increment ID
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}
