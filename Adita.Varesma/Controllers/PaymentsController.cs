using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class PaymentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
