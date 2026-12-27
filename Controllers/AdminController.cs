
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MousqeNeed.Models;

namespace MousqeNeed.Controllers
{
    public class AdminController : Controller
    {
        private readonly MyDbContext db;

        public AdminController(MyDbContext context)
        {
            db = context;
        }
        // حماية جميع صفحات مدير النظام

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string roleName = HttpContext.Session.GetString("RoleName");
            int? userID = HttpContext.Session.GetInt32("UserID");

            if (roleName != "مدير النظام" || userID == null)
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }

            base.OnActionExecuting(context);
        }

        // الصفحة الرئيسية لمدير النظام
        public IActionResult MainPage(string search)
        {
            ViewBag.MosquesCount = db.TBMosques.Count();
            ViewBag.RepresentativesCount = db.TBMosqueRepresentatives.Count();
            ViewBag.EmployeesCount = db.TBEmployees.Count();
            ViewBag.UsersCount = db.TBUsers.Count();
            ViewBag.Search = search;

            var users = db.TBUsers
                .Include(u => u.Role)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u =>
                    u.UserName.Contains(search) ||
                    u.Email.Contains(search) ||
                    u.Phone.Contains(search)
                );
            }

            return View(users.ToList());
        }


        // جلب الممثلين الذين لم يتم ربطهم بمسجد
        private void LoadAvailableRepresentatives()
        {
            ViewBag.Representatives = db.TBUsers
                .Include(u => u.Role)
                .Where(u =>
                    u.Role != null &&
                    u.Role.RoleName == "ممثل المسجد" &&
                    !db.TBMosqueRepresentatives.Any(
                        r => r.UserID == u.UserID
                    )
                )
                .ToList();
        }

        // عرض صفحة إضافة مسجد
        [HttpGet]
        public IActionResult AddMosque()
        {
            LoadAvailableRepresentatives();
            return View();
        }

        // إضافة مسجد وربطه بحساب ممثل موجود
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddMosque(Mosque mosque, int representativeUserID)
        {
            // التحقق من بيانات المسجد
            if (string.IsNullOrWhiteSpace(mosque.MosqueName) ||
                string.IsNullOrWhiteSpace(mosque.Address))
            {
                ViewBag.Error = "يرجى إدخال اسم المسجد والعنوان";
                LoadAvailableRepresentatives();
                return View();
            }

            // البحث عن حساب الممثل والتأكد من صلاحيته
            var user = db.TBUsers
                .Include(u => u.Role)
                .FirstOrDefault(u =>
                    u.UserID == representativeUserID &&
                    u.Role != null &&
                    u.Role.RoleName == "ممثل المسجد"
                );

            if (user == null)
            {
                ViewBag.Error = "الممثل المختار غير موجود أو ليس لديه صلاحية ممثل المسجد";
                LoadAvailableRepresentatives();
                return View();
            }

            // التأكد أن الممثل غير مرتبط بمسجد آخر
            bool representativeExists = db.TBMosqueRepresentatives
                .Any(r => r.UserID == representativeUserID);

            if (representativeExists)
            {
                ViewBag.Error = "هذا الممثل مرتبط بمسجد آخر بالفعل";
                LoadAvailableRepresentatives();
                return View();
            }

            // إضافة المسجد
            db.TBMosques.Add(mosque);
            db.SaveChanges();

            // إنشاء سجل ممثل المسجد وربطه بالحساب الموجود
            MosqueRepresentative representative = new MosqueRepresentative();

            representative.MRFullName = user.UserName;
            representative.MR_Email = user.Email;
            representative.MRphone = user.Phone;
            representative.PassWordHash = user.PasswordHash;

            representative.UserID = user.UserID;
            representative.MosqueID = mosque.MosqueID;

            db.TBMosqueRepresentatives.Add(representative);
            db.SaveChanges();

            TempData["Success"] = "تمت إضافة المسجد وربطه بممثل المسجد بنجاح";

            return RedirectToAction("Mosques");
        }



        // عرض صفحة إضافة صلاحية
        [HttpGet]
        public IActionResult AddRole()
        {
            return View();
        }

        // إضافة صلاحية
        [HttpPost]
        public IActionResult AddRole(Role role)
        {
            if (ModelState.IsValid)
            {
                db.TBRoles.Add(role);
                db.SaveChanges();

                TempData["Success"] = "تمت إضافة الصلاحية بنجاح";

                return RedirectToAction("AddRole");
            }

            return View(role);
        }

        // عرض صفحة إضافة مستخدم
        [HttpGet]
        public IActionResult AddUser()
        {
            ViewBag.Roles = db.TBRoles.ToList();
            return View();
        }

        // إضافة مستخدم
        [HttpPost]
        public IActionResult AddUser(User user)
        {
            ModelState.Remove("Role");

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = db.TBRoles.ToList();

                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return Content(string.Join(" | ", errors));
            }

            bool emailExists = db.TBUsers.Any(
                u => u.Email == user.Email
            );

            if (emailExists)
            {
                ViewBag.Roles = db.TBRoles.ToList();
                TempData["Error"] = "هذا البريد الإلكتروني مستخدم بالفعل";

                return View(user);
            }

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                user.PasswordHash
            );

            db.TBUsers.Add(user);
            db.SaveChanges();

            TempData["Success"] = "تمت إضافة المستخدم بنجاح";

            return RedirectToAction("AddUser");
        }

        // عرض صفحة إضافة موظف
        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View();
        }

        // إضافة موظف وحسابه
        [HttpPost]
        public IActionResult AddEmployee(
            Employee employee,
            string Password)
        {
            // التحقق من تكرار البريد
            bool emailExists = db.TBUsers.Any(
                u => u.Email == employee.E_Email
            );

            if (emailExists)
            {
                ViewBag.Error = "هذا البريد الإلكتروني مستخدم بالفعل";
                return View(employee);
            }

            var role = db.TBRoles.FirstOrDefault(
                r => r.RoleName == "الموظف"
            );

            if (role == null)
            {
                return Content("صلاحية الموظف غير موجودة");
            }

            User user = new User();

            user.UserName = employee.EFullName;
            user.Email = employee.E_Email;
            user.Phone = employee.Ephone;
            user.RoleID = role.RoleID;

            var hasher = new PasswordHasher<User>();

            user.PasswordHash = hasher.HashPassword(
                user,
                Password
            );

            db.TBUsers.Add(user);
            db.SaveChanges();

            employee.UserID = user.UserID;

            db.TBEmployees.Add(employee);
            db.SaveChanges();

            TempData["Success"] = "تمت إضافة الموظف بنجاح";

            return RedirectToAction("AddEmployee");
        }

        // إدارة المستخدمين
        public IActionResult Users(string search)
        {
            var users = db.TBUsers
                .Include(u => u.Role)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u =>
                    u.UserName.Contains(search) ||
                    u.Email.Contains(search) ||
                    u.Phone.Contains(search)
                );
            }

            ViewBag.Search = search;
            ViewBag.UsersCount = users.Count();

            return View(users.ToList());
        }

        // إدارة المساجد
        public IActionResult Mosques(string search)
        {
            var mosques = db.TBMosques.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                mosques = mosques.Where(m =>
                    m.MosqueName.Contains(search) ||
                    m.Address.Contains(search)
                );
            }

            ViewBag.Search = search;
            ViewBag.MosquesCount = db.TBMosques.Count();

            return View(mosques.ToList());
        }

        // إدارة الصلاحيات
        public IActionResult Roles(string search)
        {
            var roles = db.TBRoles.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                roles = roles.Where(r =>
                    r.RoleName.Contains(search) ||
                    r.Description.Contains(search)
                );
            }

            ViewBag.Search = search;
            ViewBag.RolesCount = roles.Count();

            return View(roles.ToList());
        }
        // تسجيل الخروج
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = db.TBUsers
                .FirstOrDefault(u => u.UserID == id);

            if (user == null)
                return NotFound();

            ViewBag.Roles = db.TBRoles.ToList();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User user)
        {
            // إزالة التحقق من الحقول التي لا نعدلها في هذه الصفحة
            ModelState.Remove("Role");
            ModelState.Remove("PasswordHash");

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = db.TBRoles.ToList();
                return View(user);
            }

            // البحث عن المستخدم المطلوب تعديله
            var existingUser = db.TBUsers
                .FirstOrDefault(u => u.UserID == user.UserID);

            if (existingUser == null)
                return NotFound();

            // التأكد من عدم تكرار البريد الإلكتروني
            bool emailExists = db.TBUsers.Any(u =>
                u.Email == user.Email &&
                u.UserID != user.UserID);

            if (emailExists)
            {
                ViewBag.Roles = db.TBRoles.ToList();
                ViewBag.Error = "البريد الإلكتروني مستخدم بالفعل";
                return View(user);
            }

            // التأكد من وجود الصلاحية
            bool roleExists = db.TBRoles.Any(r =>
                r.RoleID == user.RoleID);

            if (!roleExists)
            {
                ViewBag.Roles = db.TBRoles.ToList();
                ViewBag.Error = "الصلاحية المختارة غير موجودة";
                return View(user);
            }

            // تحديث البيانات
            existingUser.UserName = user.UserName;
            existingUser.Email = user.Email;
            existingUser.Phone = user.Phone;
            existingUser.RoleID = user.RoleID;

            // حفظ التعديلات
            db.SaveChanges();

            TempData["Success"] = "تم تعديل بيانات المستخدم بنجاح";

            return RedirectToAction("Users");
        }
        // عرض صفحة تغيير كلمة المرور



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(int userID, string newPassword, string confirmPassword)
        {
            ViewBag.Users = db.TBUsers
                .OrderBy(u => u.UserName)
                .ToList();

            var user = db.TBUsers.FirstOrDefault(u => u.UserID == userID);

            if (user == null)
            {
                ViewBag.Error = "المستخدم غير موجود";
                return View();
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                ViewBag.Error = "كلمة المرور يجب ألا تقل عن 6 أحرف";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "كلمتا المرور غير متطابقتين";
                return View();
            }

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(user, newPassword);

            db.SaveChanges();

            TempData["Success"] = "تم تغيير كلمة المرور بنجاح";

            return RedirectToAction("ChangePassword");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDeleteUser(int id)
        {
            // البحث عن المستخدم
            var user = db.TBUsers
                .FirstOrDefault(u => u.UserID == id);

            if (user == null)
            {
                TempData["Error"] = "المستخدم غير موجود";
                return RedirectToAction("Users");
            }

            // منع المدير من حذف حسابه الحالي
            int? currentUserID = HttpContext.Session.GetInt32("UserID");

            if (currentUserID == id)
            {
                TempData["Error"] = "لا يمكنك حذف حسابك الحالي";
                return RedirectToAction("Users");
            }

            // البحث عن بيانات المتبرع
            var donor = db.TBDonors
                .FirstOrDefault(d => d.UserID == id);

            if (donor != null)
            {
                bool hasContributions = db.TBContributions
                    .Any(c => c.DonorID == donor.DonorID);

                if (hasContributions)
                {
                    TempData["Error"] =
                        "لا يمكن حذف المستخدم لأنه لديه مساهمات مسجلة";

                    return RedirectToAction("Users");
                }
            }

            // البحث عن بيانات الموظف
            var employee = db.TBEmployees
                .FirstOrDefault(e => e.UserID == id);

            if (employee != null)
            {
                bool hasRequests = db.TBRequests
                    .Any(r => r.EmployeeID == employee.EmployeeID);

                if (hasRequests)
                {
                    TempData["Error"] =
                        "لا يمكن حذف الموظف لأنه مرتبط بطلبات مسجلة";

                    return RedirectToAction("Users");
                }
            }

            // البحث عن بيانات ممثل المسجد
            var representative = db.TBMosqueRepresentatives
                .FirstOrDefault(m => m.UserID == id);

            if (representative != null)
            {
                bool hasRequests = db.TBRequests
                    .Any(r => r.MosqueRepresentativeID ==
                              representative.MosqueRepresentativeID);

                if (hasRequests)
                {
                    TempData["Error"] =
                        "لا يمكن حذف ممثل المسجد لأنه لديه طلبات مسجلة";

                    return RedirectToAction("Users");
                }
            }

            // حذف البيانات التابعة للمستخدم بعد التأكد من عدم وجود سجلات مرتبطة
            if (donor != null)
                db.TBDonors.Remove(donor);

            if (employee != null)
                db.TBEmployees.Remove(employee);

            if (representative != null)
                db.TBMosqueRepresentatives.Remove(representative);

            // حذف حساب المستخدم
            db.TBUsers.Remove(user);

            db.SaveChanges();

            TempData["Success"] = "تم حذف المستخدم بنجاح";

            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult DeleteUser(int id)
        {
            var user = db.TBUsers
                .FirstOrDefault(u => u.UserID == id);

            if (user == null)
            {
                TempData["Error"] = "المستخدم غير موجود";
                return RedirectToAction("Users");
            }

            return View(user);
        }
        // عرض صفحة تعديل المسجد
        [HttpGet]
        public IActionResult EditMosque(int id)
        {
            var mosque = db.TBMosques
                .FirstOrDefault(m => m.MosqueID == id);

            if (mosque == null)
            {
                TempData["Error"] = "المسجد غير موجود";
                return RedirectToAction("Mosques");
            }

            return View(mosque);
        }

        // حفظ تعديلات المسجد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditMosque(Mosque mosque)
        {
            ModelState.Remove("MosqueRepresentative");

            if (!ModelState.IsValid)
            {
                return View(mosque);
            }

            var existingMosque = db.TBMosques
                .FirstOrDefault(m => m.MosqueID == mosque.MosqueID);

            if (existingMosque == null)
            {
                TempData["Error"] = "المسجد غير موجود";
                return RedirectToAction("Mosques");
            }

            existingMosque.MosqueName = mosque.MosqueName;
            existingMosque.Address = mosque.Address;

            db.SaveChanges();

            TempData["Success"] = "تم تعديل بيانات المسجد بنجاح";

            return RedirectToAction("Mosques");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDeleteMosque(int MosqueID)
        {
            var mosque = db.TBMosques
                .FirstOrDefault(m => m.MosqueID == MosqueID);

            if (mosque == null)
            {
                TempData["Error"] = "المسجد غير موجود";
                return RedirectToAction("Mosques");
            }

            var representative = db.TBMosqueRepresentatives
                .FirstOrDefault(r => r.MosqueID == MosqueID);

            if (representative != null)
            {
                bool hasRequests = db.TBRequests.Any(r =>
                    r.MosqueRepresentativeID ==
                    representative.MosqueRepresentativeID);

                if (hasRequests)
                {
                    TempData["Error"] = "لا يمكن حذف المسجد لوجود طلبات مرتبطة به";
                    return RedirectToAction("Mosques");
                }

                db.TBMosqueRepresentatives.Remove(representative);
            }

            db.TBMosques.Remove(mosque);
            db.SaveChanges();

            TempData["Success"] = "تم حذف المسجد بنجاح";

            return RedirectToAction("Mosques");
        }
        [HttpGet]
        public IActionResult DeleteMosque(int id)
        {
            var mosque = db.TBMosques
                .FirstOrDefault(m => m.MosqueID == id);

            if (mosque == null)
            {
                TempData["Error"] = "المسجد غير موجود";
                return RedirectToAction("Mosques");
            }

            return View(mosque);
        }
        // إدارة الموظفين
        public IActionResult Employees(string search)
        {
            var employees = db.TBEmployees
                .Include(e => e.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                employees = employees.Where(e =>
                    e.EFullName.Contains(search) ||
                    e.E_Email.Contains(search) ||
                    e.Ephone.Contains(search) ||
                    e.JobTitle.Contains(search)
                );
            }

            ViewBag.Search = search;
            ViewBag.EmployeesCount = employees.Count();

            return View(employees.ToList());
        }
        // عرض صفحة تعديل الموظف
        [HttpGet]
        public IActionResult EditEmployee(int id)
        {
            var employee = db.TBEmployees
                .FirstOrDefault(e => e.EmployeeID == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }


        // حفظ التعديلات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditEmployee(Employee employee)
        {
            ModelState.Remove("User");

            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            var existingEmployee = db.TBEmployees
                .Include(e => e.User)
                .FirstOrDefault(e => e.EmployeeID == employee.EmployeeID);

            if (existingEmployee == null)
            {
                return NotFound();
            }

            // التأكد من أن البريد غير مستخدم من حساب آخر
            bool emailExists = db.TBUsers.Any(u =>
                u.Email == employee.E_Email &&
                u.UserID != existingEmployee.UserID);

            if (emailExists)
            {
                ViewBag.Error = "البريد الإلكتروني مستخدم من قبل";
                return View(employee);
            }

            // تحديث بيانات الموظف
            existingEmployee.EFullName = employee.EFullName;
            existingEmployee.E_Email = employee.E_Email;
            existingEmployee.Ephone = employee.Ephone;
            existingEmployee.JobTitle = employee.JobTitle;

            // تحديث بيانات حساب المستخدم المرتبط
            if (existingEmployee.User != null)
            {
                existingEmployee.User.UserName = employee.EFullName;
                existingEmployee.User.Email = employee.E_Email;
                existingEmployee.User.Phone = employee.Ephone;
            }

            db.SaveChanges();

            TempData["Success"] = "تم تعديل بيانات الموظف بنجاح";

            return RedirectToAction("Employees");
        }
        // عرض صفحة تأكيد حذف الموظف
        [HttpGet]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = db.TBEmployees
                .FirstOrDefault(e => e.EmployeeID == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }


        // تنفيذ حذف الموظف
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDeleteEmployee(int EmployeeID)
        {
            var employee = db.TBEmployees
                .Include(e => e.User)
                .FirstOrDefault(e => e.EmployeeID == EmployeeID);

            if (employee == null)
            {
                return NotFound();
            }

            // التأكد من عدم ارتباط الموظف بطلبات
            bool hasRequests = db.TBRequests
                .Any(r => r.EmployeeID == EmployeeID);

            if (hasRequests)
            {
                TempData["Error"] = "لا يمكن حذف الموظف لأنه مرتبط بطلبات في المنظومة.";
                return RedirectToAction("Employees");
            }

            var user = employee.User;

            db.TBEmployees.Remove(employee);

            if (user != null)
            {
                db.TBUsers.Remove(user);
            }

            db.SaveChanges();

            TempData["Success"] = "تم حذف الموظف بنجاح";

            return RedirectToAction("Employees");
        }
        // عرض صفحة تعديل الصلاحية
        [HttpGet]
        public IActionResult EditRole(int id)
        {
            var role = db.TBRoles
                .FirstOrDefault(r => r.RoleID == id);

            if (role == null)
            {
                return NotFound();
            }

            return View(role);
        }


        // حفظ تعديلات الصلاحية
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditRole(Role role)
        {
            if (!ModelState.IsValid)
            {
                return View(role);
            }

            var existingRole = db.TBRoles
                .FirstOrDefault(r => r.RoleID == role.RoleID);

            if (existingRole == null)
            {
                return NotFound();
            }

            bool nameExists = db.TBRoles.Any(r =>
                r.RoleName == role.RoleName &&
                r.RoleID != role.RoleID);

            if (nameExists)
            {
                ViewBag.Error = "اسم الصلاحية موجود مسبقاً";
                return View(role);
            }

            existingRole.RoleName = role.RoleName;
            existingRole.Description = role.Description;

            db.SaveChanges();

            TempData["Success"] = "تم تعديل الصلاحية بنجاح";

            return RedirectToAction("Roles");
        }

        // عرض صفحة تأكيد حذف الصلاحية
        [HttpGet]
        public IActionResult DeleteRole(int id)
        {
            var role = db.TBRoles
                .FirstOrDefault(r => r.RoleID == id);

            if (role == null)
            {
                TempData["Error"] = "الصلاحية غير موجودة";
                return RedirectToAction("Roles");
            }

            return View(role);
        }


        // تنفيذ حذف الصلاحية
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDeleteRole(int RoleID)
        {
            var role = db.TBRoles
                .FirstOrDefault(r => r.RoleID == RoleID);

            if (role == null)
            {
                TempData["Error"] = "الصلاحية غير موجودة";
                return RedirectToAction("Roles");
            }

            // التأكد من عدم ارتباط الصلاحية بأي مستخدم
            bool hasUsers = db.TBUsers
                .Any(u => u.RoleID == RoleID);

            if (hasUsers)
            {
                TempData["Error"] =
                    "لا يمكن حذف الصلاحية لأنها مرتبطة بمستخدمين";

                return RedirectToAction("Roles");
            }

            db.TBRoles.Remove(role);
            db.SaveChanges();

            TempData["Success"] = "تم حذف الصلاحية بنجاح";

            return RedirectToAction("Roles");
        }
        // عرض صفحة تغيير كلمة المرور
        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.Users = db.TBUsers
                .OrderBy(u => u.UserName)
                .ToList();

            return View();
        }

    }
}
