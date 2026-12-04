using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class InvoicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
