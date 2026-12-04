using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class PollingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
