using Microsoft.AspNetCore.Mvc;
using MyApp.Business;
using MyApp.Entities;
using MyApp.WebUI.ViewModels;
using WebUI.Models;


namespace MyApp.WebUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        //public async Task<IActionResult> Index() => View(await _productService.GetAllAsync());


        public async Task<IActionResult> ProductList(int? categoryId)
        {
            var categories = await _categoryService.GetAllAsync();
            var products = await _productService.GetAllAsync();

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();

            var model = new ProductFilterViewModel
            {
                Categories = categories,
                Products = products,
                SelectedCategoryId = categoryId
            };

            return View(model);
        }
        // AJAX  return
        public async Task<IActionResult> GetProductsByCategory(int? categoryId)
        {
            var products = await _productService.GetAllAsync();

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();

            var result = products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                CategoryName = p.Category?.Name
            });

            return Json(result);
        }




        public async Task<IActionResult> CreateProduct()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            await _productService.AddAsync(product);
            return RedirectToAction("ProductList");
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(Product product)
        {
            await _productService.UpdateAsync(product);
            return RedirectToAction("ProductList");
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _productService.DeleteAsync(id);
            return RedirectToAction("ProductList");
        }


   

    }
}

