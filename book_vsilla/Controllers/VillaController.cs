using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using whateLogin.domain.entites;
using whatelogin_infostracure.Data;

namespace book_vsilla.Controllers
{
    
    public class VillaController : Controller
    {
        private readonly ApplectaionDBContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public VillaController(ApplectaionDBContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            var villas = _db.villas.ToList();
            return View(villas);
        }
        public IActionResult Create() {
        return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Villa obj, IFormFile? file)
        {
            // 1. مسح أي أخطاء تلقائية تسبب False (مثل نقص حقل file أو image)
            ModelState.Clear();

            try
            {
                // 2. التحقق المخصص (الاسم لا يساوي الوصف)
                if (obj.Name != null && obj.Name == obj.Description)
                {
                    ModelState.AddModelError("Name", "The description cannot match the name.");
                }

                // 3. رفع الصورة
                if (file != null && file.Length > 0)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string villaPath = Path.Combine(wwwRootPath, "Images", "villas");

                    if (!Directory.Exists(villaPath))
                    {
                        Directory.CreateDirectory(villaPath);
                    }

                    using (var fileStream = new FileStream(Path.Combine(villaPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    // حفظ المسار النسبي لقاعدة البيانات
                    obj.image = @"/images/villas/" + fileName;
                }
                else
                {
                    // قيمة افتراضية لتجنب خطأ SQL (Cannot insert NULL)
                    obj.image = @"/images/villas/default.png";
                }

                // 4. الحفظ الإجباري (تخطي ModelState مؤقتاً للتأكد من قاعدة البيانات)
                _db.villas.Add(obj);
                _db.SaveChanges();

                TempData["success"] = "Villa Created Successfully";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // في حال حدوث خطأ، سيظهر لك السبب الحقيقي في الصفحة
                ModelState.AddModelError("", "Internal Error: " + ex.Message);
                if (ex.InnerException != null)
                    ModelState.AddModelError("", "Detail: " + ex.InnerException.Message);
            }

            return View(obj);
        }
        public IActionResult Update( int villaId) 
        {

            Villa? obj = _db.villas.FirstOrDefault(u => u.Id == villaId);
          //  Villa? obj = _db.villas.Find(villaId);

           // var villaList = _db.villas.Where(u => u.price > 50 && u.occupancy > 0);
            if (obj == null)
            {
                return RedirectToAction("Error" , "Home");
            }
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(Villa obj, IFormFile? file)
        {
            // 1. تنظيف الـ ModelState من الحقول التي تسبب False
            ModelState.Remove("file");
            ModelState.Remove("image");

           
                if (file != null)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string villaPath = Path.Combine(wwwRootPath, @"images\villas");

                    // --- خطوة إضافية: مسح الصورة القديمة ---
                    if (!string.IsNullOrEmpty(obj.image))
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.image.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // حفظ الصورة الجديدة
                    using (var fileStream = new FileStream(Path.Combine(villaPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    obj.image = @"\images\villas\" + fileName;
                }

                // 2. تحديث البيانات في القاعدة
                _db.villas.Update(obj);
                _db.SaveChanges();

                TempData["success"] = "Villa updated successfully";
                return RedirectToAction("Index");
            

        }
        public IActionResult Details(int villaId)
        {
            // جلب الفيلا مع التأكد من وجودها
            var villa = _db.villas.FirstOrDefault(u => u.Id == villaId);

            if (villa == null)
            {
                return NotFound();
            }

            return View(villa);
        }
        public IActionResult Delete(int villaId)
        {

            Villa? obj = _db.villas.FirstOrDefault(u => u.Id == villaId);
            //  Villa? obj = _db.villas.Find(villaId);

            // var villaList = _db.villas.Where(u => u.price > 50 && u.occupancy > 0);
            if (obj is null)
            {
                return RedirectToAction("Error", "Home");
            }
            return View(obj);
        }

        [HttpPost]
        public IActionResult Delete(Villa obj)
        {
            // أضف AsNoTracking هنا لمنع التصادم في الذاكرة
            var objFromDb = _db.villas.AsNoTracking().FirstOrDefault(u => u.Id == obj.Id);

            if (objFromDb != null)
            {
                _db.villas.Remove(obj); // الآن يمكنك حذف obj مباشرة دون مشاكل
                _db.SaveChanges();
                TempData["Success"] = "the Villa has delete successfully";
                return RedirectToAction("Index");
            }
            TempData["error"] = "the Villa Cuold not be  deleted";

            return View(obj);
        }

    }
}
