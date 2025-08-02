namespace MyApp.WebUI.ViewModels
{
    public class ProductFilterViewModel
    {
        public int? SelectedCategoryId { get; set; }
        public List<MyApp.Entities.Category> Categories { get; set; } = new();
        public List<MyApp.Entities.Product> Products { get; set; } = new();
    }
}
