using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class AnnouncementsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
