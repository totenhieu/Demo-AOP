using DemoPPLT.Attributes;
using DemoPPLT.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoPPLT.Controllers
{
    public class ProductController : Controller
    {
        // Giả lập danh sách sản phẩm (thay cho database)
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1500 },
            new Product { Id = 2, Name = "Điện thoại", Price = 800 },
            new Product { Id = 3, Name = "Tai nghe", Price = 100 }
        };

        // Hiển thị danh sách sản phẩm
        public IActionResult Index()
        {
            return View(_products);
        }

        // Chỉ Admin mới được phép xóa
        [RoleAuthorize("Admin")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return RedirectToAction("Index");
        }
    }
}
