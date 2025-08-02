using Microsoft.AspNetCore.Mvc;
using MyApp.Entities;
using MyApp.Business;
using WebUI.ViewModels;


namespace WebUI.Controllers
{
    public class AdminController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly IProductService _productService;

        public AdminController(ICategoryService categoryService, IBrandService brandService, IProductService productService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var categories = await _categoryService.GetAllAsync();
            var brands = await _brandService.GetAllAsync();
            var products = await _productService.GetAllAsync();
            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalCategories = categories.Count;
            ViewBag.TotalBrands = brands.Count;
            

            return View();
        }

        public async Task<IActionResult> CategoryList()
        {
            var categories = await _categoryService.GetAllAsync();
            return View("~/Views/Admin/Category/CategoryList.cshtml", categories);
        }

        public async Task<IActionResult> BrandList()
        {
            var brands = await _brandService.GetAllAsync();
            return View("~/Views/Admin/Brand/BrandList.cshtml", brands);
        }
        public async Task<IActionResult> ProductList()
        {
            var categories = await _categoryService.GetAllAsync();
            var products = await _productService.GetAllAsync();
            var model = new MyApp.WebUI.ViewModels.ProductFilterViewModel
            {
                Categories = categories,
                Products = products,
                SelectedCategoryId = null
            };
            return View("~/Views/Admin/Product/ProductList.cshtml", model);
        }

        // Marka Ekle (GET)
        [HttpGet]
        public IActionResult AddBrand()
        {
            return View("~/Views/Admin/Brand/AddBrand.cshtml");
        }

        // Marka Ekle (POST)
        [HttpPost]
        public async Task<IActionResult> AddBrand(Brand brand)
        {
            if (ModelState.IsValid)
            {
                await _brandService.AddAsync(brand);
                return RedirectToAction("BrandList");
            }
            return View(brand);
        }

        // Marka Düzenle (GET)
        [HttpGet]
        public async Task<IActionResult> EditBrand(int id)
        {
            var brand = await _brandService.GetByIdAsync(id);
            if (brand == null)
                return NotFound();
            return View("~/Views/Admin/Brand/EditBrand.cshtml", brand);
        }

        // Marka Düzenle (POST)
        [HttpPost]
        public async Task<IActionResult> EditBrand(Brand brand)
        {
            if (ModelState.IsValid)
            {
                await _brandService.UpdateAsync(brand);
                return RedirectToAction("BrandList");
            }
            return View(brand);
        }

        // Kategori Ekle (GET)
        [HttpGet]
        public IActionResult AddCategory()
        {
            
            return View("~/Views/Admin/Category/AddCategory.cshtml");
        }

        // Kategori Ekle (POST)
        [HttpPost]
        public async Task<IActionResult> AddCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                await _categoryService.AddAsync(category);
                return RedirectToAction("CategoryList");
            }
            return View("~/Views/Admin/Category/AddCategory.cshtml", category);
        }

        // Kategori Düzenle (GET)
        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
                return NotFound();
            return View("~/Views/Admin/Category/EditCategory.cshtml", category);
        }

        // Kategori Düzenle (POST)
        [HttpPost]
        public async Task<IActionResult> EditCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                await _categoryService.UpdateAsync(category);
                return RedirectToAction("CategoryList");
            }
            return View(category);
        }

        // Ürün Ekle (GET)
        [HttpGet]
         public async Task<IActionResult> AddProduct()
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories;
            var brands = await _brandService.GetAllAsync();
            ViewBag.Brands = brands;
            
            return View("~/Views/Admin/Product/CreateProduct.cshtml");
        }

        // Ürün Ekle (POST)
        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productService.AddAsync(product);
                return RedirectToAction("ProductList");
            }
            return View("~/Views/Admin/Product/CreateProduct.cshtml", product);
        }

        // Ürün Düzenle (GET)
        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories;
            var brands = await _brandService.GetAllAsync();
            ViewBag.Brands = brands;
            if (product == null)
                return NotFound();
            return View("~/Views/Admin/Product/EditProduct.cshtml", product);
        }

        // Ürün Düzenle (POST)
        [HttpPost]
        public async Task<IActionResult> EditProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productService.UpdateAsync(product);
                return RedirectToAction("ProductList");
            }
            return View("~/Views/Admin/Product/EditProduct.cshtml", product);
        }


             public async Task<IActionResult> SumPriceByCategory()
        {
            var products = await _productService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            var groupedData = products
                .GroupBy(p => p.CategoryId)
                .Select(g =>
                {
                    var categoryName = categories.FirstOrDefault(c => c.Id == g.Key)?.Name ?? "Bilinmeyen";
                    return new CategoryTotalPriceViewModel
                    {
                        CategoryName = categoryName,
                        TotalPrice = g.Sum(p => p.Price)
                    };
                }).ToList();


               return View("~/Views/Admin/Product/SumPriceByCategory.cshtml", groupedData);

        }
    }
}
