using ClothBazar.Services;
using ClothBazar1.Entities;
using ClothBazar1.Entities.ViewModel;
//using ClothBazar1.Web.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace ClothBazar1.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _products;
        public ProductController(ProductService productService)
        {
            _products = productService;
        }


        public IActionResult Index()
        {
            
            return View();
        }
        public IActionResult ProductTable(int pageNo = 1, string search = "")
        {
            int pageSize = 5;

            var products = _products.GetProduct(pageNo, search);

            var totalRecords = _products.GetProductsCount(search);

            ViewBag.PageNo = pageNo;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            return PartialView("ProductTable", products);
        }
        public IActionResult Create()
        {
            var categories = _products.GetCategories();

            ViewBag.Categories = categories;
            return PartialView("Create");
        }
        [HttpPost]
        public IActionResult Create(ProductViewModel model)
        {
            if (model == null)
                return Content("Model null");

            if (model.CategoryId == 0)
                return Content("CategoryId is 0 - not selected");

            _products.AddProduct(model);

            return Ok();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _products.GetProductForEdit(id);

            if (model == null)
                return Content("Product not found");

            ViewBag.Categories = _products.GetCategories();

            return PartialView("Edit", model);
        }
        [HttpPost]
        public IActionResult Edit(ProductViewModel model)
        {
            _products.UpdateProduct(model);

            return Ok();
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = _products.GetProductById(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var product = _products.GetProductById(id);

            if (product != null)
            {
                _products.DeleteProduct(product);
            }

            return Ok();
        }


    }
}
