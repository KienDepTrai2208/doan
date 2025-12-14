using KHOTEL.Models;
using Microsoft.AspNetCore.Mvc;

namespace KHOTEL.Controllers
{
    public class DichVuController : Controller
    {
        private KhotelContext db;
        public DichVuController(KhotelContext context)
        {
            db = context;
        }
        public IActionResult DichVu()
        {
            var dsDichVu = db.DichVus.ToList();
            return View(dsDichVu);
        }
    }
}
