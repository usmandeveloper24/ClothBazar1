using ClothBazar.Services;
using ClothBazar1.Entities;
using ClothBazar1.Entities.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace ClothBazar1.Web.Controllers
{
    public class CategoryController : Controller
    {
        // CategoryServices categoryService =new CategoryServices();
        private readonly CategoryServices _categoryService;

        public CategoryController(CategoryServices categoryService)
        {
            _categoryService = categoryService;
        }
        public IActionResult Index()
        {
            var categories = _categoryService.GetCategory();
            return View(categories);
        }
        public IActionResult Edit(int ID)
        {
            var category = _categoryService.GetCategory(ID);
            if (category == null)
            {
                return NotFound(); // or View("Error")
            }

            return View(category);
        }
        [HttpPost]

        public IActionResult Edit(Category category)
        {
            _categoryService.UpdateCategory(category);
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CategoryViewModel model)
        {
            _categoryService.AddCategory(model);


            TempData["Success"] = "Category created successfully.";

            return RedirectToAction("Index");

        }
        public IActionResult Delete(int ID)
        {
            var category = _categoryService.GetRecord(ID);
            if (category == null)
            {
                return NotFound(); // or View("Error")
            }

            return View(category);
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int ID)
        {
            _categoryService.DeleteCategory(ID);
            TempData["Success"] = "Category deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}
