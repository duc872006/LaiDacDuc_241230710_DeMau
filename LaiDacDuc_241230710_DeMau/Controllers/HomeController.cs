using LaiDacDuc_241230710_DeMau.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LaiDacDuc_241230710_DeMau.Controllers
{
    public class HomeController : Controller
    {
        private readonly QltaiSanContext _db;
        public HomeController(QltaiSanContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var ds = _db.TaiSans
                .Where(t => t.NguyenGia != null && t.NguyenGia > 20)
                .ToList();
            return View(ds);
        }
        public IActionResult Loc(int id)
        {
            var ds = _db.TaiSans
                .Where(t => t.MaLoai == id)
                .ToList();
            return PartialView("_DanhSachTaiSan", ds);
        }
        
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
