using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
