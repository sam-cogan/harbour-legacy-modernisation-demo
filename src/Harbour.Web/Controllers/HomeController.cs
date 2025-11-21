using Microsoft.AspNetCore.Mvc;

namespace Harbour.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
