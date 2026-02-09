using Microsoft.AspNetCore.Mvc;

namespace KShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(Index);

        }
    }
}
