using book_vsilla.Models;
using book_vsilla.Models.AddViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using whatelogin_infostracure.Data;

namespace book_vsilla.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplectaionDBContext _db;

        public HomeController(ApplectaionDBContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            // 1. جلب البيانات من قاعدة البيانات
            var villas = _db.villas.ToList();

            // 2. وضع البيانات داخل الـ ViewModel
            HomeVm homeViewModel = new HomeVm()
            {
                VillaList = villas // تأكد أن اسم الخاصية داخل HomeVm هو VillaList
            };

            // 3. إرسال الـ ViewModel بالكامل للصفحة
            return View(homeViewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
