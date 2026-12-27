
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MousqeNeed.Models;

namespace MousqeNeed.Controllers
{
    public class AccountController : Controller
    {
        private readonly MyDbContext db;

        public AccountController(MyDbContext context)
        {
            db = context;
        }

        private const string LoginViewPath = "~/Views/Home/Login.cshtml";
        private const string RegisterViewPath = "~/Views/Home/Register.cshtml";

        [HttpGet]
        public IActionResult Login()
        {
            return View(LoginViewPath);
        }

        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            var users = db.TBUsers
                .Where(u => u.Email == Email)
                .ToList();

            if (users.Count == 0)
            {
                ViewBag.Error = "بيانات الدخول غير صحيحة";
                return View(LoginViewPath);
            }

            var hasher = new PasswordHasher<User>();
            User user = null;

            foreach (var item in users)
            {
                bool passwordValid = false;

                if (item.PasswordHash == Password)
                {
                    item.PasswordHash = hasher.HashPassword(item, Password);
                    db.SaveChanges();
                    passwordValid = true;
                }
                else
                {
                    try
                    {
                        var result = hasher.VerifyHashedPassword(
                            item,
                            item.PasswordHash,
                            Password
                        );

                        if (result != PasswordVerificationResult.Failed)
                        {
                            passwordValid = true;
                        }
                    }
                    catch (FormatException)
                    {
                        passwordValid = false;
                    }
                }

                if (passwordValid)
                {
                    user = item;
                    break;
                }
            }

            if (user == null)
            {
                ViewBag.Error = "بيانات الدخول غير صحيحة";
                return View(LoginViewPath);
            }

            // جلب صلاحية المستخدم
            var role = db.TBRoles.FirstOrDefault(
                r => r.RoleID == user.RoleID
            );

            if (role == null)
            {
                ViewBag.Error = "دور المستخدم غير موجود";
                return View(LoginViewPath);
            }

            // مسح الجلسة القديمة
            HttpContext.Session.Clear();

            // تخزين بيانات المستخدم
            HttpContext.Session.SetInt32("UserID", user.UserID);

            string roleName = role.RoleName?.Trim();

            if (roleName == "موظف" || roleName == "الموظف")
            {
                roleName = "الموظف";
            }

            HttpContext.Session.SetString("RoleName", roleName);

            TempData["Info"] = "الدور المسترجع: " + roleName;

            // التحقق من ممثل المسجد
            var representative = db.TBMosqueRepresentatives
                .FirstOrDefault(m => m.UserID == user.UserID);

            if (representative != null)
            {
                HttpContext.Session.SetInt32(
                    "MosqueRepresentativeID",
                    representative.MosqueRepresentativeID
                );
            }

            // التحقق من المتبرع
            var donor = db.TBDonors
                .FirstOrDefault(d => d.UserID == user.UserID);

            if (donor != null)
            {
                HttpContext.Session.SetInt32(
                    "DonorID",
                    donor.DonorID
                );
            }

            // التحقق من الموظف
            var employee = db.TBEmployees
                .FirstOrDefault(e => e.UserID == user.UserID);

            if (employee != null)
            {
                HttpContext.Session.SetInt32(
                    "EmployeeID",
                    employee.EmployeeID
                );
            }

            // توجيه مدير النظام
            if (roleName == "مدير النظام")
            {
                return RedirectToAction("MainPage", "Admin");
            }

            // توجيه الموظف
            if (roleName == "الموظف")
            {
                return RedirectToAction("Index", "Employee");
            }

            // توجيه المتبرع
            if (roleName == "المتبرع")
            {
                return RedirectToAction("Index", "Donor");
            }

            // توجيه ممثل المسجد
            if (roleName == "ممثل المسجد" || roleName == "ممثل مسجد")
            {
                return RedirectToAction("Index", "Home");
            }

            return RedirectToAction("Index", "Home");
        }

        // تسجيل الخروج
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // صفحة إنشاء حساب المتبرع
        [HttpGet]
        public IActionResult Register()
        {
            return View(RegisterViewPath);
        }

        // تنفيذ إنشاء حساب المتبرع
        [HttpPost]
        public IActionResult Register(
            Donor donor,
            string Password,
            string ConfirmPassword)
        {
            if (string.IsNullOrWhiteSpace(donor.DFullName) ||
                string.IsNullOrWhiteSpace(donor.DEmail) ||
                string.IsNullOrWhiteSpace(donor.Dphone) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.Error = "يرجى تعبئة جميع البيانات";
                return View(RegisterViewPath, donor);
            }

            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "كلمتا المرور غير متطابقتين";
                return View(RegisterViewPath, donor);
            }

            var existingUser = db.TBUsers.FirstOrDefault(
                u => u.Email == donor.DEmail
            );

            if (existingUser != null)
            {
                ViewBag.Error = "البريد الإلكتروني مستخدم مسبقاً";
                return View(RegisterViewPath, donor);
            }

            var role = db.TBRoles.FirstOrDefault(
                r => r.RoleName == "المتبرع"
            );

            if (role == null)
            {
                ViewBag.Error = "صلاحية المتبرع غير موجودة";
                return View(RegisterViewPath, donor);
            }

            User user = new User();

            user.UserName = donor.DFullName;
            user.Email = donor.DEmail;
            user.Phone = donor.Dphone;
            user.RoleID = role.RoleID;

            var hasher = new PasswordHasher<User>();

            user.PasswordHash = hasher.HashPassword(
                user,
                Password
            );

            db.TBUsers.Add(user);
            db.SaveChanges();

            donor.UserID = user.UserID;

            db.TBDonors.Add(donor);
            db.SaveChanges();

            HttpContext.Session.SetInt32("UserID", user.UserID);
            HttpContext.Session.SetInt32("DonorID", donor.DonorID);
            HttpContext.Session.SetString("RoleName", "المتبرع");

            TempData["Success"] = "تم إنشاء الحساب بنجاح";

            return RedirectToAction("Index", "Donor");
        }
    }
}
