using DemoPPLT.Attributes;
using DemoPPLT.Data;
using Microsoft.AspNetCore.Mvc;

namespace DemoPPLT.Controllers
{
    public class AccessLogController : Controller
    {
        private readonly AppDbContext _context;

        public AccessLogController(AppDbContext context)
        {
            _context = context;
        }

        [RoleAuthorize("Admin")]
        public IActionResult Index()
        {
            var logs = _context.AccessLogs.OrderByDescending(x => x.Time).ToList();
            return View(logs);
        }
    }
}
