using Microsoft.AspNetCore.Mvc;

namespace MousqeNeed.Controllers
{
    public class MousqeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
