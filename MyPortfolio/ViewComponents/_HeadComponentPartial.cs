using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.ViewComponents
{
    public class _HeadComponentPartial : ViewComponent //ViewComponentten kalıtım alır.
    {
        public IViewComponentResult Invoke()          //Invoke metodu, ViewComponent'ın ana giriş noktasıdır.
        {
            return View();
        }
    }
}
