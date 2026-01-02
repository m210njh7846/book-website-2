using book_vsilla.Models.AddViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using whateLogin.domain.entites;
using whatelogin_infostracure.Data;

namespace book_vsilla.Controllers
{

    public class VillaNumberController1 : Controller
    {
        private readonly ApplectaionDBContext _db;
        public VillaNumberController1(ApplectaionDBContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var villaNumbers = _db.VillaNumbers.Include(u => u.villa).ToList();
            return View(villaNumbers);
        }
        public IActionResult Create()
        {
            VillaNumberVM villaNumber = new()
            {
                VillaList = _db.villas.ToList().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                })
            };

            return View(villaNumber);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VillaNumberVM obj)
        {
            // حذف التحقق من كائن الفيلا لضمان صحة ModelState
            ModelState.Remove("villaNumber.villa");

            // 1. التحقق هل رقم الفيلا موجود مسبقاً في قاعدة البيانات؟
            bool isNumberExists = _db.VillaNumbers.Any(u => u.Villa_Number == obj.villaNumber.Villa_Number);

            if (isNumberExists)
            {
                // إضافة رسالة خطأ تظهر للمستخدم في الصفحة
                ModelState.AddModelError("villaNumber.Villa_Number", "رقم الفيلا هذا موجود بالفعل، لا يمكنك تكراره.");
            }

            if (ModelState.IsValid)
            {
                _db.VillaNumbers.Add(obj.villaNumber);
                _db.SaveChanges();
                TempData["success"] = "تم إنشاء رقم الفيلا بنجاح";
                return RedirectToAction("Index");
            }

            // في حال فشل التحقق، أعد تعبئة القائمة المنسدلة
            obj.VillaList = _db.villas.Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            }).ToList();

            return View(obj);
        }

        public IActionResult Update(int villaNumberId)
        {
            VillaNumberVM villaNumberVM = new()
            {
                VillaList = _db.villas.ToList().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                villaNumber = _db.VillaNumbers.FirstOrDefault(u => u.Villa_Number == villaNumberId)
            };
            if (villaNumberVM.villaNumber == null)
            {
                return RedirectToAction("Error", "Home");
            }
            return View(villaNumberVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(VillaNumberVM obj)
        {
            // 1. تنظيف الذاكرة وتجاوز التحقق من كائن الفيلا
            _db.ChangeTracker.Clear();
            ModelState.Remove("villaNumber.villa");

            if (ModelState.IsValid)
            {
                // 2. البحث عن السجل الأصلي في قاعدة البيانات باستخدام الرقم (المفتاح الأساسي)
                var villaNumberFromDb = _db.VillaNumbers
                    .FirstOrDefault(u => u.Villa_Number == obj.villaNumber.Villa_Number);

                if (villaNumberFromDb != null)
                {
                    // 3. تحديث القيم (نحدث الحقول المطلوبة فقط)
                    villaNumberFromDb.VillaID = obj.villaNumber.VillaID;
                    villaNumberFromDb.SpecialDelete = obj.villaNumber.SpecialDelete;

                    // 4. حفظ التعديلات
                    _db.VillaNumbers.Update(villaNumberFromDb);
                    _db.SaveChanges();

                    TempData["success"] = "تم تحديث رقم الفيلا بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "خطأ: رقم الفيلا غير موجود في قاعدة البيانات.");
                }
            }

            // 5. في حال فشل التحديث، أعد تعبئة القائمة المنسدلة
            obj.VillaList = _db.villas.Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            }).ToList();

            return View(obj);
        }
        public IActionResult Delete(int villaNumberId)
        {
            VillaNumberVM villaNumberVM = new()
            {
                VillaList = _db.villas.ToList().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                villaNumber = _db.VillaNumbers.FirstOrDefault(u => u.Villa_Number == villaNumberId)
            };
            if (villaNumberVM.villaNumber == null)
            {
                return RedirectToAction("Error", "Home");
            }
            return View(villaNumberVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(VillaNumberVM obj)
        {
            // 1. تنظيف الذاكرة وتجاوز التحقق من كائن الفيلا
            _db.ChangeTracker.Clear();
            ModelState.Remove("villaNumber.villa");

            if (ModelState.IsValid)
            {
                // 2. البحث عن السجل الأصلي في قاعدة البيانات باستخدام الرقم (المفتاح الأساسي)
                var villaNumberFromDb = _db.VillaNumbers
                    .FirstOrDefault(u => u.Villa_Number == obj.villaNumber.Villa_Number);

                if (villaNumberFromDb != null)
                {
                    // 3. تحديث القيم (نحدث الحقول المطلوبة فقط)
                    villaNumberFromDb.VillaID = obj.villaNumber.VillaID;
                    villaNumberFromDb.SpecialDelete = obj.villaNumber.SpecialDelete;

                    // 4. حفظ التعديلات
                    _db.VillaNumbers.Remove(villaNumberFromDb);
                    _db.SaveChanges();

                    TempData["success"] = "تم حذف رقم الفيلا بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "خطأ: رقم الفيلا غير موجود في قاعدة البيانات.");
                }
            }

            // 5. في حال فشل التحديث، أعد تعبئة القائمة المنسدلة
            obj.VillaList = _db.villas.Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            }).ToList();

            return View(obj);
        }
    }
}

