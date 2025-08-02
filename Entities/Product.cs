using MyApp.Entities;

namespace MyApp.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
        public bool StateCode { get; set; } = true;
        public ICollection<ProductImage>? Images { get; set; }
      


    }

}