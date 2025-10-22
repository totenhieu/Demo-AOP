using DemoPPLT.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoPPLT.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Role))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }

            // Lưu role vào session
            HttpContext.Session.SetString("UserRole", model.Role);
            HttpContext.Session.SetString("Username", model.Username);

            return RedirectToAction("Index", "Product");

        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public IActionResult AccessDenied()
        {
            ViewBag.Message = HttpContext.Session.GetString("AccessDeniedMessage")
                              ?? "Bạn không có quyền truy cập chức năng này!";
            return View();
        }

    }
}
