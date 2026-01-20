using Microsoft.AspNetCore.Mvc;

namespace FirstHwASP.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
