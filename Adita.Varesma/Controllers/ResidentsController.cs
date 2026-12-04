using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class ResidentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
