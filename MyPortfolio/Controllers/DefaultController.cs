using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index() //add view yaparak koda html sayfası ekledik.
        {
            return View();
        }
    }
}
