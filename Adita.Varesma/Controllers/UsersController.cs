using Microsoft.AspNetCore.Mvc;

namespace Adita.Varesma.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
