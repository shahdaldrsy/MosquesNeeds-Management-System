using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MousqeNeed.Models;

namespace MousqeNeed.Controllers
{
    public class UserController : Controller
    {
        private readonly MyDbContext db;

        public UserController(MyDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        
    }
}