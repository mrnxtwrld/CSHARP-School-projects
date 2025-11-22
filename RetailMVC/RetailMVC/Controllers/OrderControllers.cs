using Microsoft.AspNetCore.Mvc;

namespace RetailMVC.Controllers
{
    public class OrderControllers : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
