using ClothBazar.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClothBazar1.Web.Controllers
{
    public class WidgetController : Controller
    {
        private readonly CategoryServices _categoryService;
        private readonly ProductService _productService;

        public WidgetController(
            CategoryServices categoryService,
            ProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        public IActionResult FeaturedCategories()
        {
            var categories = _categoryService.GetCategory();

            return PartialView(categories);
        }

        public IActionResult RelatedProducts(int categoryId, int productId)
        {
            var products = _productService
                .GetRelatedProducts(categoryId, productId);

            return PartialView(products);
        }
    }
}
