using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using whateLogin.domain.entites;
using whatelogin_infostracure.Data;
using System.Security.Claims; // تأكد من إضافة هذه المكتبة

public class BookingController : Controller
{
    private readonly ApplectaionDBContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public BookingController(ApplectaionDBContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }



[HttpPost]
[Authorize]
public IActionResult CreateBooking(Booking obj)
{
    // 1. جلب معرف المستخدم المسجل حالياً من الـ Claims
    var claimsIdentity = (ClaimsIdentity)User.Identity;
    var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

    // 2. تعيين المعرف للكائن قبل الحفظ
    obj.UserId = userId;

    // 3. تنظيف ModelState لأننا لا نرسل كائنات كاملة من الـ View
    ModelState.Remove("User");
    ModelState.Remove("Villa");

    
        _db.Bookings.Add(obj);
        _db.SaveChanges();
        TempData["success"] = "Booking Successfully!";
        return RedirectToAction("Index", "Home");

    // إذا فشل الـ Valid، أعده لصفحة التفاصيل ولا تستخدم return View(obj)
    return RedirectToAction("Details", "Villa", new { villaId = obj.VillaId });
}
}