namespace MyApp.Entities
{

    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public bool StateCode { get; set; } = true;

        public ICollection<Product>? Products { get; set; }
    }
}