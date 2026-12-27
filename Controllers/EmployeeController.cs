
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MousqeNeed.Models;
using System;
using System.Linq;

namespace MousqeNeed.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly MyDbContext db;

        public EmployeeController(MyDbContext context)
        {
            db = context;
        }

        // التحقق من صلاحية الموظف
        private bool IsEmployeeAuthorized()
        {
            return HttpContext.Session.GetString("RoleName") == "الموظف"
                && HttpContext.Session.GetInt32("EmployeeID") != null;
        }

        // الصفحة الرئيسية للموظف
        public IActionResult Index()
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            return View();
        }

        // عرض طلبات المساجد
        public IActionResult Requests()
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            var requests = db.TBRequests
                .Include(r => r.MR_ID)
                    .ThenInclude(mr => mr.Mosque)
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            return View(requests);
        }

        // عرض الاحتياجات التي لم تكتمل للطلبات المقبولة
        public IActionResult AvailableNeeds()
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            var needs = db.TBNeeds
                .Include(n => n.R_ID)
                .Where(n =>
                    n.SuppliedAmount < n.RequiredAmount &&
                    n.R_ID.Status == "مقبول"
                )
                .ToList();

            return View(needs);
        }

        // عرض صفحة إضافة المبلغ
        [HttpGet]
        public IActionResult AddSuppliedQuantity(int id)
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            var need = db.TBNeeds
                .Include(n => n.R_ID)
                .FirstOrDefault(n => n.NeedID == id);

            if (need == null)
                return NotFound();

            if (need.R_ID == null || need.R_ID.Status != "مقبول")
                return RedirectToAction("AvailableNeeds");

            if (need.SuppliedAmount >= need.RequiredAmount)
                return RedirectToAction("AvailableNeeds");

            return View(need);
        }

        // حفظ المبلغ الموفّر
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSuppliedQuantity(int NeedID, decimal Amount)
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            var need = db.TBNeeds
                .Include(n => n.R_ID)
                .FirstOrDefault(n => n.NeedID == NeedID);

            if (need == null)
                return NotFound();

            if (need.R_ID == null || need.R_ID.Status != "مقبول")
                return RedirectToAction("AvailableNeeds");

            decimal remaining =
                need.RequiredAmount - need.SuppliedAmount;

            if (Amount <= 0 ||
                Amount > remaining ||
                decimal.Round(Amount, 2) != Amount)
            {
                ViewBag.Error =
                    "المبلغ غير صحيح أو أكبر من المبلغ المتبقي";

                return View(need);
            }

            need.SuppliedAmount += Amount;

            db.SaveChanges();

            TempData["Success"] =
                "تم تسجيل المبلغ الموفّر بنجاح";

            return RedirectToAction("AvailableNeeds");
        }

        // عرض تفاصيل الطلب واحتياجاته
        public IActionResult RequestDetails(int id)
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            var request = db.TBRequests
                .Include(r => r.MR_ID)
                    .ThenInclude(mr => mr.Mosque)
                .FirstOrDefault(r => r.RequestID == id);

            if (request == null)
                return NotFound();

            var needs = db.TBNeeds
                .Where(n => n.RequestID == id)
                .ToList();

            ViewBag.Request = request;

            ViewBag.TotalAmount =
                needs.Sum(n => n.RequiredAmount);

            return View(needs);
        }

        // قبول الطلب
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveRequest(int id)
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            var request = db.TBRequests.Find(id);

            if (request == null)
                return NotFound();

            if (request.Status != "قيد المراجعة")
            {
                TempData["Warning"] =
                    "تمت مراجعة هذا الطلب مسبقًا";

                return RedirectToAction("Requests");
            }

            request.Status = "مقبول";

            request.EmployeeID =
                HttpContext.Session.GetInt32("EmployeeID");

            db.SaveChanges();

            TempData["Success"] =
                "تم قبول الطلب بنجاح";

            return RedirectToAction("Requests");
        }

        // رفض الطلب
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectRequest(int id)
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            var request = db.TBRequests.Find(id);

            if (request == null)
                return NotFound();

            if (request.Status != "قيد المراجعة")
            {
                TempData["Warning"] =
                    "تمت مراجعة هذا الطلب مسبقًا";

                return RedirectToAction("Requests");
            }

            request.Status = "مرفوض";

            request.EmployeeID =
                HttpContext.Session.GetInt32("EmployeeID");

            db.SaveChanges();

            TempData["Success"] =
                "تم رفض الطلب";

            return RedirectToAction("Requests");
        }

        // التقارير والإحصائيات
        [HttpGet]
        public IActionResult Reports()
        {
            if (!IsEmployeeAuthorized())
                return RedirectToAction("Login", "Account");

            // عدد المساجد
            ViewBag.MosquesCount =
                db.TBMosques.Count();

            // إحصائيات الطلبات
            ViewBag.RequestsCount =
                db.TBRequests.Count();

            ViewBag.PendingRequests =
                db.TBRequests.Count(r =>
                    r.Status == "قيد المراجعة");

            ViewBag.ApprovedRequests =
                db.TBRequests.Count(r =>
                    r.Status == "مقبول");

            ViewBag.RejectedRequests =
                db.TBRequests.Count(r =>
                    r.Status == "مرفوض");

            // إحصائيات الاحتياجات
            ViewBag.NeedsCount =
                db.TBNeeds.Count();

            ViewBag.RequiredAmount =
                db.TBNeeds
                    .Sum(n => (decimal?)n.RequiredAmount) ?? 0m;

            ViewBag.SuppliedAmount =
                db.TBNeeds
                    .Sum(n => (decimal?)n.SuppliedAmount) ?? 0m;

            ViewBag.RemainingAmount =
                ViewBag.RequiredAmount - ViewBag.SuppliedAmount;

            // إحصائيات المساهمات
            ViewBag.ContributionsCount =
                db.TBContributions.Count();

            ViewBag.ContributionsAmount =
                db.TBContributions
                    .Sum(c => (decimal?)c.Amount) ?? 0m;

            return View();
        }
    }
}
