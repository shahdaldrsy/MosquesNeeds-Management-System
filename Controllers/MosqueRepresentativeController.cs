
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using MousqeNeed.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MousqeNeed.Controllers
{
    [Route("Request")]
    public class MosqueRepresentativeController : Controller
    {
        private readonly MyDbContext db;
        private readonly IWebHostEnvironment environment;

        public MosqueRepresentativeController(
            MyDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            db = context;
            environment = webHostEnvironment;
        }

        // التحقق من صلاحية ممثل المسجد
        private bool IsRepresentativeAuthorized()
        {
            return HttpContext.Session.GetString("RoleName") == "ممثل المسجد"
                && HttpContext.Session.GetInt32("MosqueRepresentativeID") != null;
        }

        // الصفحة الرئيسية لممثل المسجد
        [HttpGet("")]
        public IActionResult Index()
        {
            if (!IsRepresentativeAuthorized())
                return RedirectToAction("Login", "Account");

            return RedirectToAction(nameof(SubmitRequest));
        }

        // عرض صفحة تقديم الطلب
        [HttpGet("SubmitRequest")]
        public IActionResult SubmitRequest()
        {
            if (!IsRepresentativeAuthorized())
                return RedirectToAction("Login", "Account");

            ViewBag.Error = TempData["Error"];
            ViewBag.Success = TempData["Success"];

            return View("~/Views/MosqueRepresentative/SubmitRequest.cshtml");
        }

        // إرسال طلب جديد
        [HttpPost("SubmitRequest")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitRequest(
            string[] Description,
            decimal[] RequiredAmount,
            IFormFile Image)
        {
            if (!IsRepresentativeAuthorized())
                return RedirectToAction("Login", "Account");

            int representativeID =
                HttpContext.Session.GetInt32("MosqueRepresentativeID").Value;

            // التحقق من وجود البيانات
            if (Description == null || RequiredAmount == null)
            {
                TempData["Error"] =
                    "يرجى إدخال الاحتياجات والمبالغ المطلوبة";

                return RedirectToAction(nameof(SubmitRequest));
            }

            int count = Math.Max(
                Description.Length,
                RequiredAmount.Length
            );

            int validNeeds = 0;

            // التحقق من كل احتياج
            for (int i = 0; i < count; i++)
            {
                string description =
                    i < Description.Length
                    ? Description[i]?.Trim() ?? ""
                    : "";

                decimal amount =
                    i < RequiredAmount.Length
                    ? RequiredAmount[i]
                    : 0;

                if (description == "" && amount == 0)
                    continue;

                if (description == "" || amount <= 0)
                {
                    TempData["Error"] =
                        "يرجى إدخال وصف الاحتياج والمبلغ المطلوب معاً";

                    return RedirectToAction(nameof(SubmitRequest));
                }

                if (description.Length > 60)
                {
                    TempData["Error"] =
                        "وصف الاحتياج يجب ألا يتجاوز 60 حرفاً";

                    return RedirectToAction(nameof(SubmitRequest));
                }

                if (decimal.Round(amount, 2) != amount)
                {
                    TempData["Error"] =
                        "المبلغ يجب ألا يتجاوز منزلتين عشريتين";

                    return RedirectToAction(nameof(SubmitRequest));
                }

                validNeeds++;
            }

            if (validNeeds == 0)
            {
                TempData["Error"] =
                    "يرجى إدخال احتياج واحد على الأقل";

                return RedirectToAction(nameof(SubmitRequest));
            }

            // التحقق من الصورة
            if (Image == null || Image.Length == 0)
            {
                TempData["Error"] =
                    "يرجى اختيار صورة للطلب";

                return RedirectToAction(nameof(SubmitRequest));
            }

            string extension =
                Path.GetExtension(Image.FileName).ToLowerInvariant();

            if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }
                .Contains(extension))
            {
                TempData["Error"] =
                    "صيغة الصورة غير مدعومة";

                return RedirectToAction(nameof(SubmitRequest));
            }

            if (Image.Length > 5 * 1024 * 1024)
            {
                TempData["Error"] =
                    "حجم الصورة يجب ألا يتجاوز 5 ميجابايت";

                return RedirectToAction(nameof(SubmitRequest));
            }

            // التأكد من وجود مجلد الصور
            string uploadsFolder = Path.Combine(
                environment.WebRootPath,
                "uploads",
                "requests"
            );

            Directory.CreateDirectory(uploadsFolder);

            // إنشاء اسم فريد للصورة
            string fileName =
                Guid.NewGuid().ToString() + extension;

            string filePath =
                Path.Combine(uploadsFolder, fileName);

            string imagePath =
                "/uploads/requests/" + fileName;

            // حفظ الصورة
            using (var stream = new FileStream(
                filePath, FileMode.Create))
            {
                await Image.CopyToAsync(stream);
            }

            // إنشاء الطلب واحتياجاته
            using (var transaction =
                await db.Database.BeginTransactionAsync())
            {
                try
                {
                    Request request = new Request
                    {
                        RequestDate = DateTime.Now,
                        MosqueRepresentativeID = representativeID,
                        EmployeeID = null,
                        Status = "قيد المراجعة",
                        ImagePath = imagePath
                    };

                    db.TBRequests.Add(request);

                    await db.SaveChangesAsync();

                    // إضافة احتياجات الطلب
                    for (int i = 0; i < count; i++)
                    {
                        string description =
                            i < Description.Length
                            ? Description[i]?.Trim() ?? ""
                            : "";

                        decimal amount =
                            i < RequiredAmount.Length
                            ? RequiredAmount[i]
                            : 0;

                        if (description == "" || amount <= 0)
                            continue;

                        Need need = new Need
                        {
                            Description = description,
                            RequiredAmount = amount,
                            SuppliedAmount = 0,
                            RequestID = request.RequestID
                        };

                        db.TBNeeds.Add(need);
                    }

                    await db.SaveChangesAsync();

                    await transaction.CommitAsync();

                    TempData["Success"] =
                        "تم إرسال الطلب واحتياجات المسجد بنجاح";

                    return RedirectToAction(nameof(SubmitRequest));
                }
                catch
                {
                    await transaction.RollbackAsync();

                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);

                    TempData["Error"] =
                        "حدث خطأ أثناء حفظ الطلب، يرجى المحاولة مرة أخرى";

                    return RedirectToAction(nameof(SubmitRequest));
                }
            }
        }

        // عرض طلبات ممثل المسجد
        [HttpGet("MyRequests")]
        public IActionResult MyRequests()
        {
            if (!IsRepresentativeAuthorized())
                return RedirectToAction("Login", "Account");

            int representativeID =
                HttpContext.Session.GetInt32("MosqueRepresentativeID").Value;

            var requests = db.TBRequests
                .Where(r =>
                    r.MosqueRepresentativeID == representativeID)
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            return View(
                "~/Views/MosqueRepresentative/MyRequests.cshtml",
                requests
            );
        }

        // عرض تفاصيل الطلب واحتياجاته
        [HttpGet("MyRequestDetails/{id}")]
        public IActionResult MyRequestDetails(int id)
        {
            if (!IsRepresentativeAuthorized())
                return RedirectToAction("Login", "Account");

            int representativeID =
                HttpContext.Session.GetInt32("MosqueRepresentativeID").Value;

            var request = db.TBRequests
                .FirstOrDefault(r =>
                    r.RequestID == id &&
                    r.MosqueRepresentativeID == representativeID
                );

            if (request == null)
                return NotFound();

            var needs = db.TBNeeds
                .Where(n => n.RequestID == id)
                .ToList();

            ViewBag.Request = request;

            ViewBag.TotalAmount =
                needs.Sum(n => n.RequiredAmount);

            return View(
                "~/Views/MosqueRepresentative/MyRequestDetails.cshtml",
                needs
            );
        }
    }
}
