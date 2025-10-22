using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DemoPPLT.Data;
using DemoPPLT.Models;
using System.IO;

namespace DemoPPLT.Attributes
{
    public class RoleAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _role;

        public RoleAuthorizeAttribute(string role)
        {
            _role = role;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //  Lấy DbContext từ DI
            var db = context.HttpContext.RequestServices.GetService<AppDbContext>();

            //  Lấy thông tin người dùng
            var username = context.HttpContext.Session.GetString("Username");
            var userRole = context.HttpContext.Session.GetString("UserRole");
            var action = context.ActionDescriptor.DisplayName;
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            //  Đường dẫn file log
            var logPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "access_log.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

            // ==================================================
            //  PHẦN LÁT CẮT CHÍNH
            // ==================================================
            if (string.IsNullOrEmpty(userRole) || userRole != _role)
            {
                // 🛑 Người dùng không đủ quyền
                db!.AccessLogs.Add(new AccessLog
                {
                    Username = username ?? "Khách",
                    Role = userRole ?? "Chưa đăng nhập",
                    ActionName = action,
                    Time = DateTime.Now,
                    Result = "Bị từ chối"
                });
                db.SaveChanges();

                //  Ghi ra file log (LÁT CẮT CUỐI)
                File.AppendAllText(logPath,
                    $"[{timestamp}] ❌ ACCESS DENIED | User: {username ?? "Khách"} | Role: {userRole ?? "null"} | Action: {action}\n");

                //  Gán thông báo lỗi để hiển thị trong trang AccessDenied
                context.HttpContext.Session.SetString("AccessDeniedMessage", "⚠️ Bạn không có quyền thực hiện hành động này!");

                // Chuyển hướng đến trang báo lỗi AccessDenied
                context.Result = new RedirectToActionResult("AccessDenied", "Auth", null);
            }
            else
            {
                //  Người dùng hợp lệ
                db!.AccessLogs.Add(new AccessLog
                {
                    Username = username,
                    Role = userRole,
                    ActionName = action,
                    Time = DateTime.Now,
                    Result = "Thành công"
                });
                db.SaveChanges();

                //  Ghi log ra file
                File.AppendAllText(logPath,
                    $"[{timestamp}] ✅ SUCCESS | User: {username} | Role: {userRole} | Action: {action}\n");
            }
        }
    }
}
