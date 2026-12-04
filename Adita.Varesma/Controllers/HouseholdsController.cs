using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class HouseholdsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
