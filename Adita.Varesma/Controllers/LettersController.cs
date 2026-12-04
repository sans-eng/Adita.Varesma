using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class LettersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
