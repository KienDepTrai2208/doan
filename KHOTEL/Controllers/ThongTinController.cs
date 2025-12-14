using KHOTEL.Filter;
using KHOTEL.Models.Authenticaton;
using Microsoft.AspNetCore.Mvc;

namespace KHOTEL.Controllers
{
    public class ThongTinController : Controller
    {
        //[Authentication]
        //[RoleAuthorize("KhachHang")]
        public IActionResult ThongTin()
        {
            return View();
        }
    }
}
