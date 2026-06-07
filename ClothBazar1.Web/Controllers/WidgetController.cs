using ClothBazar.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClothBazar1.Web.Controllers
{
    public class WidgetController : Controller
    {
        private readonly CategoryServices _categoryService;

        public WidgetController(CategoryServices categoryService)
        {
            _categoryService = categoryService;
        }

        public IActionResult FeaturedCategories()
        {
            var categories = _categoryService.GetCategory();

            return PartialView(categories);
        }
    }
}
