
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using MousqeNeed.Models;

namespace MousqeNeed.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbContext db;

        public HomeController(MyDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");

            if (userID == null)
                return RedirectToAction("Login");

            ViewBag.RoleName = HttpContext.Session.GetString("RoleName");

            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            var user = db.TBUsers.FirstOrDefault(u => u.Email == Email);

            if (user == null)
            {
                ViewBag.Error = "بيانات الدخول غير صحيحة";
                return View();
            }

            var hasher = new PasswordHasher<User>();

            var result = hasher.VerifyHashedPassword(
                user, user.PasswordHash, Password
            );

            if (result != PasswordVerificationResult.Success)
            {
                ViewBag.Error = "بيانات الدخول غير صحيحة";
                return View();
            }

            var role = db.TBRoles.FirstOrDefault(
                r => r.RoleID == user.RoleID
            );

            if (role == null)
            {
                ViewBag.Error = "دور المستخدم غير موجود";
                return View();
            }

            // المسؤول يستخدم صفحة الدخول الخاصة به
            if (role.RoleName == "Admin" ||
                role.RoleName == "المسؤول")
            {
                ViewBag.Error = "يرجى استخدام صفحة دخول المسؤول";
                return View();
            }

            HttpContext.Session.Clear();

            HttpContext.Session.SetInt32("UserID", user.UserID);

            HttpContext.Session.SetString(
                "RoleName",
                role.RoleName == "موظف" ? "الموظف" : role.RoleName
            );

            var representative = db.TBMosqueRepresentatives
                .FirstOrDefault(m => m.UserID == user.UserID);

            if (representative != null)
            {
                HttpContext.Session.SetInt32(
                    "MosqueRepresentativeID",
                    representative.MosqueRepresentativeID
                );
            }

            var donor = db.TBDonors
                .FirstOrDefault(d => d.UserID == user.UserID);

            if (donor != null)
            {
                HttpContext.Session.SetInt32(
                    "DonorID", donor.DonorID
                );
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(
            Donor donor, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "كلمتا المرور غير متطابقتين";
                return View(donor);
            }

            var existingUser = db.TBUsers.FirstOrDefault(
                u => u.Email == donor.DEmail
            );

            if (existingUser != null)
            {
                ViewBag.Error = "البريد الإلكتروني مستخدم مسبقاً";
                return View(donor);
            }

            var role = db.TBRoles.FirstOrDefault(
                r => r.RoleName == "المتبرع"
            );

            if (role == null)
            {
                ViewBag.Error = "صلاحية المتبرع غير موجودة";
                return View(donor);
            }

            User user = new User();

            user.UserName = donor.DFullName;
            user.Email = donor.DEmail;
            user.RoleID = role.RoleID;

            var hasher = new PasswordHasher<User>();

            user.PasswordHash = hasher.HashPassword(user, Password);

            db.TBUsers.Add(user);
            db.SaveChanges();

            donor.UserID = user.UserID;

            db.TBDonors.Add(donor);
            db.SaveChanges();

            HttpContext.Session.SetInt32("UserID", user.UserID);
            HttpContext.Session.SetInt32("DonorID", donor.DonorID);
            HttpContext.Session.SetString("RoleName", role.RoleName);

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
