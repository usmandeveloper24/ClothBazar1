using ClothBazar.Services;
using ClothBazar1.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;


namespace ClothBazar1.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly CategoryServices _categoryService;

        public HomeController(CategoryServices categoryService)
        {
            _categoryService = categoryService;
        }
        public IActionResult Index()
        {
            //var categories = _categoryService.GetCategory();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
