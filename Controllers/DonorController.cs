
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using MousqeNeed.Models;
using System;
using System.Linq;

namespace MousqeNeed.Controllers
{
    public class DonorController : Controller
    {
        private readonly MyDbContext db;

        public DonorController(MyDbContext context)
        {
            db = context;
        }

        // التحقق من صلاحية المتبرع
        private bool IsDonorAuthorized()
        {
            return HttpContext.Session.GetString("RoleName") == "المتبرع"
                && HttpContext.Session.GetInt32("DonorID") != null;
        }

        // عرض الطلبات المتاحة والمكتملة
        [HttpGet]
        public IActionResult Index()
        {
            if (!IsDonorAuthorized())
                return RedirectToAction("Login", "Account");

            var needs = db.TBNeeds
                .Include(n => n.R_ID)
                    .ThenInclude(r => r.MR_ID)
                        .ThenInclude(m => m.Mosque)
                .Where(n => n.R_ID.Status == "مقبول")
                .ToList();

            ViewBag.TestMessage = TempData["Success"];

            return View(needs);
        }

        // فتح صفحة تسجيل المساهمة
        [HttpGet]
        public IActionResult Contribute(int id)
        {
            if (!IsDonorAuthorized())
                return RedirectToAction("Login", "Account");

            var need = db.TBNeeds
                .Include(n => n.R_ID)
                    .ThenInclude(r => r.MR_ID)
                        .ThenInclude(m => m.Mosque)
                .FirstOrDefault(n =>
                    n.NeedID == id &&
                    n.R_ID.Status == "مقبول"
                );

            if (need == null)
                return NotFound();

            if (need.SuppliedAmount >= need.RequiredAmount)
                return RedirectToAction(nameof(Index));

            return View(need);
        }

        // حفظ المساهمة المالية
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contribute(int NeedID, decimal Amount)
        {
            if (!IsDonorAuthorized())
                return RedirectToAction("Login", "Account");

            int? donorID =
                HttpContext.Session.GetInt32("DonorID");

            if (donorID == null)
                return RedirectToAction("Login", "Account");

            var need = db.TBNeeds
                .Include(n => n.R_ID)
                .FirstOrDefault(n =>
                    n.NeedID == NeedID &&
                    n.R_ID.Status == "مقبول"
                );

            if (need == null)
                return NotFound();

            decimal remaining =
                need.RequiredAmount - need.SuppliedAmount;

            if (Amount <= 0 ||
                Amount > remaining ||
                decimal.Round(Amount, 2) != Amount)
            {
                ViewBag.Error =
                    "المبلغ غير صحيح أو أكبر من المبلغ المتبقي";

                var needWithMosque = db.TBNeeds
                    .Include(n => n.R_ID)
                        .ThenInclude(r => r.MR_ID)
                            .ThenInclude(m => m.Mosque)
                    .FirstOrDefault(n => n.NeedID == NeedID);

                return View("Contribute", needWithMosque);
            }

            Contribution contribution = new Contribution
            {
                ContributionDate = DateTime.Now,
                Amount = Amount,
                DonorID = donorID.Value,
                NeedID = NeedID
            };

            need.SuppliedAmount += Amount;

            db.TBContributions.Add(contribution);
            db.SaveChanges();

            TempData["Success"] =
                "تم تسجيل مساهمتك المالية بنجاح، بارك الله فيك";

            return RedirectToAction(nameof(Index));
        }
    }
}
