
using ClothBazar.Services;
using ClothBazar1.Entities.ViewModel;
using Microsoft.AspNetCore.Mvc;
namespace ClothBazar1.Web.Controllers
{
    public class ShoppingController : Controller
    {
        private readonly ProductService _products;

        public ShoppingController(ProductService products)
        {
            _products = products;
        }
        public IActionResult AddToCart(int id)
        {
            string cartProducts = "";

            if (Request.Cookies["Cart"] != null)
            {
                cartProducts = Request.Cookies["Cart"];
                cartProducts += "-" + id;
            }
            else
            {
                cartProducts = id.ToString();
            }

            Response.Cookies.Append("Cart", cartProducts);

            return Content(cartProducts);
        }

        public IActionResult Checkout()
        {
            var cookieValue = Request.Cookies["Cart"];

            if (string.IsNullOrEmpty(cookieValue))
            {
                return Content("Cart Empty");
            }

            var ids = cookieValue
                .Split('-')
                .Select(int.Parse)
                .ToList();

            var products = _products.GetProducts(ids);

            var model = new ShopViewModel();

            model.Products = products;

            model.CartProductsCount = products.Count;

            model.TotalAmount = products.Sum(x => x.Price);

            return View(model);
        }
    }
}
