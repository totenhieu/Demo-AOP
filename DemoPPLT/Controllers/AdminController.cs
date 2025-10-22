using DemoPPLT.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace DemoPPLT.Controllers
{
    public class AdminController : Controller
    {
        [RoleAuthorize("Admin")]
        public IActionResult DeleteUser()
        {
            return Content("Xóa user thành công (chỉ Admin mới được phép)");
        }

        public IActionResult PublicAction()
        {
            return Content("Đây là action công khai, ai cũng xem được");
        }
    }
}
