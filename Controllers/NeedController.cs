using Microsoft.AspNetCore.Mvc;

namespace MousqeNeed.Controllers
{
    public class NeedController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
